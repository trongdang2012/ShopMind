using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;
using ShopMind.Services.Interfaces;

namespace ShopMind.Hubs;

/// <summary>
/// SignalR Hub đẩy từng mảnh chữ (streaming) của Chatbot AI về trình duyệt khách hàng (Thành viên A).
/// Đường dẫn kết nối từ JavaScript: /hubs/chat
/// </summary>
public class ChatHub : Hub
{
    private readonly IChatbotService _chatbotService;

    public ChatHub(IChatbotService chatbotService)
    {
        _chatbotService = chatbotService;
    }

    /// <summary>
    /// Trình duyệt gọi hàm này qua SignalR. Server đẩy lần lượt các sự kiện:
    /// ReceiveChunk -> từng mảnh câu trả lời, ReceiveCompleted -> kết thúc lượt trả lời.
    /// </summary>
    public async Task SendMessage(string? sessionIdText, string message)
    {
        var sessionId = Guid.TryParse(sessionIdText, out var parsedId)
            ? parsedId
            : Guid.NewGuid();

        // Lấy UserId từ Claims của phiên đăng nhập (CHỐNG giả mạo UserId từ phía client!)
        var currentUserId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);

        await Clients.Caller.SendAsync("SessionInitialized", sessionId.ToString());

        await foreach (var chunk in _chatbotService.StreamChatReplyAsync(
                           sessionId,
                           message,
                           currentUserId,
                           Context.ConnectionAborted))
        {
            await Clients.Caller.SendAsync("ReceiveChunk", chunk);
        }

        await Clients.Caller.SendAsync("ReceiveCompleted");
    }
}
