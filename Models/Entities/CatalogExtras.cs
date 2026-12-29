using System.ComponentModel.DataAnnotations;

namespace ShopMind.Models.Entities;

/// <summary>
/// Ảnh phụ của sản phẩm trên Cloudinary (Thành viên C).
/// </summary>
public class ProductImage
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    [Required, MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? CloudinaryPublicId { get; set; }

    public int SortOrder { get; set; }

    public Product? Product { get; set; }
}

/// <summary>
/// Đánh giá sản phẩm từ khách hàng (Thành viên C).
/// </summary>
public class Review
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Số sao từ 1 đến 5.
    /// </summary>
    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Product? Product { get; set; }
    public ApplicationUser? User { get; set; }
}

/// <summary>
/// Danh sách sản phẩm yêu thích của người dùng (Thành viên C).
/// </summary>
public class WishlistItem
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public int ProductId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser? User { get; set; }
    public Product? Product { get; set; }
}
