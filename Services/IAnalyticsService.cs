using SmartHome.ViewModels;

namespace SmartHome.Services;

public interface IAnalyticsService
{
    Task<DashboardMetricsViewModel> GetDashboardMetricsAsync();
}
