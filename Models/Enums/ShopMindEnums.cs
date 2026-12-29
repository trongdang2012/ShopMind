namespace ShopMind.Models.Enums;

/// <summary>
/// Trạng thái xử lý đơn hàng (Thành viên B quản lý luồng đơn, Thành viên A dùng cho tool TraCuuDonHang).
/// </summary>
public enum OrderStatus
{
    Pending = 0,        // Chờ xác nhận
    Confirmed = 1,      // Đã xác nhận
    Shipping = 2,       // Đang giao hàng (GHN)
    Completed = 3,      // Giao thành công
    Cancelled = 4       // Đã hủy
}

/// <summary>
/// Phương thức thanh toán khi Checkout.
/// </summary>
public enum PaymentMethod
{
    COD = 0,            // Thanh toán khi nhận hàng
    VNPay = 1           // Thanh toán trực tuyến qua cổng VNPay
}

/// <summary>
/// Trạng thái thanh toán của đơn hàng.
/// </summary>
public enum PaymentStatus
{
    Unpaid = 0,         // Chưa thanh toán
    Paid = 1,           // Đã thanh toán (IPN VNPay xác nhận hoặc thu COD xong)
    Failed = 2,         // Thanh toán thất bại
    Refunded = 3        // Đã hoàn tiền
}

/// <summary>
/// Vai trò người gửi trong bảng ChatMessages (Thành viên A - Chatbot AI).
/// </summary>
public enum ChatSenderRole
{
    User = 0,           // Câu hỏi từ khách hàng
    Assistant = 1,      // Câu trả lời từ AI
    Tool = 2            // Kết quả trả về từ Function Calling (nếu cần log)
}
