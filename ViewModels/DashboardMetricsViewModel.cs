namespace SmartHome.ViewModels;

public class DashboardMetricsViewModel
{
    public int TotalDevices { get; set; }

    public int ActiveDevices { get; set; }

    public double? AverageTemperature { get; set; }

    public int TodayManualActions { get; set; }

    public int TodayAutomationActions { get; set; }
}
