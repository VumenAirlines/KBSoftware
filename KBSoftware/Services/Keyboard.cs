using HidSharp;
using KBSoftware.Models;
using KBSoftware.Models.Packets;

namespace KBSoftware.Services;

public class Keyboard(DeviceManager deviceManager) : IAsyncDisposable
{
    private DeviceManager DeviceManager { get; } = deviceManager;

    public LedConfig LedConfig { get; } = new();
    public DeviceConfig DeviceConfig { get; } = new();
    public KeyConfig KeyConfig { get; } = new();
    public DeviceSettings DeviceSettings { get; } = new();
    
    private static readonly ILogger Logger = new CommsLogger();
    
    public static async Task<Keyboard> CreateAsync(HidDevice device, CancellationToken token = default)
    {
        var hidDeviceWrapper = new HidDeviceWrapper(device, Logger);
        var communicationStrategy = new CommunicationWrapper(hidDeviceWrapper, Logger);
        var deviceManager = new DeviceManager(communicationStrategy, Logger);
       
        var keyboard = new Keyboard(deviceManager);
        try
        {
            await keyboard.InitializeAsync(token);
            return keyboard;
        }
        catch
        {
           
            await keyboard.DisposeAsync();
            throw;
        }
    }
    private async Task InitializeAsync(CancellationToken token = default)
    {
        var tasks = new[]
        {
            GetDeviceConfig(token),
            GetDeviceSettings(token),
            GetLedState(token),
            GetKeyMapState(token)
        };

        await Task.WhenAll(tasks);
    }

    public async Task GetLedState(CancellationToken token = default) => await DeviceManager.SendCommandAndSaveAsync(Commands.ReadLedState, LedConfig, token);
    public async Task GetDeviceConfig(CancellationToken token = default) => await DeviceManager.SendCommandAndSaveAsync(Commands.DeviceConfig, DeviceConfig, token);

    public async Task GetDeviceSettings(CancellationToken token = default) =>
        await DeviceManager.SendCommandAndSaveAsync(Commands.DeviceSettings, DeviceSettings, token);

    public async Task GetKeyMapState(CancellationToken token = default) => await DeviceManager.SendCommandAndSaveAsync(Commands.ReadKeys, KeyConfig, token);

    public async Task FactoryReset(CancellationToken token = default) => await DeviceManager.SendCommandAsync(Commands.FactoryReset, new byte[]{5,0,0,0}, token);
    public async Task Flush(CancellationToken token = default) => await DeviceManager.SendCommandAsync(Commands.Flush, new byte[]{0,0,0,0}, token);


    public async ValueTask DisposeAsync()
    {
        await DeviceManager.DisposeAsync();
    }
}