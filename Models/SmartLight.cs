using System.ComponentModel.DataAnnotations;

namespace SmartHome.Models;

public class SmartLight : SmartDevice
{
    public SmartLight()
    {
        DeviceType = DeviceType.Light;
    }

    [Range(0, 100)]
    public int Brightness { get; set; } = 100;
}
