using SmartHome.Models;
using SmartHome.ViewModels;

namespace SmartHome.Services;

public interface IAuthService
{
    Task<User?> RegisterAsync(RegisterViewModel model);
    
    Task<User?> AuthenticateAsync(LoginViewModel model);
    
    Task<bool> UserExistsAsync(string username);
}
