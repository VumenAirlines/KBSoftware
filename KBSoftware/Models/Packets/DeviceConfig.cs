using System.Globalization;
using KBSoftware.Utils;

namespace KBSoftware.Models.Packets;

public class DeviceConfig : IPacketModel
{
    private const int BufferSize = 32;
    
    //buffer constants
    private const int MacroMaxConstant = 2;
    private const int VersionConstant = 8;
    private const int VendorNoConstant = 12;
    private const int ProductNoConstant = 14;
    private const int BatteryLvlConstant = 17;
    private const int AxialModelConstant = 20;
    private const int MaxFrameConstant = 22;
    private const int GifFrameConstant = 24;
    private const int LedFrameConstant = 26;
    
    private readonly byte[] _deviceConfigBuffer= new byte[BufferSize];
    private Span<byte> BufferSpan => _deviceConfigBuffer.AsSpan();
    public ReadOnlySpan<byte> DeviceConfigBuffer =>  BufferSpan;
    public ReadOnlySpan<byte> GetBuffer() => DeviceConfigBuffer;
    public void UpdateBuffer(ReadOnlySpan<byte> newBuffer)
    {
        BufferSpan.UpdateBuffer(newBuffer, BufferSize);
    }
    public int MacroMax =>  ParseUInt16LittleEndian(DeviceConfigBuffer, MacroMaxConstant) & 0x7FFF;
    public int VendorNo => ParseUInt16LittleEndian( DeviceConfigBuffer, VendorNoConstant);
    public int ProductNo => ParseUInt16LittleEndian( DeviceConfigBuffer, ProductNoConstant);
    public int BatteryLvl => DeviceConfigBuffer[BatteryLvlConstant];
    public int AxialModel => ParseUInt16LittleEndian( DeviceConfigBuffer, AxialModelConstant);
    public int MaxFrame => ParseUInt16LittleEndian( DeviceConfigBuffer, MaxFrameConstant);
    public int GifFrame => ParseUInt16LittleEndian( DeviceConfigBuffer, GifFrameConstant);
    public int LedFrame => ParseUInt16LittleEndian( DeviceConfigBuffer, LedFrameConstant);
    public string Version => ParseVersion( DeviceConfigBuffer);

    private static int ParseUInt16LittleEndian(ReadOnlySpan<byte> buffer, int offset)
    {
        return buffer[offset] | (buffer[offset + 1] << 8);
    }
    
    private static string ParseVersion(ReadOnlySpan<byte> arr)
    {
        int versionByte = arr[VersionConstant];
        int low = (versionByte & 0x0F);
        int high = ((versionByte & 0xF0) >> 4);
        int hundreds = arr[VersionConstant+1];

        double version = (hundreds * 100 + high * 10 + low) / 100d;
        return version.ToString("F2", CultureInfo.InvariantCulture);
    }
  
}