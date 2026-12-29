using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopMind.Models.Entities;

namespace ShopMind.Data;

/// <summary>
/// Khởi tạo dữ liệu mẫu ban đầu (Role Admin/Customer, Tài khoản Admin mặc định, vài Danh mục & Sản phẩm mẫu)
/// để cả 3 thành viên kéo code về là có dữ liệu test ngay lập tức.
/// </summary>
public static class DbSeeder
{
    public const string RoleAdmin = "Admin";
    public const string RoleCustomer = "Customer";

    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // Tự động áp dụng Migration nếu DB chưa tạo hoặc chưa cập nhật
        await context.Database.MigrateAsync();

        // 1. Tạo sẵn 2 quyền cơ bản
        foreach (var roleName in new[] { RoleAdmin, RoleCustomer })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // 2. Tạo tài khoản Admin mặc định để cả nhóm đăng nhập test Area Admin
        const string adminEmail = "admin@shopmind.local";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Quản trị viên ShopMind",
                EmailConfirmed = true,
                IsActive = true
            };

            var result = await userManager.CreateAsync(adminUser, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, RoleAdmin);
            }
        }

        // 3. Tạo dữ liệu mẫu cơ bản nếu bảng Categories đang trống
        if (!await context.Categories.AnyAsync())
        {
            var catLaptop = new Category
            {
                Name = "Laptop & Máy tính",
                Slug = "laptop-may-tinh",
                Description = "Laptop học tập, văn phòng và đồ họa"
            };
            var catAccessory = new Category
            {
                Name = "Phụ kiện công nghệ",
                Slug = "phu-kien-cong-nghe",
                Description = "Chuột, bàn phím cơ, tai nghe chính hãng"
            };

            context.Categories.AddRange(catLaptop, catAccessory);
            await context.SaveChangesAsync();

            context.Products.AddRange(
                new Product
                {
                    CategoryId = catLaptop.Id,
                    Name = "Laptop ASUS Vivobook 15 OLED",
                    Slug = "laptop-asus-vivobook-15-oled",
                    ShortDescription = "Intel Core i5, RAM 16GB, SSD 512GB, màn hình OLED 15.6 inch sắc nét",
                    Description = "Phù hợp cho sinh viên CNTT lập trình .NET, thiết kế mỏng nhẹ 1.7kg, pin bền bỉ.",
                    Price = 16990000m,
                    DiscountPrice = 15490000m,
                    StockQuantity = 15
                },
                new Product
                {
                    CategoryId = catAccessory.Id,
                    Name = "Bàn phím cơ không dây Keychron K8 Pro",
                    Slug = "ban-phim-co-keychron-k8-pro",
                    ShortDescription = "Kết nối Bluetooth / Type-C, Hotswap, Red Switch gõ êm",
                    Description = "Bàn phím cơ TKL tối ưu cho lập trình viên, khung nhôm chắc chắn, hỗ trợ Windows & macOS.",
                    Price = 2390000m,
                    StockQuantity = 30
                }
            );

            context.FaqDocuments.Add(new FaqDocument
            {
                Title = "Chính sách bảo hành và đổi trả tại ShopMind",
                Category = "Bảo hành & Đổi trả",
                Content = "ShopMind hỗ trợ đổi mới 1 đổi 1 trong 7 ngày đầu nếu sản phẩm có lỗi phần cứng từ nhà sản xuất. Thời gian bảo hành tiêu chuẩn là 12 đến 24 tháng tùy dòng sản phẩm. Khách hàng vui lòng giữ nguyên hộp và phụ kiện khi gửi đổi trả."
            });

            await context.SaveChangesAsync();
        }
    }
}
