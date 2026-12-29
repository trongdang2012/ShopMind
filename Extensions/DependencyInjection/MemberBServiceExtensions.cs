namespace ShopMind.Extensions.DependencyInjection;

/// <summary>
/// KHU VỰC ĐĂNG KÝ DI RIÊNG CỦA THÀNH VIÊN B.
/// Phụ trách: Giỏ hàng, Checkout, Đơn hàng, Phí ship GHN, Voucher, Email xác nhận, Admin Đơn hàng & Dashboard doanh thu.
/// Lưu ý: Thành viên A và C KHÔNG sửa file này để tránh xung đột Git!
/// </summary>
public static class MemberBServiceExtensions
{
    public static IServiceCollection AddMemberBServices(this IServiceCollection services)
    {
        // TODO (Thành viên B - Chặng 2..6): Đăng ký Repository & Service của B tại đây:
        // services.AddScoped<ICartRepository, CartRepository>();
        // services.AddScoped<ICartService, CartService>();
        // services.AddScoped<IOrderRepository, OrderRepository>();
        // services.AddScoped<IOrderService, OrderService>();
        // services.AddScoped<IVoucherService, VoucherService>();
        // services.AddScoped<IGhnShippingService, GhnShippingService>();
        // services.AddScoped<IEmailService, SmtpEmailService>();

        return services;
    }
}
