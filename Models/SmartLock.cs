namespace SmartHome.Models;

public class SmartLock : SmartDevice
{
    public SmartLock()
    {
        DeviceType = DeviceType.Lock;
    }

    public bool IsLocked { get; set; } = true;
}
