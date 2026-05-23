using System.Text.Json.Serialization;

namespace SmartHome.Models;

public enum DeviceType
{
    Light,
    Thermostat,
    Lock,
    Fan
}

public abstract class SmartDevice
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public bool IsOn { get; set; }
    
    public int RoomId { get; set; }
    
    [JsonIgnore]
    public Room? Room { get; set; }
    
    public DeviceType DeviceType { get; set; }
}
