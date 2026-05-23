namespace SmartHome.Models;

public class Thermostat : SmartDevice
{
    public Thermostat()
    {
        DeviceType = DeviceType.Thermostat;
    }

    public double TargetTemperature { get; set; } = 22.0;
    
    public double CurrentTemperature { get; set; } = 21.5;
}
