namespace KBSoftware.Models;

public enum Commands : byte
{
    Flush= 0,
    FactoryReset= 15,
    DeviceConfig= 16,
    DeviceSettings= 17,
    ReadKeys= 18,
    ReadLedState= 19,
    ColorArray= 20,
    ReadMarco= 21,
    ReadFn= 22,
    ReadRt= 23,
    ReadDKs= 24,
    ReadLight= 27,
    WriteSettings= 33,
    WriteKeys= 34,
    WriteLedState= 35,
    //t.getWaitSendOver(36, t.allColorPack, !0),
    WriteMarco= 37,
    WriteFn= 38,
    WriteRt= 39,
    WriteDks= 40,
    WriteLight= 43,
    ReadMusic= 50,
    WriteMusic= 66,
    WriteTft= 80,
}