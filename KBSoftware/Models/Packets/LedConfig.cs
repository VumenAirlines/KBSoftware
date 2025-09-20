using KBSoftware.Utils;

namespace KBSoftware.Models.Packets;

public class LedConfig : IPacketModel
{
    private const int BufferSize = 24;
    private const int MinBrightness = 1;
    private const int MaxBrightness = 5;
    private const int MinSpeed = 1;
    private const int MaxSpeed = 5;
    
    //buffer constants
    private const int LedModeOffset = 0;
    private const int ColorRedOffset = 1;
    private const int ColorGreenOffset = 2;
    private const int ColorBlueOffset = 3;
    private const int ColorAlphaOffset = 4;
    private const int IsRainbowOffset = 8;
    private const int BrightnessOffset = 9;
    private const int SpeedOffset = 10;
    private const int DirectionOffset = 11;
    
    private readonly byte[] _ledConfigArray = new byte[BufferSize];
    private Span<byte> BufferSpan => _ledConfigArray.AsSpan();
    public ReadOnlySpan<byte> LedConfigBuffer => BufferSpan;

    public LedConfig()
    {
        _ledConfigArray[14] = 170;
        _ledConfigArray[15] = 85;
        _ledConfigArray[4] = 255;
    }
    public void UpdateBuffer(ReadOnlySpan<byte> newBuffer)
    {
        BufferSpan.UpdateBuffer(newBuffer, BufferSize);
    }
    public ReadOnlySpan<byte> GetBuffer() => LedConfigBuffer;
    
    public LedMode LedMode
    {
        get => EnumUtils.GetEnumValue<LedMode>(LedConfigBuffer,LedModeOffset, nameof(LedMode));
        set => EnumUtils.SetEnumValue(BufferSpan,LedModeOffset, value, nameof(LedMode));
    }

    public Color Color
    {
        get => new(
            LedConfigBuffer[ColorRedOffset], 
            LedConfigBuffer[ColorGreenOffset], 
            LedConfigBuffer[ColorBlueOffset], 
            LedConfigBuffer[ColorAlphaOffset]);
        set
        {
            BufferSpan[ColorRedOffset] = value.Red;
            BufferSpan[ColorGreenOffset] = value.Green;
            BufferSpan[ColorBlueOffset] = value.Blue;
            BufferSpan[ColorAlphaOffset] = value.Alpha;
        }
            
    }

    public bool IsRainbow
    {
        get => LedConfigBuffer[IsRainbowOffset] == 1;
        set => BufferSpan[IsRainbowOffset] = value ? (byte)1 : (byte)0;
    }

   
    public int Brightness
    {
        get => LedConfigBuffer[BrightnessOffset];
        set => Utils.SpanUtils.SetRangeValue(BufferSpan, BrightnessOffset, value, MinBrightness, MaxBrightness, nameof(Brightness));
    }
    public int Speed
    {
        get => LedConfigBuffer[SpeedOffset];
        set => Utils.SpanUtils.SetRangeValue(BufferSpan, SpeedOffset, value, MinSpeed, MaxSpeed, nameof(Speed));
    }

    public LedDirection Direction
    {
        get => EnumUtils.GetEnumValue<LedDirection>(LedConfigBuffer,DirectionOffset, nameof(LedDirection));
        set => EnumUtils.SetEnumValue(BufferSpan,DirectionOffset, value, nameof(LedDirection));
    }

   
}