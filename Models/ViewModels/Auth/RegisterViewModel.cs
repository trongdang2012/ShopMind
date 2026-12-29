using System.ComponentModel.DataAnnotations;

namespace ShopMind.Models.ViewModels.Auth;

/// <summary>
/// Dữ liệu nhận từ Form Đăng ký tài khoản (Thành viên A).
/// Vì sao dùng ViewModel riêng mà không truyền thẳng ApplicationUser ra View?
/// 1. Để kiểm tra hợp lệ (Validation) bằng tiếng Việt rõ ràng ngay trên Form.
/// 2. Chống lỗ hổng Overposting (ngăn người dùng giả mạo gửi kèm cột IsActive hay PasswordHash lên Server).
/// </summary>
public class RegisterViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [MaxLength(100, ErrorMessage = "Họ và tên không vượt quá 100 ký tự.")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ Email.")]
    [EmailAddress(ErrorMessage = "Định dạng Email không hợp lệ.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
    [Display(Name = "Số điện thoại")]
    public string? PhoneNumber { get; set; }

    [MaxLength(300, ErrorMessage = "Địa chỉ không vượt quá 300 ký tự.")]
    [Display(Name = "Địa chỉ nhận hàng mặc định")]
    public string? DefaultAddress { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập lại mật khẩu xác nhận.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Mật khẩu xác nhận không khớp.")]
    [Display(Name = "Xác nhận mật khẩu")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
