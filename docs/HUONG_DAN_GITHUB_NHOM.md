# HƯỚNG DẪN SỬ DỤNG GIT & GITHUB CHUẨN NHÓM 3 NGƯỜI (KHÔNG XUNG ĐỘT CODE)

Tài liệu này giúp 3 thành viên của nhóm **ShopMind** làm việc song song qua GitHub (`https://github.com/trongdang2012/ShopMind.git`) trong suốt 2 tuần mà **không bao giờ bị mất code hay rối loạn Merge Conflict**.

---

## 1. Sơ đồ nhánh (Branching Strategy) đơn giản & an toàn nhất

Nhóm chỉ sử dụng **3 tầng nhánh** rõ ràng:

```mermaid
flowchart TD
    MAIN["main\n(Chỉ chứa bản hoàn chỉnh, ổn định để demo/nộp bài)"]
    DEV["develop\n(Nhánh tích hợp chung của nhóm sau mỗi Chặng 2 ngày)"]
    FA["feat/a-...\n(Nhánh riêng Thành viên A)"]
    FB["feat/b-...\n(Nhánh riêng Thành viên B)"]
    FC["feat/c-...\n(Nhánh riêng Thành viên C)"]

    MAIN --> DEV
    DEV --> FA
    DEV --> FB
    DEV --> FC
    FA -->|Pull Request cuối chặng| DEV
    FB -->|Pull Request cuối chặng| DEV
    FC -->|Pull Request cuối chặng| DEV
    DEV -->|Merge khi kết thúc dự án| MAIN
```

- **`main`:** Tuyệt đối KHÔNG code trực tiếp trên `main`.
- **`develop`:** Là nhánh làm chuẩn để mọi người tách nhánh mới ở đầu mỗi chặng 2 ngày và gửi Pull Request (PR) gộp về cuối mỗi chặng.
- **Nhánh tính năng cá nhân:** Đặt tên theo quy ước `<loại>/<thành-viên>-<tên-chức-năng>`:
  - Thành viên A: `feat/a-identity-auth`, `feat/a-vnpay-and-rag`, `fix/a-chat-timeout`
  - Thành viên B: `feat/b-cart-basic`, `feat/b-checkout-ghn`, `feat/b-revenue-dashboard`
  - Thành viên C: `feat/c-admin-category`, `feat/c-product-cloudinary`, `feat/c-review-admin-user`

---

## 2. Năm "Luật Vàng" chống xung đột code đã thiết kế sẵn trong ShopMind

Xung đột Git (Merge Conflict) chỉ xảy ra khi **2 người cùng sửa chung một dòng của cùng một file**. Khung dự án `ShopMind` đã triệt tiêu 95% nguy cơ này nếu cả 3 bạn tuân thủ 5 luật sau:

### Luật 1: Không sửa `Program.cs` — Ai đăng ký DI ở file riêng của người đó!
Trong thư mục `Extensions/DependencyInjection/` đã tách sẵn 3 file:
- Thành viên A chỉ thêm `services.AddScoped<...>()` vào **`MemberAServiceExtensions.cs`**.
- Thành viên B chỉ thêm `services.AddScoped<...>()` vào **`MemberBServiceExtensions.cs`**.
- Thành viên C chỉ thêm `services.AddScoped<...>()` vào **`MemberCServiceExtensions.cs`**.

### Luật 2: Quy tắc vàng về Database & EF Core Migration
Khung dự án đã tạo sẵn **đầy đủ các bảng và khóa ngoại** trong `Models/Entities/` kèm Migration `InitialCreate`.
- Nếu trong quá trình code, B hoặc C cần thêm 1 cột mới vào bảng: **Nhắn lên nhóm chat -> Nhóm trưởng A thống nhất và tạo Migration trên nhánh `develop`**, sau đó mọi người `git pull origin develop`.
- **Tuyệt đối không để 2 người cùng chạy `dotnet ef migrations add` trên 2 nhánh khác nhau cùng lúc**, vì file `ApplicationDbContextModelSnapshot.cs` sẽ bị lệch!

### Luật 3: Không bao giờ điền API Key thật vào `appsettings.json`
Nếu mỗi người điền key Gemini, Cloudinary, VNPay riêng vào `appsettings.json` rồi commit thì vừa **lộ bảo mật trên GitHub** (GitHub sẽ khóa key ngay!), vừa đè cấu hình của nhau.
Hãy mở Terminal tại thư mục dự án (hoặc chuột phải vào Project trong Visual Studio chọn **Manage User Secrets**) và chạy lệnh lưu key trên máy cá nhân:

```powershell
# Thành viên A cấu hình trên máy của A:
dotnet user-secrets set "Gemini:ApiKey" "AIzaSy..."
dotnet user-secrets set "Authentication:Google:ClientId" "..."
dotnet user-secrets set "Authentication:Google:ClientSecret" "..."
dotnet user-secrets set "VNPay:TmnCode" "..."
dotnet user-secrets set "VNPay:HashSecret" "..."

# Thành viên B cấu hình trên máy của B:
dotnet user-secrets set "GHN:Token" "..."
dotnet user-secrets set "GHN:ShopId" "123456"
dotnet user-secrets set "Smtp:SenderEmail" "yourmail@gmail.com"
dotnet user-secrets set "Smtp:AppPassword" "abcd efgh ijkl mnop"

# Thành viên C cấu hình trên máy của C:
dotnet user-secrets set "Cloudinary:CloudName" "..."
dotnet user-secrets set "Cloudinary:ApiKey" "..."
dotnet user-secrets set "Cloudinary:ApiSecret" "..."
```
*(ASP.NET Core tự động ghi đè giá trị từ `user-secrets` lên `appsettings.json` khi chạy Development mà không lưu gì vào thư mục Git!)*

### Luật 4: Tách biệt Controller & View theo từng Module
- Mỗi chức năng tạo Controller và thư mục View riêng.
- Khi cần gắn thêm thành phần lên khung giao diện chung `_Layout.cshtml` (ví dụ menu danh mục, số lượng giỏ hàng, khung chat nổi): viết thành **Partial View** hoặc **ViewComponent** ở file riêng (giống như `_ChatWidgetPartial.cshtml` đã tách sẵn), sau đó chỉ nhúng 1 dòng `<partial ... />` hoặc `@await Component.InvokeAsync(...)`.

### Luật 5: Kéo `develop` mới nhất mỗi sáng trước khi code
Luôn cập nhật code mới nhất từ nhóm trước khi bắt đầu ngày làm việc mới để nhánh của bạn không bị tụt hậu xa.

---

## 3. Quy trình 6 bước làm việc chuẩn hàng ngày (Copy & Chạy)

### Lần đầu tiên nhận dự án (Chỉ làm 1 lần duy nhất cho B và C)
*(Lưu ý: Nhóm trưởng A vào GitHub -> Settings -> Collaborators -> Add people để mời tài khoản GitHub của B và C vào repo trước).*

```powershell
# 1. Tải dự án về máy
git clone https://github.com/trongdang2012/ShopMind.git
cd ShopMind

# 2. Chuyển sang nhánh develop và chạy thử ngay
git checkout develop
dotnet run
```
*(Khi chạy `dotnet run` hoặc bấm `F5` trong Visual Studio, ứng dụng sẽ tự động tạo Database `ShopMindDb` trên LocalDB và nạp sẵn tài khoản `admin@shopmind.local` / `Admin@123` cùng sản phẩm mẫu!)*

---

### Quy trình lặp lại ở mỗi Chặng 2 ngày (Dành cho cả A, B, C)

#### Bước 1: Lấy code mới nhất từ `develop` và tạo nhánh riêng cho chặng mới
```powershell
git checkout develop
git pull origin develop
git checkout -b feat/c-admin-category
```
*(Thay `feat/c-admin-category` bằng tên nhánh phần việc của bạn).*

#### Bước 2: Viết code, chạy thử và kiểm tra không lỗi build
```powershell
dotnet build
```
*(Chỉ commit khi `dotnet build` báo `Build succeeded` 0 Error).*

#### Bước 3: Lưu công việc (Commit rõ nghĩa)
```powershell
git status
git add .
git commit -m "feat(category): hoan thanh CRUD danh muc trong Area Admin"
```

#### Bước 4: Đồng bộ với `develop` lần cuối trước khi đẩy lên GitHub
```powershell
git fetch origin
git merge origin/develop
```
*(Nếu không có ai sửa trùng file, lệnh này chạy xong ngay trong 1 giây!)*

#### Bước 5: Đẩy nhánh của mình lên GitHub
```powershell
git push -u origin feat/c-admin-category
```

#### Bước 6: Tạo Pull Request (PR) trên giao diện web GitHub
1. Mở `https://github.com/trongdang2012/ShopMind` trên trình duyệt, bấm nút màu xanh **"Compare & pull request"**.
2. Chú ý chọn đúng chiều nhánh: **`base: develop` <-- `compare: feat/c-admin-category`** *(Chú ý: gộp vào `develop`, KHÔNG gộp thẳng vào `main`!)*.
3. Điền ngắn gọn checklist có sẵn và bấm **Create pull request**.
4. Báo lên nhóm để Nhóm trưởng A kiểm tra và bấm **Merge pull request**. Xong một chặng 2 ngày sạch sẽ!

---

## 4. Cách xử lý bình tĩnh nếu lỡ gặp xung đột (Merge Conflict)

Nếu ở **Bước 4 (`git merge origin/develop`)** Git báo `CONFLICT (content): Merge conflict in ...`:
1. **Đừng hoảng và tuyệt đối KHÔNG xóa thư mục clone lại!**
2. Mở file bị báo conflict trong Visual Studio hoặc VS Code. Bạn sẽ thấy khối đánh dấu rất rõ:
   ```csharp
   <<<<<<< HEAD
   // Code bạn vừa viết trên máy bạn
   =======
   // Code mới của bạn cùng nhóm trên nhánh develop
   >>>>>>> origin/develop
   ```
3. Đa số trường hợp (ví dụ thêm 2 dòng menu cạnh nhau trong `_AdminLayout.cshtml`), bạn chỉ cần **giữ lại cả hai dòng** và xóa 3 dòng ký hiệu `<<<<<<<`, `=======`, `>>>>>>>`.
4. Chạy lại kiểm tra và hoàn tất merge:
   ```powershell
   dotnet build
   git add .
   git commit -m "chore: giai quyet xung dot menu voi develop"
   git push
   ```
