using System.ComponentModel.DataAnnotations;

namespace SmartHome.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Ім'я користувача є обов'язковим")]
    [Display(Name = "Ім'я користувача")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Пароль є обов'язковим")]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = string.Empty;
}
