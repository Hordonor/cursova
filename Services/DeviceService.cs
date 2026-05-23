using Microsoft.EntityFrameworkCore;
using SmartHome.Data;
using SmartHome.Models;

namespace SmartHome.Services;

public class DeviceService : IDeviceService
{
    private readonly AppDbContext _context;
    private readonly ILogService _logService;

    public DeviceService(AppDbContext context, ILogService logService)
    {
        _context = context;
        _logService = logService;
    }

    public async Task<bool> TogglePowerAsync(int deviceId)
    {
        var device = await _context.SmartDevices
            .Include(d => d.Room)
            .FirstOrDefaultAsync(d => d.Id == deviceId);

        if (device == null)
        {
            return false;
        }

        device.IsOn = !device.IsOn;
        
        var roomName = device.Room?.Name ?? "Невідома кімната";
        var stateStr = device.IsOn ? "увімкнено" : "вимкнено";
        var logMsg = $"Пристрій '{device.Name}' у кімнаті '{roomName}' {stateStr}";

        // Автоматичне логування
        await _logService.LogActionAsync(device.Id, device.Name, logMsg);
        await _context.SaveChangesAsync();
        
        return true;
    }

    public async Task<bool> SetBrightnessAsync(int deviceId, int brightness)
    {
        var device = await _context.SmartDevices
            .Include(d => d.Room)
            .FirstOrDefaultAsync(d => d.Id == deviceId);

        if (device is not SmartLight light)
        {
            return false;
        }

        if (brightness < 0 || brightness > 100)
        {
            return false;
        }

        light.Brightness = brightness;
        
        var roomName = light.Room?.Name ?? "Невідома кімната";
        var logMsg = $"Світло '{light.Name}' у кімнаті '{roomName}' змінено на рівень яскравості {brightness}%";

        // Автоматичне логування
        await _logService.LogActionAsync(light.Id, light.Name, logMsg);
        await _context.SaveChangesAsync();
        
        return true;
    }

    public async Task<bool> SetTemperatureAsync(int deviceId, double targetTemperature)
    {
        var device = await _context.SmartDevices
            .Include(d => d.Room)
            .FirstOrDefaultAsync(d => d.Id == deviceId);

        if (device is not Thermostat thermostat)
        {
            return false;
        }

        thermostat.TargetTemperature = targetTemperature;
        
        var roomName = thermostat.Room?.Name ?? "Невідома кімната";
        var logMsg = $"Температуру термостата '{thermostat.Name}' у кімнаті '{roomName}' встановлено на {targetTemperature}°C";

        // Автоматичне логування
        await _logService.LogActionAsync(thermostat.Id, thermostat.Name, logMsg);
        await _context.SaveChangesAsync();
        
        return true;
    }

    public async Task<bool> ToggleLockAsync(int deviceId)
    {
        var device = await _context.SmartDevices
            .Include(d => d.Room)
            .FirstOrDefaultAsync(d => d.Id == deviceId);

        if (device is not SmartLock smartLock)
        {
            return false;
        }

        smartLock.IsLocked = !smartLock.IsLocked;
        
        var roomName = smartLock.Room?.Name ?? "Невідома кімната";
        var lockStr = smartLock.IsLocked ? "заблоковано 🔒" : "розблоковано 🔓";
        var logMsg = $"Замок '{smartLock.Name}' у кімнаті '{roomName}' {lockStr}";

        // Автоматичне логування
        await _logService.LogActionAsync(smartLock.Id, smartLock.Name, logMsg);
        await _context.SaveChangesAsync();
        
        return true;
    }

    public async Task<bool> SetSpeedAsync(int deviceId, int speed)
    {
        var device = await _context.SmartDevices
            .Include(d => d.Room)
            .FirstOrDefaultAsync(d => d.Id == deviceId);

        if (device is not SmartFan fan)
        {
            return false;
        }

        if (speed < 1 || speed > 3)
        {
            return false;
        }

        fan.Speed = speed;
        
        var roomName = fan.Room?.Name ?? "Невідома кімната";
        var logMsg = $"Вентилятор '{fan.Name}' у кімнаті '{roomName}' перемкнуто на швидкість {speed}";

        // Автоматичне логування
        await _logService.LogActionAsync(fan.Id, fan.Name, logMsg);
        await _context.SaveChangesAsync();
        
        return true;
    }

    public async Task<int> AddDeviceAsync(int roomId, string name, DeviceType deviceType)
    {
        SmartDevice device = deviceType switch
        {
            DeviceType.Light => new SmartLight { Name = name, RoomId = roomId, IsOn = false, Brightness = 100 },
            DeviceType.Thermostat => new Thermostat { Name = name, RoomId = roomId, IsOn = false, TargetTemperature = 22.0, CurrentTemperature = 21.0 },
            DeviceType.Lock => new SmartLock { Name = name, RoomId = roomId, IsOn = true, IsLocked = true },
            DeviceType.Fan => new SmartFan { Name = name, RoomId = roomId, IsOn = false, Speed = 1 },
            _ => throw new ArgumentOutOfRangeException(nameof(deviceType), $"Невідомий тип пристрою: {deviceType}")
        };

        _context.SmartDevices.Add(device);
        await _context.SaveChangesAsync();

        // Логування створення пристрою
        var room = await _context.Rooms.FindAsync(roomId);
        var roomName = room?.Name ?? "Невідома кімната";
        await _logService.LogActionAsync(device.Id, device.Name, $"Створено новий пристрій '{device.Name}' ({deviceType}) у кімнаті '{roomName}'");

        return device.Id;
    }

    public async Task<bool> DeleteDeviceAsync(int deviceId)
    {
        var device = await _context.SmartDevices
            .Include(d => d.Room)
            .FirstOrDefaultAsync(d => d.Id == deviceId);

        if (device == null)
        {
            return false;
        }

        var roomName = device.Room?.Name ?? "Невідома кімната";
        var deviceName = device.Name;

        _context.SmartDevices.Remove(device);
        await _context.SaveChangesAsync();

        // Логування видалення пристрою
        await _logService.LogActionAsync(deviceId, deviceName, $"Видалено пристрій '{deviceName}' з кімнати '{roomName}'");

        return true;
    }
}
