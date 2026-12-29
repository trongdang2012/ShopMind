## Mục tiêu Pull Request (PR)
- **Thành viên thực hiện:** [ ] Thành viên A  [ ] Thành viên B  [ ] Thành viên C
- **Thuộc Chặng (2 ngày/chặng):** Chặng ...
- ** Chức năng hoàn thành:**
  - ...

## Checklist tự kiểm tra trước khi gửi PR (BẮT BUỘC)
- [ ] Đã chạy `dotnet build` thành công 0 lỗi trên máy mình.
- [ ] Đã kéo code mới nhất từ nhánh `develop` về nhánh của mình (`git pull origin develop`) trước khi tạo PR.
- [ ] Không đẩy API Key thật (Gemini, VNPay, Cloudinary, GHN, Google, SMTP) vào `appsettings.json`.
- [ ] Chỉ đăng ký DI trong đúng file `MemberXServiceExtensions.cs` của mình, không sửa lấn sang file của bạn khác.
- [ ] Đã tự hiểu luồng `View -> Controller -> Service -> Repository -> DB` của phần vừa viết để sẵn sàng vấn đáp.
