using System.Text;
using KBSoftware.Models;
using KBSoftware.Models.Enums;
using KBSoftware.Models.Packets;
using Spectre.Console;
using Color = KBSoftware.Models.Color;

namespace KBSoftware;

public struct Cell(PacketIndex? packetIndex = null, int? width = null)
{
    public PacketIndex? PacketIndex { get; set; } = packetIndex;
    public int? Width { get; init; } = width;
}
public class KeyboardRenderer(Key[] keys,DeviceConfig deviceConfig, DeviceSettings deviceSettings, LedConfig ledConfig)
{
    private readonly Cell[][] _keyboardLayout = new Cell[][]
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

    private readonly string[] Borders =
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

    private string baseCommands = "(0)Exit\n(1)Change keymap\n(2)Change Lighting";
    public void Render()
    {
        var kbContainer = new Layout("kbContainer")
        {
            Ratio = 5
        };
        var statsContainer = new Layout("statsContainer")
        {
            Ratio = 1,
        };
        var commandsContainer = new Layout("commandsContainer")
        {
            Ratio = 1
        };
        var statusLayout = new Layout("Status")
        {
            Ratio = 3
        }.SplitColumns(kbContainer, new Layout("lulz").Ratio(2).SplitColumns(statsContainer,commandsContainer));
        var kbPanel = new Panel(new Markup(GetKbString()))
        {
            BorderStyle = Style.Plain,
            Border = BoxBorder.Rounded
        };
        var commandPanel = new Panel(new Markup(baseCommands));
        var statusPanel = new Panel(new Markup( $"General:\n{GetGeneralStatusString()}\nLighting:\n{GetLedStatusString()}"));
        var layout = new Layout("Root").SplitRows(statusLayout);
        kbContainer.Update(kbPanel);
        statsContainer.Update(statusPanel);
        commandsContainer.Update(commandPanel);
        AnsiConsole.Write(layout);
    }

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
               $"Color: [rgb({ledConfig.Color.Red},{ledConfig.Color.Green},{ledConfig.Color.Blue})]{ledConfig.Color.ToHex()}[/]\n" +
               $"Brightness: {ColorRange(ledConfig.Brightness)}\n" +
               $"Speed: {ColorRange(ledConfig.Speed)}\n" +
               $"Direction: {ledConfig.Direction.ToString()}\n" +
               $"Rainbow: {ColorBool(ledConfig.IsRainbow)}\n";
    }
    public string GetKbString(params string[] highlightKeys)
    {
        Console.OutputEncoding = Encoding.UTF8;
        var sb = new StringBuilder();
        
        for (int i = 0; i < 7; i++)
        {
            sb.AppendLine(Borders[i]);
            foreach (var key in _keyboardLayout[i])
                sb.Append(FormatKey(key));
            sb.Append(Separator);
            sb.AppendLine();
        }
        sb.AppendLine(Borders[7]);
        
        
        
        
        return sb.ToString();
    }
    private string FormatKey(Cell cell)
    {
        if (cell.PacketIndex is null && cell.Width is not null)
            return cell.Width != 68 ? $"│{new string(' ', cell.Width.Value)}" : $"{new string(' ', cell.Width.Value)}";
        

        if (cell.PacketIndex is null)
            throw new ArgumentNullException(nameof(cell.PacketIndex),
                "PacketIndex cant be null when key is not a spacer");
        var key = keys.First(k => k.PacketIndex == cell.PacketIndex);
        var width = GetWidth(cell.PacketIndex.Value);
        var padding = width - key.StringValue.Length;
        if (padding <= 0)
        {
            return $"│{ key.StringValue[..width] }";
        }
        var leftPad = padding / 2;
        var rightPad = padding - leftPad;
        var paddedKey = key.StringValue;
        /*if (paddedKey.Contains('['))
            paddedKey =  paddedKey.Replace("[", "[[");
        if (paddedKey.Contains(']'))
            paddedKey =  paddedKey.Replace("]", "]]");*/
        return $"│{ new string(' ', leftPad) +paddedKey + new string(' ', rightPad)}";

    }

    private int GetWidth(PacketIndex packetIndex)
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

    private string ColorBattery(int lvl)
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

    private string ColorBool(bool value)
    {
        var color = value ? "lime" : "red";
        var text = value ? "On" : "Off";
        return $"[{color}]{text}[/]";
    }

    private string ColorPollingRate(PollingRate pollingRate)
    {
        var color = pollingRate switch
        {
            PollingRate.EightK => "lime",
            PollingRate.FourK => "yellow",
            PollingRate.OneK => "red"
        };
        var text = pollingRate switch
        {
            PollingRate.EightK => "8kHz",
            PollingRate.FourK => "4kHz",
            PollingRate.OneK => "1kHz"
        };
        return $"[{color}]{text}[/]";
    }

    private string ColorRange(int value)
    {
        var color = value switch
        {
            1 => "deeppink4_2",
            2 => "mediumvioletred",
            3 => "magenta3",
            4 => "darkviolet_1",
            5 => "purple_2"
        };
        return $"[{color}]{value}[/]";
    }
}