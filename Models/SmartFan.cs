using System.ComponentModel.DataAnnotations;

namespace SmartHome.Models;

public class SmartFan : SmartDevice
{
    public SmartFan()
    {
        DeviceType = DeviceType.Fan;
    }

    [Range(1, 3)]
    public int Speed { get; set; } = 1;
}
