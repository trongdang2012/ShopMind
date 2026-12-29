using ShopMind.Models.ViewModels.Auth;

namespace ShopMind.Services.Interfaces;

/// <summary>
/// Kết quả trả về thống nhất từ tầng AuthService lên AccountController.
/// </summary>
public record AuthResult(bool Succeeded, string? ErrorMessage = null, bool IsAdmin = false);

/// <summary>
/// Tầng Service xử lý nghiệp vụ Xác thực người dùng (Thành viên A - Chặng 1).
/// </summary>
public interface IAuthService
{
    Task<AuthResult> RegisterCustomerAsync(RegisterViewModel model);
    Task<AuthResult> LoginAsync(LoginViewModel model);
    Task LogoutAsync();
}
