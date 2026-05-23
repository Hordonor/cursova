using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartHome.Models;
using SmartHome.Services;
using SmartHome.ViewModels;

namespace SmartHome.Pages;

[Authorize]
public class IndexModel : PageModel
{
    private readonly IRoomService _roomService;
    private readonly IDeviceService _deviceService;
    private readonly ILogService _logService;
    private readonly IAnalyticsService _analyticsService;

    public IndexModel(
        IRoomService roomService,
        IDeviceService deviceService,
        ILogService logService,
        IAnalyticsService analyticsService)
    {
        _roomService = roomService;
        _deviceService = deviceService;
        _logService = logService;
        _analyticsService = analyticsService;
    }

    public List<RoomDto> Rooms { get; set; } = new();

    public List<DeviceLog> RecentLogs { get; set; } = new();

    public DashboardMetricsViewModel Metrics { get; set; } = new();

    public async Task OnGetAsync()
    {
        await LoadDataAsync();
    }

    public async Task<IActionResult> OnPostTogglePowerAsync(int deviceId)
    {
        await _deviceService.TogglePowerAsync(deviceId);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSetBrightnessAsync(int deviceId, int brightness)
    {
        await _deviceService.SetBrightnessAsync(deviceId, brightness);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSetTemperatureAsync(int deviceId, double temperature)
    {
        await _deviceService.SetTemperatureAsync(deviceId, temperature);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleLockAsync(int deviceId)
    {
        await _deviceService.ToggleLockAsync(deviceId);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSetSpeedAsync(int deviceId, int speed)
    {
        await _deviceService.SetSpeedAsync(deviceId, speed);
        return RedirectToPage();
    }

    private async Task LoadDataAsync()
    {
        Rooms = await _roomService.GetRoomsWithDevicesAsync();
        RecentLogs = await _logService.GetRecentLogsAsync(5);
        Metrics = await _analyticsService.GetDashboardMetricsAsync();
    }
}
