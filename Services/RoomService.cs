using Microsoft.EntityFrameworkCore;
using SmartHome.Data;
using SmartHome.Models;
using SmartHome.ViewModels;

namespace SmartHome.Services;

public class RoomService : IRoomService
{
    private readonly AppDbContext _context;

    public RoomService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<RoomDto>> GetRoomsWithDevicesAsync()
    {
        var rooms = await _context.Rooms
            .Include(r => r.Devices)
            .ToListAsync();

        return rooms.Select(MapToRoomDto).ToList();
    }

    public async Task<RoomDto?> GetRoomByIdAsync(int id)
    {
        var room = await _context.Rooms
            .Include(r => r.Devices)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (room == null)
        {
            return null;
        }

        return MapToRoomDto(room);
    }

    public async Task<int> CreateRoomAsync(string name)
    {
        var room = new Room { Name = name };
        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();
        return room.Id;
    }

    public async Task<bool> DeleteRoomAsync(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null)
        {
            return false;
        }

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();
        return true;
    }

    private static RoomDto MapToRoomDto(Room room)
    {
        return new RoomDto
        {
            Id = room.Id,
            Name = room.Name,
            Devices = room.Devices.Select(MapToDeviceDto).ToList()
        };
    }

    private static DeviceDto MapToDeviceDto(SmartDevice device)
    {
        var dto = new DeviceDto
        {
            Id = device.Id,
            Name = device.Name,
            IsOn = device.IsOn,
            RoomId = device.RoomId,
            RoomName = device.Room?.Name ?? string.Empty,
            DeviceType = device.DeviceType
        };

        // Безпечний мапінг на основі типу спадкового класу
        if (device is SmartLight light)
        {
            dto.Brightness = light.Brightness;
        }
        else if (device is Thermostat thermostat)
        {
            dto.TargetTemperature = thermostat.TargetTemperature;
            dto.CurrentTemperature = thermostat.CurrentTemperature;
        }
        else if (device is SmartLock lockDevice)
        {
            dto.IsLocked = lockDevice.IsLocked;
        }
        else if (device is SmartFan fan)
        {
            dto.Speed = fan.Speed;
        }

        return dto;
    }
}
