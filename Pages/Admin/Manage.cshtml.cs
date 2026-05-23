using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartHome.Services;
using SmartHome.ViewModels;

namespace SmartHome.Pages.Admin;

[Authorize(Roles = "Admin")]
public class ManageModel : PageModel
{
    private readonly IRoomService _roomService;
    private readonly IDeviceService _deviceService;

    public ManageModel(IRoomService roomService, IDeviceService deviceService)
    {
        _roomService = roomService;
        _deviceService = deviceService;
    }

    public List<RoomDto> Rooms { get; set; } = new();

    [BindProperty]
    public CreateRoomViewModel NewRoom { get; set; } = new();

    [BindProperty]
    public AddDeviceViewModel NewDevice { get; set; } = new();

    public string? StatusMessage { get; set; }

    public async Task OnGetAsync()
    {
        await LoadRoomsAsync();
    }

    public async Task<IActionResult> OnPostCreateRoomAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadRoomsAsync();
            return Page();
        }

        await _roomService.CreateRoomAsync(NewRoom.Name.Trim());
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddDeviceAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadRoomsAsync();
            return Page();
        }

        await _deviceService.AddDeviceAsync(NewDevice.RoomId, NewDevice.Name.Trim(), NewDevice.DeviceType);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteRoomAsync(int roomId)
    {
        await _roomService.DeleteRoomAsync(roomId);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteDeviceAsync(int deviceId)
    {
        await _deviceService.DeleteDeviceAsync(deviceId);
        return RedirectToPage();
    }

    private async Task LoadRoomsAsync()
    {
        Rooms = await _roomService.GetRoomsWithDevicesAsync();
        if (Rooms.Count > 0 && NewDevice.RoomId == 0)
        {
            NewDevice.RoomId = Rooms[0].Id;
        }
    }
}
