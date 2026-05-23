using SmartHome.Models;

namespace SmartHome.ViewModels;

public class DeviceDto
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public bool IsOn { get; set; }
    
    public int RoomId { get; set; }
    
    public string RoomName { get; set; } = string.Empty;
    
    public DeviceType DeviceType { get; set; }
    
    // Специфічні властивості різних типів пристроїв
    public int? Brightness { get; set; }
    
    public double? TargetTemperature { get; set; }
    
    public double? CurrentTemperature { get; set; }
    
    public bool? IsLocked { get; set; }
    
    public int? Speed { get; set; }
}
