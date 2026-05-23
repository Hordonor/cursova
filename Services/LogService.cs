using Microsoft.EntityFrameworkCore;
using SmartHome.Data;
using SmartHome.Models;
using SmartHome.ViewModels;

namespace SmartHome.Services;

public class LogService : ILogService
{
    private readonly AppDbContext _context;

    public LogService(AppDbContext context)
    {
        _context = context;
    }

    public async Task LogActionAsync(int deviceId, string deviceName, string actionDescription)
    {
        var log = new DeviceLog
        {
            DeviceId = deviceId,
            DeviceName = deviceName,
            ActionDescription = actionDescription,
            Timestamp = DateTime.Now
        };

        _context.DeviceLogs.Add(log);
        await _context.SaveChangesAsync();
    }

    public async Task<List<DeviceLog>> GetRecentLogsAsync(int count)
    {
        return await _context.DeviceLogs
            .OrderByDescending(l => l.Timestamp)
            .Take(count)
            .ToListAsync();
    }

    public async Task<List<DeviceLog>> GetFilteredLogsAsync(string? deviceNameSearch, LogEventFilter eventFilter)
    {
        var query = _context.DeviceLogs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(deviceNameSearch))
        {
            var search = deviceNameSearch.Trim();
            query = query.Where(l => l.DeviceName.Contains(search));
        }

        query = eventFilter switch
        {
            LogEventFilter.Manual => query.Where(l => !l.ActionDescription.StartsWith("Автоматично")),
            LogEventFilter.Automation => query.Where(l => l.ActionDescription.StartsWith("Автоматично")),
            _ => query
        };

        return await query
            .OrderByDescending(l => l.Timestamp)
            .ToListAsync();
    }

    public async Task<(int ManualCount, int AutomationCount)> GetTodayActionCountsAsync()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);

        var todayLogs = await _context.DeviceLogs
            .Where(l => l.Timestamp >= today && l.Timestamp < tomorrow)
            .Select(l => l.ActionDescription)
            .ToListAsync();

        var automation = todayLogs.Count(ILogService.IsAutomationLog);
        var manual = todayLogs.Count - automation;

        return (manual, automation);
    }

    public async Task<int> ClearAllLogsAsync()
    {
        var logs = await _context.DeviceLogs.ToListAsync();
        var count = logs.Count;

        if (count == 0)
        {
            return 0;
        }

        _context.DeviceLogs.RemoveRange(logs);
        await _context.SaveChangesAsync();
        return count;
    }
}
