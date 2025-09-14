namespace KBSoftware.Models;

public enum LedMode: byte
{
    Off,
    Static,
    SingleOn,
    SingleOff,
    Stars,
    SnowFall,
    Floral,
    Breathing,
    Cycle,
    Fountain,
    Scrolling,
    Waves,
    Peaks,
    LineOn,
    HorizontalOn,
    Ripple,
    Flow,
    Triangles,
    Diagonal,
    BackAndForth,
    Custom = 0x80,
}