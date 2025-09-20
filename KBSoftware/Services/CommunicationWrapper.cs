using KBSoftware.Models;

namespace KBSoftware.Services;

public class CommunicationWrapper(IHidDeviceWrapper device, ILogger logger) : ICommunicationWrapper
{
    private const int PacketLength = 32;
    private const int HeaderOffset = 8;
    private const int ChunkSize = PacketLength - HeaderOffset;
    private const int TimeoutDelay = 10000;
    private const int AckTimeoutDelay = 5000;
    private const int RetryDelay = 100;
    private const int MaxRetries = 2;
    private const int EarlyReturnThreshold = 400;

    private readonly ILogger _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    public async Task<ReadOnlyMemory<byte>> SendAsync(Commands cmd, ReadOnlyMemory<byte> data,
        ReadOnlyMemory<byte> extra = default, CancellationToken token = default)
    {
        _logger.Debug($"Send started with command: {cmd}, data {BitConverter.ToString(data.ToArray())}");
        var chunks = SplitArrayToChunks(data, ChunkSize);
        var response = new byte[data.Length].AsMemory();

        using var timeoutCts = new CancellationTokenSource(TimeoutDelay);
        using var allCts = CancellationTokenSource.CreateLinkedTokenSource(timeoutCts.Token, token);
        for (int i = 0; i < chunks.Length; i++)
        {
            var chunk = chunks[i];
            var offset = Convert.ToUInt16(i * ChunkSize);

            await SendReportAsync(cmd, chunk, offset, extra, allCts.Token);
            var ack = await WaitForAckAsync(cmd, allCts.Token);
            ParseResponse(response, ack.Span);
            _logger.Debug($"Response for command {cmd} parsed: {BitConverter.ToString(response.ToArray())}");
            if (IsEndOfTransmission(ack.Span, chunk.Length, offset))
            {
                 _logger.Debug($"Received full response for command {cmd}, parsed: {BitConverter.ToString(response.ToArray())}");
                break;
            }

        }

        return response;
    }

    private async Task SendReportAsync(Commands cmd, ReadOnlyMemory<byte> chunk, ushort offset, ReadOnlyMemory<byte> extra = default, 
        CancellationToken cancellationToken = default)
    {
        byte length = Convert.ToByte(chunk.Length);
        var packet = BuildPacket(cmd, length, offset, chunk.Span, PacketLength, extra.Span);
        var report = new byte[packet.Length + 1].AsMemory();
        report.Span[0] = 0;
        if (!packet.TryCopyTo(report[1..]))
            throw new InvalidOperationException("Failed to copy packet to HID report");

        int attempt = 0;
        _logger.Debug($"Chunk sent with command: {cmd}, data {BitConverter.ToString(report.ToArray())}");
        while (attempt <= MaxRetries)
        {
            try
            {
                await device.WriteAsync(report, cancellationToken);
                return;
            }
            catch (Exception e) when (attempt < MaxRetries)
            {
                attempt++;
                await Task.Delay(RetryDelay, cancellationToken);
                _logger.Error($"Send failed {attempt + 1} times with command: {cmd}, data {BitConverter.ToString(report.ToArray())}",e);
            }
        }
        throw new InvalidOperationException($"Failed to send command {cmd} after {MaxRetries + 1} attempts");
    }
    private static bool IsEndOfTransmission(ReadOnlySpan<byte> packet, int chunkLength, int offset)
    {
        if (offset <= EarlyReturnThreshold) return false;
        if (packet.Length < HeaderOffset + chunkLength) return false;
        
        var dataSection = packet.Slice(HeaderOffset, chunkLength);
        return dataSection.ToArray().All(b => b == 0);
    }


    private async Task<ReadOnlyMemory<byte>> WaitForAckAsync(Commands cmd, CancellationToken token)
    {
        using var ackTimeoutCts = new CancellationTokenSource(AckTimeoutDelay);
        using var combinedCts = CancellationTokenSource.CreateLinkedTokenSource(token, ackTimeoutCts.Token);
        
        try
        {
            await foreach (var packet in device.ReadPacketsAsync(combinedCts.Token))
            {
                if (packet.Length > 1 && packet.Span[1] == (byte)cmd)
                {
                    _logger.Debug($"Ack received for command {cmd} with result {BitConverter.ToString(packet.ToArray())}");
                    return packet;
                }
            }
        }
        catch (OperationCanceledException) when (ackTimeoutCts.Token.IsCancellationRequested)
        {
            _logger.Error($"No ack received for command {cmd} within {AckTimeoutDelay} ms");
            throw new TimeoutException($"Timeout waiting for ACK of command {cmd}");
        }
        
        throw new TimeoutException($"No ACK received for command {cmd}");
    }


    private static void ParseResponse(Memory<byte> targetArray, ReadOnlySpan<byte> packet)
    {
        //todo memory
        int length = packet[2];
        int offset = packet[3] + (packet[4] << 8);
        //var result = targetArray.Span;
        if (offset + length > targetArray.Length)
            throw new ArgumentOutOfRangeException(nameof(packet),offset,"Packet data exceeds target array size");
        
        packet.Slice(HeaderOffset, length).CopyTo(targetArray.Span.Slice(offset,length));
       // return result.AsMemory();
    }

    private static ReadOnlyMemory<byte> BuildPacket(Commands command, byte length, ushort offset, ReadOnlySpan<byte> data, byte packetLength = 32,
        ReadOnlySpan<byte> extra = default)
    {//todo check
        if (packetLength < 32)
            throw new ArgumentOutOfRangeException(nameof(packetLength),packetLength ,"Packet length must be at least 32 bytes");
        Memory<byte> result = new byte[packetLength].AsMemory();
        var packet = result.Span;
        packet[0] = 0xAA;
        packet[1] = Convert.ToByte(command);
        packet[2] = length; 
        packet[3] = Convert.ToByte(offset & 0xff); 
        packet[4] = Convert.ToByte(offset >> 8);
        if (!extra.IsEmpty)
        {
            if (!extra.TryCopyTo(packet[5..]))
                throw new ArgumentOutOfRangeException(nameof(extra), extra.Length, "Extra is too long");
        }
            
        if (!data.TryCopyTo(packet[8..]))
            throw new ArgumentOutOfRangeException(nameof(data), data.Length, "Data is too long");
        return result;
    }
    private static ReadOnlyMemory<byte>[] SplitArrayToChunks(ReadOnlyMemory<byte> packet, int size)
    {
        if (size == 0) throw new ArgumentOutOfRangeException(nameof(size),size ,"Size must be greater than 0");
        if (packet.IsEmpty ) throw new ArgumentOutOfRangeException(nameof(packet),packet.Length ,"Packet must not be empty");
        
        int packetLength = packet.Length;
        int numOfChunks = (packetLength + size - 1) / size;

        var result = new ReadOnlyMemory<byte>[numOfChunks];
        for (int i = 0; i < numOfChunks; i++)
        {
            int start = size * i;
            int length = Math.Min(size, packetLength - start);
            result[i] = packet.Slice(start,length);
        }

        return result;
    }

    public async ValueTask DisposeAsync()
    {
        await device.DisposeAsync();
    }
}