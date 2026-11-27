# Website Không gian văn hóa Hồ Chí Minh trực tuyến

Đồ án môn học **Chuyên đề ASP.NET** – Trường Đại học Trà Vinh

| Thông tin | Chi tiết |
|---|---|
| Sinh viên | Nguyễn Trung Nhân |
| MSSV | 470124149 |
| Lớp | VX24TT80161 |
| Giảng viên hướng dẫn | TS. Đoàn Phước Miền |
| Công nghệ | ASP.NET Core MVC .NET 8, Entity Framework Core 8, SQL Server, ASP.NET Core Identity, Bootstrap 5 |

## Báo cáo đồ án

- Bản PDF (60 trang): [`BaoCao/BaoCao_DoAn_KGVH_HoChiMinh_NguyenTrungNhan.pdf`](BaoCao/BaoCao_DoAn_KGVH_HoChiMinh_NguyenTrungNhan.pdf)
- Bản Word: [`BaoCao/BaoCao_DoAn_KGVH_HoChiMinh_NguyenTrungNhan.docx`](BaoCao/BaoCao_DoAn_KGVH_HoChiMinh_NguyenTrungNhan.docx)
- Sơ đồ phân tích thiết kế (use case, tuần tự, hoạt động, ERD, kiến trúc): thư mục [`SoDo/`](SoDo)

## 1. Công nghệ

| Thành phần | Công nghệ |
|---|---|
| Backend | C# – ASP.NET Core MVC (.NET 8) |
| CSDL & ORM | SQL Server (Express/LocalDB) – Entity Framework Core 8 (Code First) |
| Xác thực & phân quyền | ASP.NET Core Identity, Role-based (Admin, ThanhVien) |
| Giao diện | Razor View, Bootstrap 5.3, Bootstrap Icons, Chart.js, CKEditor 5 (nạp từ CDN) |

## 2. Yêu cầu cài đặt

- Visual Studio 2022 (17.8 trở lên) với workload **ASP.NET and web development**
- .NET 8 SDK
- SQL Server 2019/2022 Express (hoặc LocalDB đi kèm Visual Studio) và SQL Server Management Studio (SSMS)
- Máy có Internet khi chạy (để tải Bootstrap, Chart.js, CKEditor, phông chữ từ CDN)

## 3. Chạy dự án

1. Giải nén, mở tệp `KhongGianVanHoaHCM.sln` bằng Visual Studio 2022.
2. Mở `KhongGianVanHoaHCM/appsettings.json`, kiểm tra chuỗi kết nối `KGVHConnection`:
   - Dùng SQL Server Express: `Server=.\\SQLEXPRESS;...` (mặc định)
   - Dùng LocalDB: `Server=(localdb)\\mssqllocaldb;...`
3. Nhấn **F5** (hoặc `dotnet run`). Ở lần chạy đầu, chương trình **tự tạo CSDL `KhongGianVanHoaHCM_DB`**, các vai trò, tài khoản mặc định và dữ liệu mẫu (lớp `Data/DbSeeder.cs`). Visual Studio sẽ tự khôi phục các gói NuGet.
4. Trình duyệt mở `https://localhost:7190` (cổng khai báo trong `Properties/launchSettings.json`; nếu cổng bị chiếm, đổi sang số khác rồi chạy lại).

> Nếu muốn dùng Migration thay vì tạo trực tiếp: xóa CSDL cũ, mở *Package Manager Console* và chạy
> `Add-Migration KhoiTao` rồi `Update-Database`. Khi dự án có Migration, `DbSeeder` sẽ tự gọi `Migrate()`.

## 4. Tài khoản mặc định

| Vai trò | Email | Mật khẩu |
|---|---|---|
| Quản trị viên | admin@kgvhhcm.local | Admin@123 |
| Thành viên (demo) | thanhvien@kgvhhcm.local | ThanhVien@123 |

Tài khoản dùng khi kiểm thử (Bảng 3.3 trong báo cáo): `sv.kiemthu@kgvhhcm.local` / `KiemThu@2026`. Tài khoản này được tạo bằng chức năng **Đăng ký** trong lúc kiểm thử nên chỉ có trong CSDL đã kiểm thử, không nằm trong dữ liệu mẫu; khi chạy trên CSDL mới, hãy đăng ký lại nếu cần.

## 5. Chức năng

**Khách / Thành viên**: trang chủ; bài viết theo chuyên mục, tìm kiếm, bình luận; biên niên sự kiện (dòng thời gian); tủ sách điện tử và đọc PDF trực tuyến (cần đăng nhập); thư viện ảnh; video tư liệu (YouTube); cuộc thi trắc nghiệm (bốc câu hỏi ngẫu nhiên, đếm ngược thời gian, tự chấm điểm, xem lại bài, bảng xếp hạng); đăng ký "Học tập và làm theo" và cập nhật kết quả; sổ cảm tưởng; đăng ký, đăng nhập, hồ sơ, đổi mật khẩu.

**Quản trị viên** (`/Admin`): bảng điều khiển thống kê có biểu đồ; quản lý chuyên mục, bài viết (trình soạn thảo CKEditor, ảnh đại diện), biên niên sự kiện, tủ sách (ảnh bìa + PDF), thư viện ảnh (tải nhiều ảnh), video; cuộc thi và ngân hàng câu hỏi, kết quả thi; duyệt/đánh giá đăng ký làm theo; duyệt bình luận, sổ cảm tưởng; quản lý người dùng (khóa/mở, phân quyền).

## 6. Cấu trúc thư mục

```
KhongGianVanHoaHCM/
├── Areas/Admin/            # Khu vực quản trị (Controllers + Views)
├── Controllers/            # Controller phía người dùng
├── Data/                   # KGVHDbContext, DbSeeder
├── Helpers/                # Hằng số, phân trang, xử lý enum, YouTube
├── Models/                 # Thực thể (Entity) ánh xạ bảng CSDL
├── Services/               # TepTinService, CuocThiService, ClaimsPrincipalFactory
├── ViewComponents/         # Menu chuyên mục
├── ViewModels/             # Mô hình dữ liệu cho View
├── Views/                  # Razor Views phía người dùng
├── App_Data/tulieu/        # Tệp PDF tư liệu (không công khai)
└── wwwroot/                # CSS, JS, ảnh tải lên (uploads)
```

## 7. Gợi ý chụp hình cho báo cáo

- Thư viện ảnh ban đầu trống: vào `/Admin/HinhAnh` tải lên ảnh do bạn tự chụp (VD: Đền thờ Bác ở Long Đức, Trà Vinh) rồi chụp trang `/ThuVienAnh` cho Hình 3.7.

- SSMS: mở CSDL `KhongGianVanHoaHCM_DB` → *Database Diagrams* → *New Database Diagram* → chọn tất cả bảng nghiệp vụ → chụp toàn màn hình.
- Chụp từng trang web ở chế độ toàn màn hình, thấy rõ thanh địa chỉ và đồng hồ hệ thống.
