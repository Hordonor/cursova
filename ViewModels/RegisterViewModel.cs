using System.ComponentModel.DataAnnotations;

namespace SmartHome.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Ім'я користувача є обов'язковим")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "Ім'я користувача має бути від 3 до 20 символів")]
    [Display(Name = "Ім'я користувача")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Пароль є обов'язковим")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль має бути не менше 6 символів")]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Підтвердження пароля є обов'язковим")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Паролі не збігаються")]
    [Display(Name = "Підтвердження пароля")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Роль є обов'язковою")]
    [Display(Name = "Роль")]
    public string Role { get; set; } = "User"; // "Admin" або "User"
}
