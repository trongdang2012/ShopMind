using System.ComponentModel.DataAnnotations;

namespace ShopMind.Models.Entities;

/// <summary>
/// Danh mục sản phẩm (Phần CRUD của Thành viên C).
/// </summary>
public class Category
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(150)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation: 1 danh mục có nhiều sản phẩm
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
