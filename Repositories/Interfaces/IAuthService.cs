using RepairLoop.Models;
using RepairLoop.ViewModels;

namespace RepairLoop.Services.Interfaces
{
    public interface IAuthService
    {
        Task<(bool Success, string Message)>
            RegisterAsync(RegisterViewModel model);

        Task<(bool Success, string Message,
            User? User, List<string> Roles)>
            LoginAsync(LoginViewModel model);
    }
}