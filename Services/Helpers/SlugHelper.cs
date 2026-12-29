using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace ShopMind.Services.Helpers;

/// <summary>
/// Tiện ích chuyển đổi chuỗi tiếng Việt có dấu sang đường dẫn thân thiện SEO (Slug).
/// Ví dụ: "Laptop &amp; Máy tính" -> "laptop-may-tinh".
/// Dùng chung cho Danh mục (Chặng 1) và Sản phẩm (Chặng 2) của Thành viên C.
/// </summary>
public static partial class SlugHelper
{
    public static string GenerateSlug(string? input, int maxLength = 150)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        // 1. Xử lý riêng chữ đ/Đ trước khi tách dấu Unicode
        var normalized = input.Trim()
            .Replace('đ', 'd')
            .Replace('Đ', 'd')
            .Normalize(NormalizationForm.FormD);

        // 2. Loại bỏ toàn bộ dấu thanh/mũ (NonSpacingMark)
        var sb = new StringBuilder(normalized.Length);
        foreach (var c in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(c);
            }
        }

        var slug = sb.ToString()
            .Normalize(NormalizationForm.FormC)
            .ToLowerInvariant();

        // 3. Thay các ký tự không phải chữ cái Latin hoặc số bằng dấu gạch ngang
        slug = InvalidSlugCharsRegex().Replace(slug, "-");

        // 4. Gom nhiều dấu gạch ngang liên tiếp thành 1 và bỏ ở hai đầu
        slug = MultiHyphenRegex().Replace(slug, "-").Trim('-');

        // 5. Giới hạn độ dài an toàn theo cấu hình cột Slug trong SQL Server
        if (slug.Length > maxLength)
        {
            slug = slug[..maxLength].TrimEnd('-');
        }

        return slug;
    }

    [GeneratedRegex(@"[^a-z0-9]+")]
    private static partial Regex InvalidSlugCharsRegex();

    [GeneratedRegex(@"-{2,}")]
    private static partial Regex MultiHyphenRegex();
}
