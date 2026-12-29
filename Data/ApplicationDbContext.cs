using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShopMind.Models.Entities;

namespace ShopMind.Data;

/// <summary>
/// Cầu nối duy nhất giữa code C# và SQL Server.
/// Kế thừa IdentityDbContext&lt;ApplicationUser&gt; để có sẵn các bảng AspNetUsers, AspNetRoles, AspNetUserLogins (Google)...
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // --- Module Thành viên C (Sản phẩm, Danh mục, Đánh giá, Wishlist) ---
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();

    // --- Module Thành viên B (Giỏ hàng, Đơn hàng, Voucher) ---
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Voucher> Vouchers => Set<Voucher>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    // --- Module Thành viên A (FAQ, Vector Chunks cho RAG, Lịch sử Chatbot) ---
    public DbSet<FaqDocument> FaqDocuments => Set<FaqDocument>();
    public DbSet<FaqChunk> FaqChunks => Set<FaqChunk>();
    public DbSet<ChatSession> ChatSessions => Set<ChatSession>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Tự động quét và áp dụng toàn bộ các file cấu hình Fluent API trong thư mục Data/Configurations.
        // Vì sao làm vậy? Để 3 thành viên sửa cấu hình bảng ở 3 file riêng, KHÔNG đụng chung file DbContext này!
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
