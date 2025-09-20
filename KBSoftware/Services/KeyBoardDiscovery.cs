using HidSharp;

namespace KBSoftware.Services;

public static class KeyBoardDiscovery
{
    private const int VendorId = 3141;
    private const int DeviceId = 65276;
    private const int UsagePage = 65408;
    private const int UsagePageLowOffset = 1;
    private const int UsagePageHighOffest = 2;
    
    
    public static HidDevice[] GetKeyboards()
    {
        var deviceList = DeviceList.Local.GetHidDevices(VendorId, DeviceId);
        return deviceList.Where(d => IsSupportedDevice(d.GetRawReportDescriptor().AsSpan())).ToArray();
    }
    
    private static bool IsSupportedDevice(ReadOnlySpan<byte> reportDescriptor) =>
        reportDescriptor[UsagePageLowOffset] + (reportDescriptor[UsagePageHighOffest] << 8) == UsagePage;
}