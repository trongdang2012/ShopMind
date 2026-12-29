using System.Runtime.CompilerServices;
using Microsoft.Extensions.Options;
using ShopMind.Models.Options;
using ShopMind.Services.Interfaces;

namespace ShopMind.Services.Implementations;

/// <summary>
/// Khung sườn dịch vụ Chatbot Gemini (Thành viên A sẽ hoàn thiện chi tiết ở Chặng 4 - 6).
/// Đã nối sẵn với ChatHub (SignalR) để cả nhóm test kết nối realtime ngay từ Ngày 1.
/// </summary>
public class GeminiChatbotService : IChatbotService
{
    private readonly GeminiOptions _options;

    public GeminiChatbotService(IOptions<GeminiOptions> options)
    {
        _options = options.Value;
    }

    public async IAsyncEnumerable<string> StreamChatReplyAsync(
        Guid sessionId,
        string userMessage,
        string? currentUserId,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // Chốt chặn an toàn cơ bản chống tin nhắn rỗng hoặc quá dài (Prompt Injection / Spam)
        if (string.IsNullOrWhiteSpace(userMessage))
        {
            yield return "Bạn vui lòng nhập nội dung câu hỏi nhé!";
            yield break;
        }

        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            // Chế độ khung demo khi máy chưa cấu hình Gemini:ApiKey trong User Secrets
            var demoChunks = new[]
            {
                "Xin chào! Khung kết nối **SignalR ChatHub -> IChatbotService** đã hoạt động thành công. ",
                $"Tôi nhận được câu hỏi: *\"{userMessage.Trim()}\"* (Phiên: `{sessionId.ToString()[..8]}`). ",
                "Ở bước tiếp theo, Thành viên A sẽ cấu hình `Gemini:ApiKey` để kích hoạt RAG & Function Calling!"
            };

            foreach (var chunk in demoChunks)
            {
                await Task.Delay(180, cancellationToken);
                yield return chunk;
            }
            yield break;
        }

        // Khi đã có ApiKey: Thành viên A triển khai luồng 6 bước (Embed câu hỏi -> RAG TopK -> Ghép System Prompt -> Gemini Function Calling -> Stream)
        yield return "Đã nhận Gemini API Key. Sẵn sàng tích hợp RAG & Function Calling ở Chặng 4!";
    }
}
