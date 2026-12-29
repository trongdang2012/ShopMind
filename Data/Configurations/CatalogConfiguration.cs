using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopMind.Models.Entities;

namespace ShopMind.Data.Configurations;

/// <summary>
/// Cấu hình Fluent API cho các bảng thuộc phạm vi Thành viên C (Danh mục, Sản phẩm, Đánh giá, Wishlist).
/// </summary>
public class CatalogConfiguration :
    IEntityTypeConfiguration<Category>,
    IEntityTypeConfiguration<Product>,
    IEntityTypeConfiguration<Review>,
    IEntityTypeConfiguration<WishlistItem>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasIndex(c => c.Slug).IsUnique();
    }

    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasIndex(p => p.Slug).IsUnique();
        builder.Property(p => p.Price).HasPrecision(18, 2);
        builder.Property(p => p.DiscountPrice).HasPrecision(18, 2);

        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<Review> builder)
    {
        // Restrict xóa User để tránh lỗi Multiple Cascade Paths trên SQL Server
        builder.HasOne(r => r.User)
            .WithMany(u => u.Reviews)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<WishlistItem> builder)
    {
        // Mỗi user chỉ thêm 1 sản phẩm vào wishlist tối đa 1 lần
        builder.HasIndex(w => new { w.UserId, w.ProductId }).IsUnique();
    }
}
