# ShopMind — Website Thương Mại Điện Tử Tích Hợp Chatbot Tư Vấn Bán Hàng AI

Đồ án môn **Công nghệ .NET** xây dựng bằng **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core (SQL Server)**, **ASP.NET Core Identity + Google OAuth**, **SignalR**, **Hangfire**, **VNPay**, **GHN**, **Cloudinary** và **Google Gemini AI (RAG + Function Calling)**.

---

## 1. Tài liệu làm việc nhóm (Đọc trước khi code!)

| Tài liệu (Microsoft Word - Times New Roman, cỡ 12) | Nội dung chính |
| :--- | :--- |
| [`docs/KE_HOACH_2_TUAN.docx`](docs/KE_HOACH_2_TUAN.docx) | **Tiến độ & Phân công 14 ngày (7 Chặng x 2 ngày/chặng)** từ nhỏ đến lớn cho Thành viên A, B, C + Câu hỏi tự kiểm tra cuối mỗi chặng. |
| [`docs/HUONG_DAN_GITHUB_NHOM.docx`](docs/HUONG_DAN_GITHUB_NHOM.docx) | **Quy trình Git & GitHub chuẩn nhóm 3 người**, 5 luật chống xung đột code, cách dùng `dotnet user-secrets` bảo mật API Key. |
| [`docs/GIAI_THICH_KHUNG_VA_VAN_DAP.docx`](docs/GIAI_THICH_KHUNG_VA_VAN_DAP.docx) | **Giải thích kiến trúc `View -> Controller -> Service -> Repository -> DB`**, cơ chế RAG + Function Calling và bộ câu hỏi vấn đáp mẫu. |

---

## 2. Cấu trúc thư mục dự án

```text
ShopMind/
├── Areas/Admin/                  # Khu vực Quản trị (Dashboard, Sản phẩm, Đơn hàng, Người dùng, FAQ)
├── Controllers/                  # Tầng điều phối Request của khách hàng
├── Data/
│   ├── ApplicationDbContext.cs   # DbContext kết nối SQL Server + Identity
│   ├── Configurations/           # Fluent API tách 3 file theo A, B, C (chống xung đột)
│   ├── DbSeeder.cs               # Tự động Migrate & tạo Role Admin, sản phẩm mẫu
│   └── Migrations/               # Lịch sử phiên bản CSDL EF Core
├── Extensions/DependencyInjection/
│   ├── InfrastructureServiceExtensions.cs
│   ├── MemberAServiceExtensions.cs   # File đăng ký DI riêng của Thành viên A
│   ├── MemberBServiceExtensions.cs   # File đăng ký DI riêng của Thành viên B
│   └── MemberCServiceExtensions.cs   # File đăng ký DI riêng của Thành viên C
├── Hubs/ChatHub.cs               # SignalR Hub đẩy chữ streaming cho Chatbot AI
├── Models/
│   ├── Entities/                 # Các thực thể ánh xạ bảng CSDL dùng chung
│   ├── Enums/                    # Trạng thái đơn hàng, thanh toán, vai trò chat
│   └── Options/                  # Lớp cấu hình Gemini, VNPay, Cloudinary, GHN, SMTP
├── Repositories/                 # Tầng truy vấn dữ liệu (EF Core / LINQ)
├── Services/                     # Tầng xử lý nghiệp vụ & toán học Vector RAG
├── Views/                        # Giao diện Razor (.cshtml) + _ChatWidgetPartial.cshtml
├── Dockerfile & docker-compose.yml
└── Program.cs
```

---

## 3. Hướng dẫn chạy dự án trong 2 phút (Cho thành viên mới clone về)

### Cách 1: Chạy trực tiếp với SQL Server LocalDB (Có sẵn khi cài Visual Studio)
```powershell
git clone https://github.com/trongdang2012/ShopMind.git
cd ShopMind
git checkout develop
dotnet run
```
- Ứng dụng tự động tạo CSDL `ShopMindDb`, chạy Migration và nạp dữ liệu mẫu ngay lần chạy đầu tiên!
- **Trang chủ khách hàng & Widget Chatbot SignalR:** `https://localhost:7150` (hoặc cổng hiển thị trên Terminal)
- **Trang Quản trị (Area Admin):** `/Admin/Dashboard`
- **Giám sát tác vụ ngầm Hangfire:** `/hangfire`
- **Tài khoản Admin mẫu:** `admin@shopmind.local` / Mật khẩu: `Admin@123`

### Cách 2: Chạy bằng Docker Compose (SQL Server 2022 + Web App)
```powershell
docker compose up --build -d
```
Truy cập tại: `http://localhost:8080`

---

## 4. Phân công thành viên

- **Thành viên A (Nhóm trưởng):** Khung Solution/DI/Docker/Git, Identity + Google Login, Chatbot AI (RAG, Function Calling, SignalR), VNPay (HMAC, IPN), Hangfire, Admin FAQ.
- **Thành viên B:** Giỏ hàng, Checkout, Đơn hàng, Phí vận chuyển GHN, Voucher, Email xác nhận, Admin Đơn hàng, Dashboard Doanh thu.
- **Thành viên C:** CRUD Danh mục/Sản phẩm, Upload ảnh Cloudinary, Trang chủ/Danh sách/Chi tiết, Tìm kiếm từ khóa, Đánh giá, Wishlist, Layout/ViewComponent, Admin Người dùng; Báo cáo, Slide & Test Case.
