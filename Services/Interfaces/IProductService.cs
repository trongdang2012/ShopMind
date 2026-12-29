using ShopMind.Models.Entities;

namespace ShopMind.Services.Interfaces;

/// <summary>
/// Tầng Service xử lý nghiệp vụ Sản phẩm (Thành viên C mở rộng).
/// </summary>
public interface IProductService
{
    Task<List<Product>> GetFeaturedProductsAsync(int take = 8);
}
