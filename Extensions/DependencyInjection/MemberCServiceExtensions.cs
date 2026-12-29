using ShopMind.Repositories.Implementations;
using ShopMind.Repositories.Interfaces;
using ShopMind.Services.Implementations;
using ShopMind.Services.Interfaces;

namespace ShopMind.Extensions.DependencyInjection;

public static class MemberCServiceExtensions
{
    public static IServiceCollection AddMemberCServices(this IServiceCollection services)
    {
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICategoryService, CategoryService>();

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductService, ProductService>();

        // TODO (Thành viên C - Chặng 2..6): Đăng ký thêm các Service của C tại đây:
        // services.AddScoped<ICloudinaryService, CloudinaryService>();
        // services.AddScoped<IReviewService, ReviewService>();
        // services.AddScoped<IWishlistService, WishlistService>();

        return services;
    }
}
