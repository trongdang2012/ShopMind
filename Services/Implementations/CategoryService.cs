using ShopMind.Models.Entities;
using ShopMind.Models.ViewModels.Category;
using ShopMind.Repositories.Interfaces;
using ShopMind.Services.Helpers;
using ShopMind.Services.Interfaces;

namespace ShopMind.Services.Implementations;

/// <summary>
/// Triển khai nghiệp vụ quản lý Danh mục sản phẩm (Thành viên C - Chặng 1):
/// - Tự sinh Slug không dấu chuẩn SEO và tự thêm hậu tố (-2, -3...) nếu trùng UNIQUE index.
/// - Kiểm tra trùng tên danh mục trước khi lưu.
/// - Không cho xóa cứng danh mục đã có sản phẩm (do khóa ngoại DeleteBehavior.Restrict),
///   hướng dẫn Admin dùng chức năng Ẩn (IsActive = false) để bảo toàn dữ liệu.
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<List<CategoryListItemViewModel>> GetAllForAdminAsync(string? keyword = null, bool? isActive = null)
    {
        var categories = await _categoryRepository.GetAllOrderedAsync(keyword, isActive);
        var productCounts = await _categoryRepository.GetProductCountsAsync();

        return categories.Select(c => new CategoryListItemViewModel
        {
            Id = c.Id,
            Name = c.Name,
            Slug = c.Slug,
            Description = c.Description,
            IsActive = c.IsActive,
            CreatedAt = c.CreatedAt,
            ProductCount = productCounts.GetValueOrDefault(c.Id, 0)
        }).ToList();
    }

    public async Task<List<Category>> GetActiveCategoriesAsync()
    {
        return await _categoryRepository.GetActiveCategoriesAsync();
    }

    public async Task<CategoryFormViewModel?> GetByIdForEditAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null)
        {
            return null;
        }

        return new CategoryFormViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description,
            IsActive = category.IsActive
        };
    }

    public async Task<CategoryResult> CreateAsync(CategoryFormViewModel model)
    {
        var name = model.Name.Trim();
        if (await _categoryRepository.NameExistsAsync(name))
        {
            return new CategoryResult(false, $"Danh mục \"{name}\" đã tồn tại. Vui lòng chọn tên khác.");
        }

        // Nếu người dùng không nhập Slug, tự động sinh từ Tên danh mục
        var rawSlug = string.IsNullOrWhiteSpace(model.Slug) ? name : model.Slug;
        var uniqueSlug = await GenerateUniqueSlugAsync(rawSlug);

        var entity = new Category
        {
            Name = name,
            Slug = uniqueSlug,
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            IsActive = model.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await _categoryRepository.AddAsync(entity);
        await _categoryRepository.SaveChangesAsync();

        return new CategoryResult(true, $"Đã thêm danh mục \"{entity.Name}\" (slug: {entity.Slug}) thành công.");
    }

    public async Task<CategoryResult> UpdateAsync(CategoryFormViewModel model)
    {
        var entity = await _categoryRepository.GetByIdAsync(model.Id);
        if (entity == null)
        {
            return new CategoryResult(false, "Không tìm thấy danh mục cần chỉnh sửa.");
        }

        var name = model.Name.Trim();
        if (await _categoryRepository.NameExistsAsync(name, excludeId: entity.Id))
        {
            return new CategoryResult(false, $"Danh mục \"{name}\" đã tồn tại. Vui lòng chọn tên khác.");
        }

        var rawSlug = string.IsNullOrWhiteSpace(model.Slug) ? name : model.Slug;
        var uniqueSlug = await GenerateUniqueSlugAsync(rawSlug, excludeId: entity.Id);

        entity.Name = name;
        entity.Slug = uniqueSlug;
        entity.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        entity.IsActive = model.IsActive;

        _categoryRepository.Update(entity);
        await _categoryRepository.SaveChangesAsync();

        return new CategoryResult(true, $"Đã cập nhật danh mục \"{entity.Name}\" thành công.");
    }

    public async Task<CategoryResult> ToggleActiveAsync(int id)
    {
        var entity = await _categoryRepository.GetByIdAsync(id);
        if (entity == null)
        {
            return new CategoryResult(false, "Không tìm thấy danh mục.");
        }

        entity.IsActive = !entity.IsActive;
        _categoryRepository.Update(entity);
        await _categoryRepository.SaveChangesAsync();

        var statusText = entity.IsActive ? "hiển thị" : "ẩn";
        return new CategoryResult(
            true,
            $"Đã chuyển trạng thái danh mục \"{entity.Name}\" sang {statusText}.",
            entity.IsActive);
    }

    public async Task<CategoryResult> DeleteAsync(int id)
    {
        var entity = await _categoryRepository.GetByIdAsync(id);
        if (entity == null)
        {
            return new CategoryResult(false, "Không tìm thấy danh mục cần xóa.");
        }

        var productCount = await _categoryRepository.CountProductsAsync(id);
        if (productCount > 0)
        {
            return new CategoryResult(
                false,
                $"Không thể xóa cứng danh mục \"{entity.Name}\" vì đang có {productCount} sản phẩm trực thuộc. Hãy dùng chức năng Ẩn (IsActive = false) để bảo toàn dữ liệu.");
        }

        _categoryRepository.Remove(entity);
        await _categoryRepository.SaveChangesAsync();

        return new CategoryResult(true, $"Đã xóa danh mục \"{entity.Name}\" thành công.");
    }

    private async Task<string> GenerateUniqueSlugAsync(string source, int? excludeId = null)
    {
        var baseSlug = SlugHelper.GenerateSlug(source);
        if (string.IsNullOrEmpty(baseSlug))
        {
            baseSlug = "danh-muc";
        }

        var candidate = baseSlug;
        var suffix = 2;

        while (await _categoryRepository.SlugExistsAsync(candidate, excludeId))
        {
            var suffixText = $"-{suffix}";
            var maxBaseLen = 150 - suffixText.Length;
            var trimmedBase = baseSlug.Length > maxBaseLen
                ? baseSlug[..maxBaseLen].TrimEnd('-')
                : baseSlug;

            candidate = $"{trimmedBase}{suffixText}";
            suffix++;
        }

        return candidate;
    }
}
