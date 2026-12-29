using ShopMind.Models.Entities;
using ShopMind.Models.ViewModels.Category;

namespace ShopMind.Services.Interfaces;

/// <summary>
/// Kết quả trả về thống nhất từ tầng CategoryService lên CategoryController.
/// </summary>
public record CategoryResult(bool Succeeded, string? Message = null, bool? IsActive = null);

/// <summary>
/// Tầng Service xử lý nghiệp vụ Danh mục sản phẩm (Thành viên C - Chặng 1).
/// Luồng chuẩn: View -> Admin/CategoryController -> ICategoryService -> ICategoryRepository -> DbContext.
/// </summary>
public interface ICategoryService
{
    Task<List<CategoryListItemViewModel>> GetAllForAdminAsync(string? keyword = null, bool? isActive = null);
    Task<List<Category>> GetActiveCategoriesAsync();
    Task<CategoryFormViewModel?> GetByIdForEditAsync(int id);
    Task<CategoryResult> CreateAsync(CategoryFormViewModel model);
    Task<CategoryResult> UpdateAsync(CategoryFormViewModel model);
    Task<CategoryResult> ToggleActiveAsync(int id);
    Task<CategoryResult> DeleteAsync(int id);
}
