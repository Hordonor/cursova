using SmartHome.Models;
using SmartHome.ViewModels;

namespace SmartHome.Services;

public interface IRoomService
{
    Task<List<RoomDto>> GetRoomsWithDevicesAsync();
    
    Task<RoomDto?> GetRoomByIdAsync(int id);

    // Адмін-методи
    Task<int> CreateRoomAsync(string name);
    
    Task<bool> DeleteRoomAsync(int id);
}
