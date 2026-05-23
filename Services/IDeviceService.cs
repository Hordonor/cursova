using SmartHome.Models;

namespace SmartHome.Services;

public interface IDeviceService
{
    Task<bool> TogglePowerAsync(int deviceId);
    
    Task<bool> SetBrightnessAsync(int deviceId, int brightness);
    
    Task<bool> SetTemperatureAsync(int deviceId, double targetTemperature);
    
    Task<bool> ToggleLockAsync(int deviceId);
    
    Task<bool> SetSpeedAsync(int deviceId, int speed);

    // Адмін-методи
    Task<int> AddDeviceAsync(int roomId, string name, DeviceType deviceType);
    
    Task<bool> DeleteDeviceAsync(int deviceId);
}
