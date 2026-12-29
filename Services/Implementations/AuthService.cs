using Microsoft.AspNetCore.Identity;
using ShopMind.Data;
using ShopMind.Models.Entities;
using ShopMind.Models.ViewModels.Auth;
using ShopMind.Services.Interfaces;

namespace ShopMind.Services.Implementations;

/// <summary>
/// Triển khai nghiệp vụ Đăng ký, Đăng nhập, Đăng xuất thông qua ASP.NET Core Identity.
/// Luồng chuẩn khi vấn đáp: View -> AccountController -> AuthService -> UserManager / SignInManager -> SQL Server.
/// </summary>
public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public async Task<AuthResult> RegisterCustomerAsync(RegisterViewModel model)
    {
        var normalizedEmail = model.Email.Trim();

        // 1. Kiểm tra email đã tồn tại trong bảng AspNetUsers chưa
        var existingUser = await _userManager.FindByEmailAsync(normalizedEmail);
        if (existingUser != null)
        {
            return new AuthResult(false, "Email này đã được sử dụng. Vui lòng chọn email khác hoặc đăng nhập.");
        }

        // 2. Tạo thực thể ApplicationUser mới (CHƯA lưu mật khẩu thô, UserManager sẽ tự băm PBKDF2!)
        var newUser = new ApplicationUser
        {
            UserName = normalizedEmail,
            Email = normalizedEmail,
            FullName = model.FullName.Trim(),
            PhoneNumber = model.PhoneNumber?.Trim(),
            DefaultAddress = model.DefaultAddress?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await _userManager.CreateAsync(newUser, model.Password);
        if (!createResult.Succeeded)
        {
            var errors = string.Join(" ", createResult.Errors.Select(e => TranslateIdentityError(e)));
            return new AuthResult(false, errors);
        }

        // 3. Mặc định gán Role "Customer" cho khách hàng mới đăng ký
        await _userManager.AddToRoleAsync(newUser, DbSeeder.RoleCustomer);

        // 4. Tự động đăng nhập ngay (phát hành Cookie ShopMind.Auth) để khách mua hàng luôn
        await _signInManager.SignInAsync(newUser, isPersistent: false);

        return new AuthResult(true, IsAdmin: false);
    }

    public async Task<AuthResult> LoginAsync(LoginViewModel model)
    {
        var normalizedEmail = model.Email.Trim();

        // 1. Tìm tài khoản theo Email
        var user = await _userManager.FindByEmailAsync(normalizedEmail);
        if (user == null)
        {
            // Bảo mật: Báo chung "Email hoặc mật khẩu không đúng" để kẻ xấu không dò được email nào có trong DB
            return new AuthResult(false, "Email hoặc mật khẩu không chính xác.");
        }

        // 2. Kiểm tra tài khoản có bị Admin khóa (IsActive == false ở module Thành viên C) hay không
        if (!user.IsActive)
        {
            return new AuthResult(false, "Tài khoản của bạn đang bị tạm khóa. Vui lòng liên hệ quản trị viên.");
        }

        // 3. Kiểm tra mật khẩu băm và tạo Cookie xác thực
        var signInResult = await _signInManager.PasswordSignInAsync(
            user.UserName!,
            model.Password,
            isPersistent: model.RememberMe,
            lockoutOnFailure: false);

        if (!signInResult.Succeeded)
        {
            return new AuthResult(false, "Email hoặc mật khẩu không chính xác.");
        }

        var isAdmin = await _userManager.IsInRoleAsync(user, DbSeeder.RoleAdmin);
        return new AuthResult(true, IsAdmin: isAdmin);
    }

    public async Task LogoutAsync()
    {
        // Xóa Cookie ShopMind.Auth khỏi trình duyệt
        await _signInManager.SignOutAsync();
    }

    private static string TranslateIdentityError(IdentityError error) => error.Code switch
    {
        "PasswordTooShort" => "Mật khẩu phải có ít nhất 6 ký tự.",
        "PasswordRequiresDigit" => "Mật khẩu phải chứa ít nhất 1 chữ số (0-9).",
        "DuplicateEmail" or "DuplicateUserName" => "Email này đã được đăng ký.",
        _ => error.Description
    };
}
