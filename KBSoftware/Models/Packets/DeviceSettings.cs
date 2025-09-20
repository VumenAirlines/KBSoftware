using KBSoftware.Models.Enums;
using KBSoftware.Utils;

namespace KBSoftware.Models.Packets;

public class DeviceSettings : IPacketModel
{
    private const int BufferSize = 32;
    private const int MinSleepTimeout = 1;
    private const int MaxSleepTimeout = 30;
    private const int MinDeadZone = 0;
    private const int MaxDeadZone = 50; //todo get actual value
    
    //buffer constants
    private const int SleepTimeoutOffset = 3;
    private const int ResponseTimeOffset = 4;
    private const int PollingRateOffset = 5;
    private const int OsModeOffset = 6;
    private const int TftTimeOffset = 7;
    private const int DeadZoneTopOffset = 8;
    private const int DeadZoneBottomOffset = 9;
    private const int StabilityModeOffset = 11;
    private const int AutoCalibrationOffset = 14;
    private const int SingleKeyWakeUpOffset = 15;
    
    private readonly byte[] _settingsArray = new byte[BufferSize];
    private Span<byte> BufferSpan => _settingsArray.AsSpan();
    public ReadOnlySpan<byte> SettingsBuffer => BufferSpan;
    public ReadOnlySpan<byte> GetBuffer() => SettingsBuffer;
    public void UpdateBuffer(ReadOnlySpan<byte> newBuffer)
    {
        BufferSpan.UpdateBuffer(newBuffer, BufferSize);
    }
    public int SleepTimeOutMinutes
    {
        get => SettingsBuffer[SleepTimeoutOffset];
        set => Utils.SpanUtils.SetRangeValue(BufferSpan, SleepTimeoutOffset, value, MinSleepTimeout, MaxSleepTimeout,
            nameof(SleepTimeOutMinutes));
    }
    public int ResponseTime => SettingsBuffer[ResponseTimeOffset];

    public PollingRate PollingRate
    {
        get => EnumUtils.GetEnumValue<PollingRate>(SettingsBuffer, PollingRateOffset, nameof(PollingRate));
        set => EnumUtils.SetEnumValue(BufferSpan, PollingRateOffset, value, nameof(PollingRate));
    }

    public OsMode OsMode
    {
        get => EnumUtils.GetEnumValue<OsMode>( SettingsBuffer, OsModeOffset, nameof(OsMode));
        set =>  EnumUtils.SetEnumValue(BufferSpan, OsModeOffset, value, nameof(OsMode));
    }

    public int TftTime
    {
        get => SettingsBuffer[TftTimeOffset];
        set => Utils.SpanUtils.SetRangeValue(BufferSpan, TftTimeOffset, value, 0, 255, nameof(TftTime));
    }
    public double DeadZoneTopMm
    {
        get => SettingsBuffer[DeadZoneTopOffset] / 100d;
        set => Utils.SpanUtils.SetRangeValue(BufferSpan, DeadZoneTopOffset, MinDeadZone, (int)Math.Round(value * 100),
            MaxDeadZone, nameof(DeadZoneTopMm));
    }
    public double DeadZoneBottomMm
    {
        get => SettingsBuffer[DeadZoneBottomOffset] / 100d;
        set => Utils.SpanUtils.SetRangeValue(BufferSpan, DeadZoneBottomOffset, MinDeadZone, (int)Math.Round(value * 100),
            MaxDeadZone, nameof(DeadZoneBottomMm));
        
    }

    public bool StabilityMode
    {
        get => BoolPropUtils.GetBoolValue(SettingsBuffer, StabilityModeOffset);
        set => BoolPropUtils.SetBoolValue(BufferSpan, StabilityModeOffset, value);
    }
    public bool AutoCalibration
    {
        get => BoolPropUtils.GetBoolValue(SettingsBuffer, AutoCalibrationOffset);
        set => BoolPropUtils.SetBoolValue(BufferSpan, AutoCalibrationOffset, value);
    }
    public bool SingleKeyWakeUp
    {
        get => BoolPropUtils.GetBoolValue(SettingsBuffer, SingleKeyWakeUpOffset);
        set => BoolPropUtils.SetBoolValue(BufferSpan, SingleKeyWakeUpOffset, value);
    }
}