using ShopMind.Services.Implementations;
using ShopMind.Services.Interfaces;

namespace ShopMind.Extensions.DependencyInjection;

/// <summary>
/// KHU VỰC ĐĂNG KÝ DI RIÊNG CỦA THÀNH VIÊN A (Nhóm trưởng).
/// Phụ trách: Identity, Chatbot AI (RAG, Embedding, Function Calling), VNPay (HMAC/IPN), Admin FAQ.
/// Lưu ý: Thành viên B và C KHÔNG sửa file này để tránh xung đột Git!
/// </summary>
public static class MemberAServiceExtensions
{
    public static IServiceCollection AddMemberAServices(this IServiceCollection services)
    {
        // Chặng 1: Xác thực người dùng (Đăng ký / Đăng nhập / Đăng xuất)
        services.AddScoped<IAuthService, AuthService>();

        // Khung Chatbot AI (hoàn thiện RAG & Function Calling ở Chặng 3 - 5)
        services.AddScoped<IChatbotService, GeminiChatbotService>();

        return services;
    }
}
