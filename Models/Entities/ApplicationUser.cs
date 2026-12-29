using Microsoft.AspNetCore.Identity;

namespace ShopMind.Models.Entities;

/// <summary>
/// Kế thừa IdentityUser để tận dụng sẵn hệ thống bảo mật (Password Hash, Cookie, Google Login, Role)
/// của ASP.NET Core Identity, đồng thời mở rộng thêm thông tin riêng của khách hàng ShopMind.
/// </summary>
public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public string? DefaultAddress { get; set; }

    /// <summary>
    /// Cho phép Admin khóa/mở tài khoản người dùng (phần của Thành viên C).
    /// </summary>
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
}
