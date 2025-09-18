using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Threading.Channels;
using HidSharp;
using KBSoftware.Models;

namespace KBSoftware.Services;

public class DeviceManager(IHidDeviceWrapper device, ICommunicationWrapper communicationWrapper)
    : IAsyncDisposable
{
    private const int VendorId = 3141;
    private const int DeviceId = 65276;
    private const int UsagePage = 65408;
    private const int UsagePageLowOffset = 1;
    private const int UsagePageHighOffest = 2;
 

    private readonly IHidDeviceWrapper _device = device ?? throw new ArgumentNullException(nameof(device), "Device cant be null");
    private readonly ICommunicationWrapper _communication = communicationWrapper ?? throw new ArgumentNullException(nameof(communicationWrapper), "Communication wrapper cant be null");
    private readonly CancellationTokenSource _globalTokenSource = new();

    public async Task<ReadOnlyMemory<byte>> SendCommandAsync(Commands cmd, ReadOnlyMemory<byte> data,
        CancellationToken cancellationToken = default)
    {
        using var allCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _globalTokenSource.Token);
        try
        {
            var response = await _communication.SendAsync(cmd, data, token: allCts.Token);
            return response;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

   
    public static HidDevice[] GetKeyboards()
    {
        var deviceList = DeviceList.Local.GetHidDevices(VendorId, DeviceId);
        return deviceList.Where(d => IsSupportedDevice(d.GetRawReportDescriptor().AsSpan())).ToArray();
    }
    
    private static bool IsSupportedDevice(ReadOnlySpan<byte> reportDescriptor) =>
        reportDescriptor[UsagePageLowOffset] + (reportDescriptor[UsagePageHighOffest] << 8) == UsagePage;

    

    public async ValueTask DisposeAsync()
    {
        await _device.DisposeAsync();
        await _communication.DisposeAsync();
        if (_globalTokenSource is IAsyncDisposable globalTokenSourceAsyncDisposable)
            await globalTokenSourceAsyncDisposable.DisposeAsync();
        else
            _globalTokenSource.Dispose();
    }
}