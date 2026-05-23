using System.ComponentModel.DataAnnotations;
using SmartHome.Models;

namespace SmartHome.ViewModels;

public class CreateRoomViewModel
{
    [Required(ErrorMessage = "Назва кімнати обов'язкова")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Назва має бути від 2 до 100 символів")]
    [Display(Name = "Назва кімнати")]
    public string Name { get; set; } = string.Empty;
}

public class AddDeviceViewModel
{
    [Required]
    [Display(Name = "Кімната")]
    public int RoomId { get; set; }

    [Required(ErrorMessage = "Назва пристрою обов'язкова")]
    [StringLength(100, MinimumLength = 2)]
    [Display(Name = "Назва пристрою")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Тип пристрою")]
    public DeviceType DeviceType { get; set; } = DeviceType.Light;
}
