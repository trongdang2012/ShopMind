using ShopMind.Models.Entities;
using ShopMind.Repositories.Interfaces;
using ShopMind.Services.Interfaces;

namespace ShopMind.Services.Implementations;

/// <summary>
/// Minh họa luồng chuẩn: Controller -> IProductService -> IProductRepository -> ApplicationDbContext.
/// Khi thêm/sửa sản phẩm ở các bước sau, Thành viên C sẽ gọi Cloudinary upload ảnh tại đây,
/// đồng thời đẩy Background Job Hangfire để Thành viên A tạo lại Embedding RAG.
/// </summary>
public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<Product>> GetFeaturedProductsAsync(int take = 8)
    {
        return await _productRepository.GetFeaturedProductsAsync(take);
    }
}
