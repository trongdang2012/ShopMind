using System.ComponentModel.DataAnnotations;
using ShopMind.Models.Enums;

namespace ShopMind.Models.Entities;

/// <summary>
/// Tài liệu FAQ / Chính sách cửa hàng do Admin nhập (Thành viên A).
/// Ví dụ: Chính sách đổi trả, Chính sách bảo hành, Hướng dẫn thanh toán VNPay.
/// </summary>
public class FaqDocument
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Category { get; set; } = "Chính sách chung";

    /// <summary>
    /// Nội dung gốc có thể dài hàng nghìn từ. Khi lưu, Service sẽ cắt thành các FaqChunk (200-500 từ).
    /// </summary>
    [Required]
    public string Content { get; set; } = string.Empty;

    public bool IsPublished { get; set; } = true;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<FaqChunk> Chunks { get; set; } = new List<FaqChunk>();
}

/// <summary>
/// Đoạn văn nhỏ (200 - 500 từ) được cắt ra từ FaqDocument kèm vector EmbeddingJson.
/// Vì sao phải cắt nhỏ? Để khi tính Cosine Similarity (RAG), AI tìm đúng đoạn quy định cần thiết
/// thay vì nhồi cả bài văn dài tốn token và làm loãng độ chính xác.
/// </summary>
public class FaqChunk
{
    public int Id { get; set; }

    public int FaqDocumentId { get; set; }

    public int ChunkIndex { get; set; }

    [Required]
    public string ChunkText { get; set; } = string.Empty;

    /// <summary>
    /// Vector embedding dạng chuỗi JSON (mảng float[]).
    /// </summary>
    public string? EmbeddingJson { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public FaqDocument? FaqDocument { get; set; }
}

/// <summary>
/// Phiên hội thoại với Chatbot AI (hỗ trợ cả khách đã đăng nhập lẫn khách vãng lai qua SessionKey).
/// </summary>
public class ChatSession
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Null nếu khách chưa đăng nhập; có giá trị nếu khách đã đăng nhập (dùng để kiểm tra quyền TraCuuDonHang / ThemVaoGio).
    /// </summary>
    public string? UserId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime LastActivityAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser? User { get; set; }
    public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}

/// <summary>
/// Từng tin nhắn trong một ChatSession (dùng để lấy N lượt gần nhất đưa vào ngữ cảnh AI).
/// </summary>
public class ChatMessage
{
    public long Id { get; set; }

    public Guid ChatSessionId { get; set; }

    public ChatSenderRole SenderRole { get; set; }

    [Required]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Danh sách ID sản phẩm liên quan dạng JSON (ví dụ: "[1, 5]").
    /// Giao diện sẽ lấy thẻ sản phẩm thật (giá thật, ảnh thật) từ DB theo ID này chứ KHÔNG tin giá do AI tự viết chữ!
    /// </summary>
    [MaxLength(200)]
    public string? SuggestedProductIdsJson { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ChatSession? ChatSession { get; set; }
}
