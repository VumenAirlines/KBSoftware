using System.Threading.Channels;
using HidSharp;
using KBSoftware.Models.Packets;

namespace KBSoftware.Services;

public class HidDeviceWrapper : IHidDeviceWrapper
{
    private const int PacketLength = 32;
    
    private readonly HidStream _stream;
    private readonly Task _readTask;
    private readonly Channel<ReadOnlyMemory<byte>> _incomingPackets;
    private readonly CancellationTokenSource _tokenSource = new();
    private readonly SemaphoreSlim _writeLock = new(1, 1);
    private readonly ILogger _logger;
    
    public bool IsConnected => _stream?.CanWrite == true;

    public HidDeviceWrapper(HidDevice device, ILogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        if(device is null) throw new ArgumentNullException(nameof(device), "Device cant be null");
        if (!device.TryOpen(out var stream))
            throw new InvalidOperationException($"Cannot open device: {device.DevicePath}");
        _stream = stream;
        _stream.ReadTimeout = Timeout.Infinite;
        _incomingPackets = Channel.CreateUnbounded<ReadOnlyMemory<byte>>();
        _readTask = Task.Run(ReadLoopAsync);
    }
    private async Task ReadLoopAsync()
    {
        Memory<byte> buffer = new byte[64].AsMemory();
        try
        {
            while (!_tokenSource.Token.IsCancellationRequested)
            {
                try
                {
                    int readLength = await _stream.ReadAsync(buffer, _tokenSource.Token);
                    if (readLength > 0)
                    {
                        ReadOnlyMemory<byte> packet = buffer[1..readLength].ToArray().AsMemory();
                        await _incomingPackets.Writer.WriteAsync(packet, _tokenSource.Token);
                    }
                }
                catch (OperationCanceledException) when (_tokenSource.Token.IsCancellationRequested)
                {
                    _logger.Debug("Read loop stopped by cancellation.");
                    break;
                }
                catch (ObjectDisposedException)
                {
                    _logger.Debug("Stream disposed, exiting read loop.");
                    break;
                }
                catch (Exception e) when (e.Message.Contains("Closed"))
                {
                    _logger.Debug("Device closed, exiting read loop.");
                    break;
                }
                catch (Exception e)
                {
                    _logger.Error("Unexpected read error", e);
                }
            }
        }
        finally
        {
            _incomingPackets.Writer.TryComplete();
        }
    }
    public async IAsyncEnumerable<ReadOnlyMemory<byte>> ReadPacketsAsync(
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await foreach (var packet in _incomingPackets.Reader.ReadAllAsync(cancellationToken))
        {
            yield return packet;
        }
    }
    public async Task WriteAsync(ReadOnlyMemory<byte> data, CancellationToken cancellationToken)
    {
        await _writeLock.WaitAsync(cancellationToken);
        try
        {
            await _stream.WriteAsync(data, cancellationToken);
        }
        finally
        {
            _writeLock.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
       
        await _tokenSource.CancelAsync();

        try
        {
            
            await _readTask.WaitAsync(TimeSpan.FromSeconds(2));
        }
        catch (TimeoutException)
        {
            _logger.Warn("Read loop did not finish in time, forcing shutdown.");
        }

      
        _incomingPackets.Writer.TryComplete();

        try
        {
            await _stream.DisposeAsync();
        }
        catch (Exception ex)
        {
            _logger.Warn($"Error while disposing HID stream: {ex.Message}");
        }

        _tokenSource.Dispose();
        _writeLock.Dispose();
    }


}