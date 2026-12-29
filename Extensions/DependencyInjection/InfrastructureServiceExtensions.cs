using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ShopMind.Data;
using ShopMind.Models.Entities;
using ShopMind.Models.Options;
using ShopMind.Repositories.Implementations;
using ShopMind.Repositories.Interfaces;

namespace ShopMind.Extensions.DependencyInjection;

/// <summary>
/// Đăng ký hạ tầng dùng chung toàn hệ thống (SQL Server, Identity, Google OAuth, SignalR, Hangfire, Options).
/// Chỉ nhóm trưởng (Thành viên A) quản lý file này để tránh xung đột.
/// </summary>
public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddShopMindInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Chưa cấu hình chuỗi kết nối 'DefaultConnection' trong appsettings.json.");

        // 1. Entity Framework Core + SQL Server
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        // 2. ASP.NET Core Identity (Đăng ký, đăng nhập, phân quyền Role Admin/Customer)
        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/Account/Login";
            options.AccessDeniedPath = "/Account/AccessDenied";
            options.Cookie.Name = "ShopMind.Auth";
        });

        // 3. Google Login: chỉ kích hoạt khi đã khai báo ClientId trong User Secrets / appsettings
        // giúp các thành viên chưa cài key Google vẫn chạy web bình thường không bị văng lỗi khởi động!
        var googleClientId = configuration["Authentication:Google:ClientId"];
        var googleClientSecret = configuration["Authentication:Google:ClientSecret"];
        if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
        {
            services.AddAuthentication()
                .AddGoogle(googleOptions =>
                {
                    googleOptions.ClientId = googleClientId;
                    googleOptions.ClientSecret = googleClientSecret;
                });
        }

        // 4. Ánh xạ Options Pattern cho các API tích hợp ngoài
        services.Configure<GeminiOptions>(configuration.GetSection(GeminiOptions.SectionName));
        services.Configure<VnPayOptions>(configuration.GetSection(VnPayOptions.SectionName));
        services.Configure<CloudinaryOptions>(configuration.GetSection(CloudinaryOptions.SectionName));
        services.Configure<GhnOptions>(configuration.GetSection(GhnOptions.SectionName));
        services.Configure<SmtpOptions>(configuration.GetSection(SmtpOptions.SectionName));

        // 5. Generic Repository dùng chung & HttpClientFactory để gọi Gemini / GHN API
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddHttpClient();

        // 6. SignalR phục vụ streaming Chatbot AI theo thời gian thực
        services.AddSignalR();

        // 7. Hangfire chạy tác vụ nền (tạo Embedding khi thêm/sửa sản phẩm hoặc FAQ, gửi email đơn hàng)
        if (configuration.GetValue("Hangfire:Enabled", true))
        {
            EnsureDatabaseExistsSafe(connectionString);

            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(connectionString, new SqlServerStorageOptions
                {
                    CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                    SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                    QueuePollInterval = TimeSpan.FromSeconds(15),
                    UseRecommendedIsolationLevel = true,
                    DisableGlobalLocks = true,
                    PrepareSchemaIfNecessary = true
                }));

            services.AddHangfireServer();
        }

        return services;
    }

    /// <summary>
    /// Đảm bảo Database rỗng đã tồn tại trước khi Hangfire khởi tạo bảng [HangFire],
    /// giúp thành viên mới clone code về bấm F5 lần đầu không bị lỗi "Cannot open database".
    /// </summary>
    private static void EnsureDatabaseExistsSafe(string connectionString)
    {
        try
        {
            var builder = new SqlConnectionStringBuilder(connectionString);
            var dbName = builder.InitialCatalog;
            if (string.IsNullOrWhiteSpace(dbName))
                return;

            builder.InitialCatalog = "master";
            builder.ConnectTimeout = 5;

            using var connection = new SqlConnection(builder.ConnectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "IF DB_ID(@dbName) IS NULL EXEC('CREATE DATABASE [' + @dbName + ']');";
            command.Parameters.AddWithValue("@dbName", dbName);
            command.ExecuteNonQuery();
        }
        catch
        {
            // Bỏ qua khi chạy lệnh CLI design-time (như dotnet ef migrations add) hoặc khi chưa bật SQL Server
        }
    }
}
