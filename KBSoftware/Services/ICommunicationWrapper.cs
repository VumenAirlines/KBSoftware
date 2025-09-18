using KBSoftware.Models;

namespace KBSoftware.Services;

public interface ICommunicationWrapper: IAsyncDisposable
{
    Task<ReadOnlyMemory<byte>> SendAsync(Commands cmd, ReadOnlyMemory<byte> data,
        ReadOnlyMemory<byte> extra = default, CancellationToken token = default);
}