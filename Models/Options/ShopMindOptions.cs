namespace ShopMind.Models.Options;

/// <summary>
/// Các lớp ánh xạ cấu hình từ appsettings.json hoặc User Secrets (Options Pattern).
/// Tuyệt đối KHÔNG viết cứng API Key vào code C# hay đẩy key thật lên GitHub!
/// </summary>
public class GeminiOptions
{
    public const string SectionName = "Gemini";
    public string ApiKey { get; set; } = string.Empty;
    public string ChatModel { get; set; } = "gemini-2.5-flash";
    public string EmbeddingModel { get; set; } = "gemini-embedding-001";
    public int TopK { get; set; } = 5;
    public int MaxHistoryTurns { get; set; } = 6;
}

public class VnPayOptions
{
    public const string SectionName = "VNPay";
    public string TmnCode { get; set; } = string.Empty;
    public string HashSecret { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";
    public string ReturnUrl { get; set; } = "https://localhost:7150/Payment/VnPayReturn";
}

public class CloudinaryOptions
{
    public const string SectionName = "Cloudinary";
    public string CloudName { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string ApiSecret { get; set; } = string.Empty;
}

public class GhnOptions
{
    public const string SectionName = "GHN";
    public string Token { get; set; } = string.Empty;
    public int ShopId { get; set; }
    public string BaseUrl { get; set; } = "https://dev-online-gateway.ghn.vn/shiip/public-api";
}

public class SmtpOptions
{
    public const string SectionName = "Smtp";
    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public string SenderName { get; set; } = "ShopMind Store";
    public string SenderEmail { get; set; } = string.Empty;
    public string AppPassword { get; set; } = string.Empty;
}
