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
        services.AddScoped<IChatbotService, GeminiChatbotService>();

        // TODO (Thành viên A - Chặng 2..6): Đăng ký thêm các Service của A tại đây:
        // services.AddScoped<IFaqService, FaqService>();
        // services.AddScoped<IEmbeddingService, GeminiEmbeddingService>();
        // services.AddScoped<IVnPayService, VnPayService>();

        return services;
    }
}
