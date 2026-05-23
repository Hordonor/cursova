using Microsoft.EntityFrameworkCore;
using SmartHome.Data;
using SmartHome.Models;
using SmartHome.ViewModels;

namespace SmartHome.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly AppDbContext _context;
    private readonly ILogService _logService;

    public AnalyticsService(AppDbContext context, ILogService logService)
    {
        _context = context;
        _logService = logService;
    }

    public async Task<DashboardMetricsViewModel> GetDashboardMetricsAsync()
    {
        var devices = await _context.SmartDevices.ToListAsync();
        var thermostats = await _context.Thermostats.ToListAsync();
        var (manualToday, automationToday) = await _logService.GetTodayActionCountsAsync();

        return new DashboardMetricsViewModel
        {
            TotalDevices = devices.Count,
            ActiveDevices = devices.Count(IsDeviceActive),
            AverageTemperature = thermostats.Count > 0
                ? Math.Round(thermostats.Average(t => t.CurrentTemperature), 1)
                : null,
            TodayManualActions = manualToday,
            TodayAutomationActions = automationToday
        };
    }

    private static bool IsDeviceActive(SmartDevice device) => device switch
    {
        SmartLock smartLock => smartLock.IsLocked,
        _ => device.IsOn
    };
}
