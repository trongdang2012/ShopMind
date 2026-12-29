using Microsoft.EntityFrameworkCore;
using ShopMind.Data;
using ShopMind.Models.Entities;
using ShopMind.Repositories.Interfaces;

namespace ShopMind.Repositories.Implementations;

/// <summary>
/// Cài đặt truy vấn EF Core cho bảng Categories (Thành viên C - Chặng 1).
/// Mọi truy vấn đọc danh sách đều dùng AsNoTracking() để tối ưu hiệu năng.
/// </summary>
public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<List<Category>> GetAllOrderedAsync(string? keyword = null, bool? isActive = null)
    {
        var query = _dbSet.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var trimmed = keyword.Trim();
            query = query.Where(c =>
                c.Name.Contains(trimmed) ||
                c.Slug.Contains(trimmed) ||
                (c.Description != null && c.Description.Contains(trimmed)));
        }

        if (isActive.HasValue)
        {
            query = query.Where(c => c.IsActive == isActive.Value);
        }

        return await query
            .OrderByDescending(c => c.IsActive)
            .ThenBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<List<Category>> GetActiveCategoriesAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<Dictionary<int, int>> GetProductCountsAsync()
    {
        // Đếm trực tiếp bằng GROUP BY trên SQL Server, không tải toàn bộ dữ liệu bảng Products lên RAM
        return await _context.Products
            .AsNoTracking()
            .GroupBy(p => p.CategoryId)
            .Select(g => new { CategoryId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.CategoryId, x => x.Count);
    }

    public async Task<int> CountProductsAsync(int categoryId)
    {
        return await _context.Products
            .AsNoTracking()
            .CountAsync(p => p.CategoryId == categoryId);
    }

    public async Task<bool> SlugExistsAsync(string slug, int? excludeId = null)
    {
        var query = _dbSet.AsNoTracking().Where(c => c.Slug == slug);
        if (excludeId.HasValue)
        {
            query = query.Where(c => c.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }

    public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
    {
        var normalized = name.Trim().ToLower();
        var query = _dbSet.AsNoTracking().Where(c => c.Name.ToLower() == normalized);
        if (excludeId.HasValue)
        {
            query = query.Where(c => c.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }
}
