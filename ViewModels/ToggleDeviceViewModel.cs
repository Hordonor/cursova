using System.ComponentModel.DataAnnotations;

namespace SmartHome.ViewModels;

public class ToggleDeviceViewModel
{
    [Required]
    public int DeviceId { get; set; }
    
    [Display(Name = "Параметр дії")]
    public string? ActionParameter { get; set; }
}
