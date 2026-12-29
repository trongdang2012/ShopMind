using System.ComponentModel.DataAnnotations;

namespace ShopMind.Models.ViewModels.Auth;

/// <summary>
/// Dữ liệu nhận từ Form Đăng nhập (Thành viên A).
/// </summary>
public class LoginViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập Email.")]
    [EmailAddress(ErrorMessage = "Định dạng Email không hợp lệ.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Ghi nhớ đăng nhập")]
    public bool RememberMe { get; set; }

    /// <summary>
    /// Lưu lại đường dẫn trang khách đang muốn vào trước khi bị yêu cầu đăng nhập.
    /// </summary>
    public string? ReturnUrl { get; set; }
}
