using System.ComponentModel.DataAnnotations;

namespace ShopMind.Models.ViewModels.Category;

/// <summary>
/// Dữ liệu nhận từ Form Thêm mới / Chỉnh sửa Danh mục (Area Admin - Thành viên C).
/// Dùng ViewModel riêng để kiểm tra hợp lệ rõ ràng và chống Overposting.
/// </summary>
public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên danh mục.")]
    [MaxLength(120, ErrorMessage = "Tên danh mục không vượt quá 120 ký tự.")]
    [Display(Name = "Tên danh mục")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(150, ErrorMessage = "Đường dẫn (Slug) không vượt quá 150 ký tự.")]
    [Display(Name = "Đường dẫn (Slug)")]
    public string? Slug { get; set; }

    [MaxLength(500, ErrorMessage = "Mô tả không vượt quá 500 ký tự.")]
    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    [Display(Name = "Hiển thị danh mục trên cửa hàng")]
    public bool IsActive { get; set; } = true;
}
