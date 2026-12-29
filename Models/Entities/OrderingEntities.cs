using System.ComponentModel.DataAnnotations;
using ShopMind.Models.Enums;

namespace ShopMind.Models.Entities;

/// <summary>
/// Sản phẩm trong giỏ hàng của người dùng đã đăng nhập (Thành viên B).
/// Chatbot AI (Thành viên A) cũng gọi ICartService để thực hiện tool ThemVaoGio.
/// </summary>
public class CartItem
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public int ProductId { get; set; }

    [Range(1, 999)]
    public int Quantity { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser? User { get; set; }
    public Product? Product { get; set; }
}

/// <summary>
/// Mã giảm giá (Thành viên B).
/// </summary>
public class Voucher
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [MaxLength(250)]
    public string? Description { get; set; }

    /// <summary>
    /// Phần trăm giảm giá (ví dụ: 10 = giảm 10%).
    /// </summary>
    [Range(1, 100)]
    public int DiscountPercent { get; set; }

    public decimal MaxDiscountAmount { get; set; }

    public decimal MinOrderAmount { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int UsageLimit { get; set; }

    public int UsedCount { get; set; }

    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Đơn đặt hàng (Thành viên B quản lý checkout/GHN/email/dashboard;
/// Thành viên A xử lý thanh toán VNPay HMAC/IPN và tool TraCuuDonHang).
/// </summary>
public class Order
{
    public int Id { get; set; }

    /// <summary>
    /// Mã đơn hàng hiển thị cho khách (ví dụ: SM20261229-1024).
    /// </summary>
    [Required, MaxLength(30)]
    public string OrderCode { get; set; } = string.Empty;

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string ReceiverName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string ReceiverPhone { get; set; } = string.Empty;

    [Required, MaxLength(400)]
    public string ShippingAddress { get; set; } = string.Empty;

    // Mã địa giới hành chính phục vụ tính phí ship API Giao Hàng Nhanh (GHN)
    public int? GhnProvinceId { get; set; }
    public int? GhnDistrictId { get; set; }
    [MaxLength(30)]
    public string? GhnWardCode { get; set; }

    public decimal SubTotal { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public int? VoucherId { get; set; }

    public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.COD;
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;

    /// <summary>
    /// Mã giao dịch trả về từ VNPay IPN để đối soát thanh toán.
    /// </summary>
    [MaxLength(100)]
    public string? VnpayTransactionNo { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser? User { get; set; }
    public Voucher? Voucher { get; set; }
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}

/// <summary>
/// Chi tiết từng mặt hàng trong đơn (lưu lại UnitPrice tại thời điểm mua để sau này sản phẩm đổi giá thì hóa đơn cũ không bị sai).
/// </summary>
public class OrderDetail
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public Order? Order { get; set; }
    public Product? Product { get; set; }
}
