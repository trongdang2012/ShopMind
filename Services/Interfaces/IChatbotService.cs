namespace ShopMind.Services.Interfaces;

/// <summary>
/// Khung giao tiếp Chatbot AI (Thành viên A phụ trách).
/// Hỗ trợ hỏi đáp RAG + Function Calling (TimSanPham, KiemTraTonKho, TraCuuDonHang, ThemVaoGio) + Streaming về ChatHub.
/// </summary>
public interface IChatbotService
{
    /// <summary>
    /// Xử lý câu hỏi người dùng và trả từng mảnh văn bản (token/chunk) theo thời gian thực cho SignalR.
    /// </summary>
    IAsyncEnumerable<string> StreamChatReplyAsync(
        Guid sessionId,
        string userMessage,
        string? currentUserId,
        CancellationToken cancellationToken = default);
}
