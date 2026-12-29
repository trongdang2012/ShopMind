using Microsoft.EntityFrameworkCore;
using ShopMind.Data;
using ShopMind.Models.Entities;
using ShopMind.Repositories.Interfaces;

namespace ShopMind.Repositories.Implementations;

/// <summary>
/// Kế thừa Repository&lt;Product&gt; để có sẵn CRUD và bổ sung truy vấn Include(Category) cho trang chủ.
/// </summary>
public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<List<Product>> GetFeaturedProductsAsync(int take = 8)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.CreatedAt)
            .Take(take)
            .ToListAsync();
    }
}
