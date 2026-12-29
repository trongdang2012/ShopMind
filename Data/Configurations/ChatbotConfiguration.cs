using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopMind.Models.Entities;

namespace ShopMind.Data.Configurations;

/// <summary>
/// Cấu hình Fluent API cho các bảng thuộc phạm vi Thành viên A (FAQ, Chunks RAG, Lịch sử Chatbot).
/// </summary>
public class ChatbotConfiguration :
    IEntityTypeConfiguration<FaqChunk>,
    IEntityTypeConfiguration<ChatSession>,
    IEntityTypeConfiguration<ChatMessage>
{
    public void Configure(EntityTypeBuilder<FaqChunk> builder)
    {
        // Khi xóa tài liệu FAQ gốc thì xóa luôn các đoạn cắt nhỏ (Chunks) của tài liệu đó
        builder.HasOne(c => c.FaqDocument)
            .WithMany(d => d.Chunks)
            .HasForeignKey(c => c.FaqDocumentId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<ChatSession> builder)
    {
        builder.HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    public void Configure(EntityTypeBuilder<ChatMessage> builder)
    {
        builder.HasIndex(m => new { m.ChatSessionId, m.CreatedAt });
    }
}
