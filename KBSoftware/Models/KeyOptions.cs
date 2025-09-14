using System.Collections.Immutable;
using KBSoftware.Models.Enums;

namespace KBSoftware.Models;

public static class KeyOptions
{
    public static ImmutableDictionary<int, KeyOption> NormalKeys { get; } = new Dictionary<int, KeyOption>
        {
            //normal
            { 4, new KeyOption(KeyType.Normal, "A", 4) },
            { 5, new KeyOption(KeyType.Normal, "B", 5) },
            { 6, new KeyOption(KeyType.Normal, "C", 6) },
            { 7, new KeyOption(KeyType.Normal, "D", 7) },
            { 8, new KeyOption(KeyType.Normal, "E", 8) },
            { 9, new KeyOption(KeyType.Normal, "F", 9) },
            { 10, new KeyOption(KeyType.Normal, "G", 10) },
            { 11, new KeyOption(KeyType.Normal, "H", 11) },
            { 12, new KeyOption(KeyType.Normal, "I", 12) },
            { 13, new KeyOption(KeyType.Normal, "J", 13) },
            { 14, new KeyOption(KeyType.Normal, "K", 14) },
            { 15, new KeyOption(KeyType.Normal, "L", 15) },
            { 16, new KeyOption(KeyType.Normal, "M", 16) },
            { 17, new KeyOption(KeyType.Normal, "N", 17) },
            { 18, new KeyOption(KeyType.Normal, "O", 18) },
            { 19, new KeyOption(KeyType.Normal, "P", 19) },
            { 20, new KeyOption(KeyType.Normal, "Q", 20) },
            { 21, new KeyOption(KeyType.Normal, "R", 21) },
            { 22, new KeyOption(KeyType.Normal, "S", 22) },
            { 23, new KeyOption(KeyType.Normal, "T", 23) },
            { 24, new KeyOption(KeyType.Normal, "U", 24) },
            { 25, new KeyOption(KeyType.Normal, "V", 25) },
            { 26, new KeyOption(KeyType.Normal, "W", 26) },
            { 27, new KeyOption(KeyType.Normal, "X", 27) },
            { 28, new KeyOption(KeyType.Normal, "Y", 28) },
            { 29, new KeyOption(KeyType.Normal, "Z", 29) },
            { 30, new KeyOption(KeyType.Normal, "1 !", 30) },
            { 31, new KeyOption(KeyType.Normal, "2 @", 31) },
            { 32, new KeyOption(KeyType.Normal, "3 #", 32) },
            { 33, new KeyOption(KeyType.Normal, "4 $", 33) },
            { 34, new KeyOption(KeyType.Normal, "5 %", 34) },
            { 35, new KeyOption(KeyType.Normal, "6 ^", 35) },
            { 36, new KeyOption(KeyType.Normal, "7 &", 36) },
            { 37, new KeyOption(KeyType.Normal, "8 *", 37) },
            { 38, new KeyOption(KeyType.Normal, "9 (", 38) },
            { 39, new KeyOption(KeyType.Normal, "0 )", 39) },
            { 45, new KeyOption(KeyType.Normal, "ˉ -", 45) },
            { 46, new KeyOption(KeyType.Normal, "= +", 46) },
            { 47, new KeyOption(KeyType.Normal, "[ {", 47) },
            { 48, new KeyOption(KeyType.Normal, "] }", 48) },
            { 49, new KeyOption(KeyType.Normal, "\\ |", 49) },
            { 51, new KeyOption(KeyType.Normal, "; :", 51) },
            { 52, new KeyOption(KeyType.Normal, "' \"", 52) },
            { 53, new KeyOption(KeyType.Normal, "` ~", 53) },
            { 54, new KeyOption(KeyType.Normal, ",<", 54) },
            { 55, new KeyOption(KeyType.Normal, ".>", 55) },
            { 56, new KeyOption(KeyType.Normal, "/?", 56) },
            //ext normal
            { 41, new KeyOption(KeyType.Normal, "Escape", 41) },
            { 43, new KeyOption(KeyType.Normal, "Tab", 43) },
            { 57, new KeyOption(KeyType.Normal, "Caps Lock", 57) },
            { 42, new KeyOption(KeyType.Normal, "Backspace", 42) },
            { 40, new KeyOption(KeyType.Normal, "Enter", 40) },
            { 44, new KeyOption(KeyType.Normal, "Space", 44) },
             { 101, new KeyOption(KeyType.Normal, "Super", 101) },
            { 82, new KeyOption(KeyType.Normal, "Arrow Up", 82) },
            { 81, new KeyOption(KeyType.Normal, "Arrow down", 81) },
            { 79, new KeyOption(KeyType.Normal, "Arrow Right", 79) },
            { 80, new KeyOption(KeyType.Normal, "Arrow Left", 80) },
            { 74, new KeyOption(KeyType.Normal, "Home", 74) },
            { 77, new KeyOption(KeyType.Normal, "End", 77) },
            { 73, new KeyOption(KeyType.Normal, "Insert", 73) },
            { 76, new KeyOption(KeyType.Normal, "Del", 76) },
            { 75, new KeyOption(KeyType.Normal, "Page Up", 75) },
            { 78, new KeyOption(KeyType.Normal, "Page Down", 78) },
            { 70, new KeyOption(KeyType.Normal, "Print", 70) },
            { 71, new KeyOption(KeyType.Normal, "Scroll", 71) },
            { 72, new KeyOption(KeyType.Normal, "Pause", 72) },
            { 58, new KeyOption(KeyType.Normal, "F1", 58) },
            { 59, new KeyOption(KeyType.Normal, "F2", 59) },
            { 60, new KeyOption(KeyType.Normal, "F3", 60) },
            { 61, new KeyOption(KeyType.Normal, "F4", 61) },
            { 62, new KeyOption(KeyType.Normal, "F5", 62) },
            { 63, new KeyOption(KeyType.Normal, "F6", 63) },
            { 64, new KeyOption(KeyType.Normal, "F7", 64) },
            { 65, new KeyOption(KeyType.Normal, "F8", 65) },
            { 66, new KeyOption(KeyType.Normal, "F9", 66) },
            { 67, new KeyOption(KeyType.Normal, "F10", 67) },
            { 68, new KeyOption(KeyType.Normal, "F11", 68) },
            { 69, new KeyOption(KeyType.Normal, "F12", 69) },
            { 83, new KeyOption(KeyType.Normal, "Num Lock", 83) },
            { 89, new KeyOption(KeyType.Normal, "Numpad 1", 89) },
            { 90, new KeyOption(KeyType.Normal, "Numpad 2", 90) },
            { 91, new KeyOption(KeyType.Normal, "Numpad 3", 91) },
            { 92, new KeyOption(KeyType.Normal, "Numpad 4", 92) },
            { 93, new KeyOption(KeyType.Normal, "Numpad 5", 93) },
            { 94, new KeyOption(KeyType.Normal, "Numpad 6", 94) },
            { 95, new KeyOption(KeyType.Normal, "Numpad 7", 95) },
            { 96, new KeyOption(KeyType.Normal, "Numpad 8", 96) },
            { 97, new KeyOption(KeyType.Normal, "Numpad 9", 97) },
            { 98, new KeyOption(KeyType.Normal, "Numpad 0", 98) },
            { 84, new KeyOption(KeyType.Normal, "Numpad /", 84) },
            { 99, new KeyOption(KeyType.Normal, "Numpad .", 99) },
            { 85, new KeyOption(KeyType.Normal, "Numpad *", 85) },
            { 86, new KeyOption(KeyType.Normal, "Numpad -", 86) },
            { 87, new KeyOption(KeyType.Normal, "Numpad +", 87) },
            { 88, new KeyOption(KeyType.Normal, "Numpad Enter", 88) }
        }.ToImmutableDictionary();

    public static ImmutableDictionary<int, KeyOption> MediaKeys { get; } = new Dictionary<int, KeyOption>
    {
        { 404, new KeyOption(KeyType.Media, "My Computer", 404) },
        { 402, new KeyOption(KeyType.Media, "Calculator", 402) },
        { 394, new KeyOption(KeyType.Media, "Email", 394) },
        { 387, new KeyOption(KeyType.Media, "Multi media", 387) },
        { 205, new KeyOption(KeyType.Media, "Play/Pause", 205) },
        { 183, new KeyOption(KeyType.Media, "Stop Playback", 183) },
        { 182, new KeyOption(KeyType.Media, "Previous Track", 182) },
        { 181, new KeyOption(KeyType.Media, "Next Track", 181) },
        { 233, new KeyOption(KeyType.Media, "Volume +", 233) },
        { 234, new KeyOption(KeyType.Media, "Volume -", 234) },
        { 226, new KeyOption(KeyType.Media, "Mute", 226) },
        { 547, new KeyOption(KeyType.Media, "Home", 547) },
        { 551, new KeyOption(KeyType.Media, "Refresh", 551) },
        { 549, new KeyOption(KeyType.Media, "Forward", 549) },
        { 548, new KeyOption(KeyType.Media, "Backward", 548) },
        { 554, new KeyOption(KeyType.Media, "Favorites", 554) },
        { 545, new KeyOption(KeyType.Media, "Search", 545) }
    }.ToImmutableDictionary();

    public static ImmutableDictionary<int, KeyOption> MouseButtonKeys { get; } = new Dictionary<int, KeyOption>
    {
        { 1, new KeyOption(KeyType.Mouse, "Left mouse", 1, MouseType.Button) },
        { 4, new KeyOption(KeyType.Mouse, "Middle mouse", 4, MouseType.Button) },
        { 2, new KeyOption(KeyType.Mouse, "Right mouse", 2, MouseType.Button) },
        { 16, new KeyOption(KeyType.Mouse, "Mouse forward", 16, MouseType.Button) },
        { 8, new KeyOption(KeyType.Mouse, "Mouse backward", 8, MouseType.Button) },
    }.ToImmutableDictionary();
    public static ImmutableDictionary<int, KeyOption> MouseWheelKeys { get; } = new Dictionary<int, KeyOption>
    {
        { 1, new KeyOption(KeyType.Mouse, "Scroll up", 1, MouseType.Wheel) },
        { 255, new KeyOption(KeyType.Mouse, "Scroll down", 255, MouseType.Wheel) }
    }.ToImmutableDictionary();
    public static ImmutableDictionary<int, KeyOption> SpecialKeys { get; } = new Dictionary<int, KeyOption>
    {
        { 1, new KeyOption(KeyType.Special, "Left Ctrl", 1, SpecialKeyCode:224) },
        { 16, new KeyOption(KeyType.Special, "Right Ctrl", 16, SpecialKeyCode:228) },
        { 2, new KeyOption(KeyType.Special, "Left Shift", 2, SpecialKeyCode:225) },
        { 32, new KeyOption(KeyType.Special, "Right Shift", 32, SpecialKeyCode:229) },
        { 4, new KeyOption(KeyType.Special, "Left Alt", 4, SpecialKeyCode:226) },
        { 64, new KeyOption(KeyType.Special, "Right Alt", 64, SpecialKeyCode:230) },
        { 8, new KeyOption(KeyType.Special, "Win", 8, SpecialKeyCode:2227) }
    }.ToImmutableDictionary();
}