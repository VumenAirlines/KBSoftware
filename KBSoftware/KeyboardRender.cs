using System.Text;
using KBSoftware.Models;
using KBSoftware.Models.Enums;
using KBSoftware.Models.Packets;

namespace KBSoftware;

public struct Cell(PacketIndex? packetIndex = null, int? width = null)
{
    public PacketIndex? PacketIndex { get; set; } = packetIndex;
    public int? Width { get; init; } = width;
}
public class KeyboardRenderer(Key[] keys,DeviceConfig deviceConfig, DeviceSettings deviceSettings, LedConfig ledConfig)
{
    public readonly Cell[][] KeyboardLayout = new Cell[][]
    {
        [
            new Cell(PacketIndex.Esc),
            new Cell(PacketIndex.F1),
            new Cell(PacketIndex.F2),
            new Cell(PacketIndex.F3),
            new Cell(PacketIndex.F4),
            new Cell(PacketIndex.F5),
            new Cell(PacketIndex.F6),
            new Cell(PacketIndex.F7),
            new Cell(PacketIndex.F8),
            new Cell(PacketIndex.F9),
            new Cell(PacketIndex.F10),
            new Cell(PacketIndex.F11),
            new Cell(PacketIndex.F12),
            new Cell(PacketIndex.Del),
        ],
        [
            new Cell(PacketIndex.Tilde),
            new Cell(PacketIndex.D1),
            new Cell(PacketIndex.D2),
            new Cell(PacketIndex.D3),
            new Cell(PacketIndex.D4),
            new Cell(PacketIndex.D5),
            new Cell(PacketIndex.D6),
            new Cell(PacketIndex.D7),
            new Cell(PacketIndex.D8),
            new Cell(PacketIndex.D9),
            new Cell(PacketIndex.D0),
            new Cell(PacketIndex.Minus),
            new Cell(PacketIndex.Equal),
            new Cell(PacketIndex.Backspace),
        ],
        [
            new Cell(PacketIndex.Tab),
            new Cell(PacketIndex.Q),
            new Cell(PacketIndex.W),
            new Cell(PacketIndex.E),
            new Cell(PacketIndex.R),
            new Cell(PacketIndex.T),
            new Cell(PacketIndex.Y),
            new Cell(PacketIndex.U),
            new Cell(PacketIndex.I),
            new Cell(PacketIndex.O),
            new Cell(PacketIndex.P),
            new Cell(PacketIndex.BracketOpen),
            new Cell(PacketIndex.BracketClose),
            new Cell(PacketIndex.BackSlash),
            new Cell(PacketIndex.Home),
        ],
        [
            new Cell(PacketIndex.CapsLock),
            new Cell(PacketIndex.A),
            new Cell(PacketIndex.S),
            new Cell(PacketIndex.D),
            new Cell(PacketIndex.F),
            new Cell(PacketIndex.G),
            new Cell(PacketIndex.H),
            new Cell(PacketIndex.J),
            new Cell(PacketIndex.K),
            new Cell(PacketIndex.L),
            new Cell(PacketIndex.SemiColon),
            new Cell(PacketIndex.Quote),
            new Cell(PacketIndex.Enter),
            new Cell(PacketIndex.PageUp),
        ],
        [
            new Cell(PacketIndex.LShift),
            new Cell(PacketIndex.Z),
            new Cell(PacketIndex.X),
            new Cell(PacketIndex.C),
            new Cell(PacketIndex.V),
            new Cell(PacketIndex.B),
            new Cell(PacketIndex.N),
            new Cell(PacketIndex.M),
            new Cell(PacketIndex.Comma),
            new Cell(PacketIndex.Period),
            new Cell(PacketIndex.Slash),
            new Cell(PacketIndex.RShift),
            new Cell(PacketIndex.PageDown),
        ],
        [
            new Cell(PacketIndex.LCtrl),
            new Cell(PacketIndex.Win),
            new Cell(PacketIndex.LAlt),
            new Cell(PacketIndex.Space),
            new Cell(PacketIndex.RAlt),
            new Cell(PacketIndex.Fn),
            new Cell(PacketIndex.RCtrl),
            new Cell(PacketIndex.ArrowUp),
            new Cell(width:7),
            new Cell(PacketIndex.End),
        ],
        [
            new Cell(width:68),
            new Cell(PacketIndex.ArrowLeft),
            new Cell(PacketIndex.ArrowDown),
            new Cell(PacketIndex.ArrowRight),
        ]
    };

    private const char Separator = '│';

    private readonly string[] _borders =
    [
        "┌─────┬─────┬─────┬─────┬─────┬─────┬─────┬─────┬─────┬─────┬─────┬─────┬─────┬─────┐",
        "├─────┼─────┼─────┼─────┼─────┼─────┼─────┼─────┼─────┼─────┼─────┼─────┼─────┼─────┴───┐",
        "├─────┴───┬─┴───┬─┴───┬─┴───┬─┴───┬─┴───┬─┴───┬─┴───┬─┴───┬─┴───┬─┴───┬─┴───┬─┴───┬─────┤─────┐",
        "├─────────┴─┬───┴─┬───┴─┬───┴─┬───┴─┬───┴─┬───┴─┬───┴─┬───┴─┬───┴─┬───┴─┬───┴─┬───┴─────┼─────┤",
        "├───────────┴─┬───┴─┬───┴─┬───┴─┬───┴─┬───┴─┬───┴─┬───┴─┬───┴─┬───┴─┬───┴─┬───┴─────────┼─────┤",
        "├──────┬──────┼─────┴┬────┴─────┴─────┴─────┴─────┼─────┴┬────┴──┬──┴─────┼─────┬───────┼─────┤",
        "└──────┴──────┴──────┴────────────────────────────┴──────┴───────┴──┬─────┼─────┼─────┬─┴─────┘",
        "                                                                    └─────┴─────┴─────┘"
    ];
    

    public string GetGeneralStatusString()
    {
        return $"Battery level: {ColorBattery(deviceConfig.BatteryLvl)}\n" +
               $"Auto-Calibration: {ColorBool(deviceSettings.AutoCalibration)}\n" +
               $"Stability Mode: {ColorBool(deviceSettings.StabilityMode)}\n" +
               $"Polling Rate: {ColorPollingRate(deviceSettings.PollingRate)}\n" +
               $"Sleep TimeOut: {deviceSettings.SleepTimeOutMinutes} minutes\n" +
               $"Version: [fuchsia]{deviceConfig.Version}[/]\n";
    }

    public string GetLedStatusString()
    {
        return $"Mode: {ledConfig.LedMode.ToString()}\n" +
               $"Color: [{ledConfig.Color.ToHex()}]{ledConfig.Color.ToHex()}[/]\n" +
               $"Brightness: {ColorRange(ledConfig.Brightness)}\n" +
               $"Speed: {ColorRange(ledConfig.Speed)}\n" +
               $"Direction: {ledConfig.Direction.ToString()}\n" +
               $"Rainbow: {ColorBool(ledConfig.IsRainbow)}\n";
    }

    public string GetKbString(int? highlightRow = null, int? highlightKey = null)
    {
        Console.OutputEncoding = Encoding.UTF8;
        var sb = new StringBuilder();
        
        for (int i = 0; i < 7; i++)
        {
            if(i==highlightRow||i==highlightRow+1) 
                sb.AppendLine($"[red]{_borders[i]}[/]");
            else
                sb.AppendLine(_borders[i]);

            foreach (var key in KeyboardLayout[i])
            {
                  ;
            }

            for (int j = 0; j < KeyboardLayout[i].Length; j++)
            {
                var key = KeyboardLayout[i][j];
                sb.Append(FormatKey(key, (i == highlightRow), (j == highlightKey && i == highlightRow)));
            }
            sb.Append(i==highlightRow?$"[red]{Separator}[/]":Separator);
            sb.AppendLine();
        }
        sb.AppendLine(_borders[7]);
        
        return sb.ToString();
    }
    private string FormatKey(Cell cell, bool highlightRow = false, bool highlightKey =false)
    {
        if (cell.PacketIndex is null && cell.Width is not null)
            if (cell.Width != 68)
            {
                return  highlightRow?  $"[red]│[/]{new string(' ', cell.Width.Value)}": $"│{new string(' ', cell.Width.Value)}";
            }
            else
                return $"{new string(' ', cell.Width.Value)}";
        

        if (cell.PacketIndex is null)
            throw new ArgumentNullException(nameof(cell.PacketIndex),
                "PacketIndex cant be null when key is not a spacer");
        var key = keys.First(k => k.PacketIndex == cell.PacketIndex);
        var width = GetWidth(cell.PacketIndex.Value);
        var padding = width - key.StringValue.Length;
        var color = highlightKey ? "cyan" : "red";
        if (padding <= 0)
        {
            var tmpKey = key.StringValue[..width];
            tmpKey = $"[{color}]{tmpKey}[/]";
            return highlightRow? $"[red]│[/]{ tmpKey}" : $"│{ tmpKey }";
        }
        var leftPad = padding / 2;
        var rightPad = padding - leftPad;
        var paddedKey = key.StringValue;
        if (paddedKey.Contains('['))
            paddedKey =  paddedKey.Replace("[", "[[");
        if (paddedKey.Contains(']'))
            paddedKey =  paddedKey.Replace("]", "]]");
        if (highlightKey)
        {
            paddedKey = $"[{color}]{paddedKey}[/]";
        }
        return highlightRow? $"[red]│[/]{ new string(' ', leftPad) +paddedKey + new string(' ', rightPad)}" : 
            $"│{ new string(' ', leftPad) +paddedKey + new string(' ', rightPad)}";

    }

    private static int GetWidth(PacketIndex packetIndex)
    {
        return packetIndex switch
        {
            PacketIndex.Win or
                PacketIndex.LAlt or
                PacketIndex.RAlt or
                PacketIndex.LCtrl => 6,
                PacketIndex.Fn => 7,
            PacketIndex.RCtrl => 8,
            PacketIndex.Enter or
                PacketIndex.Tab or
                PacketIndex.Backspace => 9,
            PacketIndex.CapsLock => 11,
            PacketIndex.RShift or
                PacketIndex.LShift => 13,
            PacketIndex.Space => 28,
            _ => 5
        };
    }

    private static string ColorBattery(int lvl)
    {
        var color = lvl switch
        {
            < 20 => "red",
            < 60 => "yellow",
            <= 100 => "lime",
            _ => throw new ArgumentOutOfRangeException(nameof(lvl),$"{lvl}")
        };
        return $"[{color}]{lvl}[/]";
    }

    private static string ColorBool(bool value)
    {
        var color = value ? "lime" : "red";
        var text = value ? "On" : "Off";
        return $"[{color}]{text}[/]";
    }

    private static string ColorPollingRate(PollingRate pollingRate)
    {
        var color = pollingRate switch
        {
            PollingRate.EightK => "lime",
            PollingRate.FourK => "yellow",
            PollingRate.OneK => "red",
            _ => throw new ArgumentOutOfRangeException(nameof(pollingRate), "Invalid polling rate")
            
        };
        var text = pollingRate switch
        {
            PollingRate.EightK => "8kHz",
            PollingRate.FourK => "4kHz",
            PollingRate.OneK => "1kHz",
            _ => throw new ArgumentOutOfRangeException(nameof(pollingRate), "Invalid polling rate")
        };
        return $"[{color}]{text}[/]";
    }

    private static string ColorRange(int value)
    {
        var color = value switch
        {
            1 => "deeppink",
            2 => "mediumvioletred",
            3 => "magenta",
            4 => "darkviolet",
            5 => "purple",
            _ => throw new ArgumentOutOfRangeException(nameof(value), "Invalid input")
            
        };
        return $"[{color}]{value}[/]";
    }
}