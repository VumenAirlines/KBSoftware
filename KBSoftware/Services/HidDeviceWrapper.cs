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
                       // Console.WriteLine($" Command {buffer.Span[2]} {string.Join(',',buffer.Span.ToArray())} received");
                        ReadOnlyMemory<byte> packet = buffer[1..readLength].ToArray().AsMemory();
                        await _incomingPackets.Writer.WriteAsync(packet, _tokenSource.Token);
                    }
                }
                catch (OperationCanceledException)when (_tokenSource.Token.IsCancellationRequested)
                {
                    //todo log
                    break;
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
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
            // Console.WriteLine($" Command {data.Span[2]} {string.Join(',',data.Span.ToArray())} sent");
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
        catch (TimeoutException) { }
        await _stream.DisposeAsync();
       
       // await CastAndDispose(_readTask);
        await CastAndDispose(_tokenSource);
        await CastAndDispose(_writeLock);
    

        return;

        static async ValueTask CastAndDispose(IDisposable resource)
        {
            if (resource is IAsyncDisposable resourceAsyncDisposable)
                await resourceAsyncDisposable.DisposeAsync();
            else
                resource.Dispose();
        }
    }
}