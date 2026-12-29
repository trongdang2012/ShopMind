using ShopMind.Models.Entities;

namespace ShopMind.Repositories.Interfaces;

/// <summary>
/// Mẫu Repository chuyên biệt cho Sản phẩm (Thành viên C sẽ mở rộng thêm lọc, sắp xếp, phân trang tại đây).
/// </summary>
public interface IProductRepository : IRepository<Product>
{
    Task<List<Product>> GetFeaturedProductsAsync(int take = 8);
}
