using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopMind.Models.ViewModels.Auth;
using ShopMind.Services.Interfaces;

namespace ShopMind.Controllers;

/// <summary>
/// Điều phối các yêu cầu Đăng ký, Đăng nhập, Đăng xuất, Từ chối truy cập (Thành viên A - Chặng 1).
/// Luồng chuẩn: View (.cshtml) -> AccountController -> IAuthService -> Identity / SQL Server.
/// </summary>
public class AccountController : Controller
{
    private readonly IAuthService _authService;

    public AccountController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.RegisterCustomerAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Đăng ký không thành công.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Đăng ký tài khoản thành công! Chào mừng bạn đến với ShopMind.";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.LoginAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Đăng nhập không thành công.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Đăng nhập thành công!";

        // Bảo mật chống Open Redirect: Chỉ cho phép chuyển hướng nếu ReturnUrl là đường dẫn nội bộ của web mình!
        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }

        // Nếu là Admin và không có ReturnUrl cụ thể thì đưa thẳng vào Bảng điều khiển Quản trị
        if (result.IsAdmin)
        {
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }

        return RedirectToAction("Index", "Home");
    }

    /// <summary>
    /// Bắt buộc dùng [HttpPost] + [ValidateAntiForgeryToken] cho Đăng xuất để chống tấn công CSRF
    /// (ngăn kẻ xấu nhúng thẻ img src="/Account/Logout" làm người dùng bị văng tài khoản ngoài ý muốn).
    /// </summary>
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _authService.LogoutAsync();
        TempData["SuccessMessage"] = "Bạn đã đăng xuất khỏi hệ thống.";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
