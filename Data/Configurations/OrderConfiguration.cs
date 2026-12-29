using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopMind.Models.Entities;

namespace ShopMind.Data.Configurations;

/// <summary>
/// Cấu hình Fluent API cho các bảng thuộc phạm vi Thành viên B (Giỏ hàng, Voucher, Đơn hàng).
/// </summary>
public class OrderConfiguration :
    IEntityTypeConfiguration<CartItem>,
    IEntityTypeConfiguration<Voucher>,
    IEntityTypeConfiguration<Order>,
    IEntityTypeConfiguration<OrderDetail>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        // Mỗi user chỉ có 1 dòng cho mỗi ProductId trong giỏ (trùng sản phẩm thì cộng dồn Quantity)
        builder.HasIndex(c => new { c.UserId, c.ProductId }).IsUnique();
    }

    public void Configure(EntityTypeBuilder<Voucher> builder)
    {
        builder.HasIndex(v => v.Code).IsUnique();
        builder.Property(v => v.MaxDiscountAmount).HasPrecision(18, 2);
        builder.Property(v => v.MinOrderAmount).HasPrecision(18, 2);
    }

    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasIndex(o => o.OrderCode).IsUnique();
        builder.Property(o => o.SubTotal).HasPrecision(18, 2);
        builder.Property(o => o.ShippingFee).HasPrecision(18, 2);
        builder.Property(o => o.DiscountAmount).HasPrecision(18, 2);
        builder.Property(o => o.TotalAmount).HasPrecision(18, 2);

        // Không bao giờ xóa đơn hàng cũ khi xóa tài khoản (giữ toàn vẹn dữ liệu kế toán)
        builder.HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<OrderDetail> builder)
    {
        builder.Property(od => od.UnitPrice).HasPrecision(18, 2);

        // Sản phẩm đã có trong đơn hàng thì không được xóa cứng (chỉ ẩn bằng IsActive = false)
        builder.HasOne(od => od.Product)
            .WithMany()
            .HasForeignKey(od => od.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
