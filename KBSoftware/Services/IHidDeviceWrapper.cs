namespace KBSoftware.Services;

public interface IHidDeviceWrapper : IAsyncDisposable
{
    bool IsConnected { get; }
    Task WriteAsync(ReadOnlyMemory<byte> data, CancellationToken cancellationToken);
    IAsyncEnumerable<ReadOnlyMemory<byte>> ReadPacketsAsync(CancellationToken cancellationToken);
}