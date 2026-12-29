using Hangfire;
using ShopMind.Data;
using ShopMind.Extensions.DependencyInjection;
using ShopMind.Hubs;

var builder = WebApplication.CreateBuilder(args);

// 1. Đăng ký MVC Controllers + Razor Views
builder.Services.AddControllersWithViews();

// 2. Đăng ký hạ tầng chung (DbContext SQL Server, Identity, Google Login, SignalR, Hangfire)
builder.Services.AddShopMindInfrastructure(builder.Configuration);

// 3. Đăng ký DI tách riêng theo 3 thành viên (CHỐNG XUNG ĐỘT GIT KHI LÀM NHÓM!)
builder.Services.AddMemberAServices();
builder.Services.AddMemberBServices();
builder.Services.AddMemberCServices();

var app = builder.Build();

// 4. Tự động Migrate Database & Seed dữ liệu mẫu (Role Admin/Customer, tài khoản Admin, sản phẩm mẫu)
await DbSeeder.SeedAsync(app.Services);

// 5. Cấu hình Middleware Pipeline (THỨ TỰ RẤT QUAN TRỌNG KHI VẤN ĐÁP!)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// UseAuthentication BẮT BUỘC đứng trước UseAuthorization (Xác thực "bạn là ai" rồi mới kiểm tra "bạn có quyền gì")
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// Dashboard giám sát tác vụ ngầm Hangfire (chỉ mở trong môi trường Development, khi lên Production gắn AuthorizationFilter)
if (app.Environment.IsDevelopment() && builder.Configuration.GetValue("Hangfire:Enabled", true))
{
    app.UseHangfireDashboard("/hangfire");
}

// Route cho khu vực Quản trị (/Admin/Dashboard/Index) - PHẢI đặt trước route mặc định!
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

// Route mặc định cho khách hàng
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Endpoint kết nối WebSocket / SignalR cho Chatbot AI streaming
app.MapHub<ChatHub>("/hubs/chat");

app.Run();
