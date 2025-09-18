using KBSoftware.Models;
using KBSoftware.Models.Packets;
using KBSoftware.Services;

namespace KBSoftware;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        var list = DeviceManager.GetKeyboards();
        foreach (var hidDevice in list)
        {
          
            Console.WriteLine(hidDevice);
        }

        var device = list.First();
        var deviceWrapper = new HidDeviceWrapper(device);
        var comms = new CommunicationWrapper(deviceWrapper);
        var deviceInfo = new DeviceConfig();
        var manager = new DeviceManager(deviceWrapper, comms);
        var res = await manager.SendCommandAsync(Commands.DeviceInfo, deviceInfo.DeviceConfigBuffer.ToArray());
        deviceInfo.UpdateBuffer(res.Span);
        Console.WriteLine(string.Join(',',deviceInfo.DeviceConfigBuffer.ToArray()));
        var leds = new LedConfig
        {
            LedMode = LedMode.Fountain,
            Color = new Color(188,45,170),
            Speed = 3,
            Brightness = 5
        };
        var led = await manager.SendCommandAsync(Commands.WriteLed, leds.LedConfigBuffer.ToArray());
        leds.UpdateBuffer(led.Span);
        Console.WriteLine(string.Join(',',led.ToArray()));

    }
   

}