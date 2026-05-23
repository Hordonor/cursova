namespace SmartHome.Models;

public class DeviceLog
{
    public int Id { get; set; }
    
    public int DeviceId { get; set; }
    
    public string DeviceName { get; set; } = string.Empty;
    
    public string ActionDescription { get; set; } = string.Empty;
    
    public DateTime Timestamp { get; set; } = DateTime.Now;
}
