using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Threading.Channels;
using HidSharp;
using KBSoftware.Models;
using KBSoftware.Models.Packets;

namespace KBSoftware.Services;

public class DeviceManager(ICommunicationWrapper communicationWrapper, ILogger logger)
    : IAsyncDisposable
{

   
    private readonly ICommunicationWrapper _communication = communicationWrapper ?? throw new ArgumentNullException(nameof(communicationWrapper), "Communication wrapper cant be null");
    private readonly CancellationTokenSource _globalTokenSource = new();
    private readonly SemaphoreSlim _sendLock = new(1, 1);

    private readonly ILogger _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    public async Task SendCommandAndSaveAsync(Commands cmd, IPacketModel model,
        CancellationToken cancellationToken = default)
    {
        using var allCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _globalTokenSource.Token);
        var data = model.GetBuffer().ToArray();
        try
        {
            await _sendLock.WaitAsync(allCts.Token);
            var response = await _communication.SendAsync(cmd, data, token: allCts.Token);
            model.UpdateBuffer(response.Span);
        }
        catch (Exception e)
        {
            _logger.Error(e.Message, e);
            throw;
        }
        finally
        {
            _sendLock.Release();
        }
    }
    public async Task SendCommandAsync(Commands cmd, ReadOnlyMemory<byte> data,
        CancellationToken cancellationToken = default)
    {
        using var allCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _globalTokenSource.Token);

        try
        {
            await _sendLock.WaitAsync(allCts.Token);
            var response = await _communication.SendAsync(cmd, data, token: allCts.Token);
        }
        catch (Exception e)
        {
            _logger.Error(e.Message, e);
            throw;
        }
        finally
        {
            _sendLock.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _communication.DisposeAsync();
        if (_globalTokenSource is IAsyncDisposable globalTokenSourceAsyncDisposable)
            await globalTokenSourceAsyncDisposable.DisposeAsync();
        else
            _globalTokenSource.Dispose();
    }
}