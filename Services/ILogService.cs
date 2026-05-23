using SmartHome.Models;
using SmartHome.ViewModels;

namespace SmartHome.Services;

public interface ILogService
{
    Task LogActionAsync(int deviceId, string deviceName, string actionDescription);

    Task<List<DeviceLog>> GetRecentLogsAsync(int count);

    Task<List<DeviceLog>> GetFilteredLogsAsync(string? deviceNameSearch, LogEventFilter eventFilter);

    Task<(int ManualCount, int AutomationCount)> GetTodayActionCountsAsync();

    Task<int> ClearAllLogsAsync();

    static bool IsAutomationLog(string actionDescription) =>
        actionDescription.StartsWith("Автоматично", StringComparison.Ordinal);
}
