using ShopMind.Repositories.Implementations;
using ShopMind.Repositories.Interfaces;
using ShopMind.Services.Implementations;
using ShopMind.Services.Interfaces;

namespace ShopMind.Extensions.DependencyInjection;

/// <summary>
/// KHU VỰC ĐĂNG KÝ DI RIÊNG CỦA THÀNH VIÊN C.
/// Phụ trách: CRUD Danh mục/Sản phẩm, Upload ảnh Cloudinary, Trang chủ/Tìm kiếm từ khóa, Đánh giá, Wishlist, Admin Người dùng.
/// Lưu ý: Thành viên A và B KHÔNG sửa file này để tránh xung đột Git!
/// </summary>
public static class MemberCServiceExtensions
{
    public static IServiceCollection AddMemberCServices(this IServiceCollection services)
    {
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductService, ProductService>();

        // TODO (Thành viên C - Chặng 2..6): Đăng ký thêm các Service của C tại đây:
        // services.AddScoped<ICategoryRepository, CategoryRepository>();
        // services.AddScoped<ICategoryService, CategoryService>();
        // services.AddScoped<ICloudinaryService, CloudinaryService>();
        // services.AddScoped<IReviewService, ReviewService>();
        // services.AddScoped<IWishlistService, WishlistService>();

        return services;
    }
}
