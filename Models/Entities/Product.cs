using System.ComponentModel.DataAnnotations;

namespace ShopMind.Models.Entities;

/// <summary>
/// Sản phẩm của cửa hàng.
/// - Thành viên C: quản lý CRUD, upload ảnh Cloudinary, hiển thị danh sách/chi tiết.
/// - Thành viên B: kiểm tra tồn kho, tính tiền giỏ hàng & đơn hàng.
/// - Thành viên A: đọc thông tin sản phẩm để tạo vector EmbeddingJson cho RAG & Function Calling.
/// </summary>
public class Product
{
    public int Id { get; set; }

    public int CategoryId { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(220)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ShortDescription { get; set; }

    public string? Description { get; set; }

    /// <summary>
    /// Giá gốc (VNĐ). Cấu hình kiểu decimal(18,2) trong Fluent API để không bị sai số dấu phẩy động.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Giá khuyến mãi (nếu có). Null nghĩa là bán theo giá gốc.
    /// </summary>
    public decimal? DiscountPrice { get; set; }

    public int StockQuantity { get; set; }

    /// <summary>
    /// Đường dẫn ảnh đại diện lưu trên Cloudinary.
    /// </summary>
    [MaxLength(500)]
    public string? ThumbnailUrl { get; set; }

    /// <summary>
    /// PublicId của Cloudinary để khi xóa/thay ảnh thì gọi API xóa ảnh cũ trên cloud.
    /// </summary>
    [MaxLength(200)]
    public string? CloudinaryPublicId { get; set; }

    /// <summary>
    /// Vector embedding lưu dưới dạng chuỗi JSON (ví dụ: "[0.012, -0.043, ...]").
    /// Vì sao lưu JSON? Để chạy mượt trên mọi bản SQL Server / LocalDB mà không bắt cả nhóm cài extension ngoài.
    /// Khi thêm/sửa sản phẩm, Hangfire background job của Thành viên A sẽ cập nhật cột này.
    /// </summary>
    public string? EmbeddingJson { get; set; }

    public DateTime? EmbeddingUpdatedAt { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Category? Category { get; set; }
    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
