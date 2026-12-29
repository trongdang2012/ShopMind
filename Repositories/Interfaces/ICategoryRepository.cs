using ShopMind.Models.Entities;

namespace ShopMind.Repositories.Interfaces;

/// <summary>
/// Repository chuyên biệt cho Danh mục sản phẩm (Thành viên C - Chặng 1).
/// Kế thừa IRepository&lt;Category&gt; và bổ sung các truy vấn kiểm tra trùng Slug/Tên, đếm số sản phẩm.
/// </summary>
public interface ICategoryRepository : IRepository<Category>
{
    Task<List<Category>> GetAllOrderedAsync(string? keyword = null, bool? isActive = null);
    Task<List<Category>> GetActiveCategoriesAsync();
    Task<Dictionary<int, int>> GetProductCountsAsync();
    Task<int> CountProductsAsync(int categoryId);
    Task<bool> SlugExistsAsync(string slug, int? excludeId = null);
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
}
