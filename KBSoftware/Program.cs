using KBSoftware.Models;
using KBSoftware.Models.Packets;
using KBSoftware.Services;

namespace KBSoftware;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        var list = KeyBoardDiscovery.GetKeyboards();
        foreach (var hidDevice in list)
        {
          
            Console.WriteLine(hidDevice);
        }

        var device = list.First();
        try
        {
           await using var keyboard = await Keyboard.CreateAsync(device);
           var asd = keyboard.KeyConfig.GetKeys();
           
           Console.WriteLine(keyboard.DeviceConfig);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
        //Console.WriteLine(string.Join(',',deviceInfo.DeviceConfigBuffer.ToArray()));
        var leds = new LedConfig
        {
            LedMode = LedMode.Fountain,
            Color = new Color(188,45,170),
            Speed = 3,
            Brightness = 5
        };
       

    }
   

}