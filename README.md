# 🌿 Leafy - Website Bán Cây Cảnh Mini (ASP.NET MVC)

Dự án website bán cây cảnh mini Leafy. Xây dựng bằng ASP.NET Core MVC (C#).

## 🚀 Cài đặt ban đầu cho toàn bộ thành viên

Để chạy dự án lần đầu, vui lòng làm theo các bước sau:

1. **Clone repository:**
   ```bash
   git clone https://github.com/<username>/leafy-mini-plant-shop.git
   cd leafy-mini-plant-shop/Leafy
   ```

2. **Restore các gói NuGet:** (Tất cả packages chung đã được cấu hình sẵn, không cần tự cài thêm)
   ```bash
   dotnet restore
   ```

3. **Cập nhật Database:** (Sẽ áp dụng migration và tự động seed dữ liệu mẫu)
   ```bash
   cd Leafy
   dotnet ef database update
   ```

4. **Chạy ứng dụng:**
   ```bash
   dotnet run
   ```

5. Mở trình duyệt và truy cập `http://localhost:5000` (hoặc HTTPS).

## 📦 Các gói NuGet được cài mặc định (ĐỪNG tự ý cài thêm):
- `Microsoft.AspNetCore.Identity.EntityFrameworkCore`
- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore.Tools`
- `Microsoft.EntityFrameworkCore.Design`
- `Microsoft.AspNetCore.Identity.UI`
- `Microsoft.VisualStudio.Web.CodeGeneration.Design`

## 👤 Tài khoản kiểm thử
| Vai trò | Email | Mật khẩu |
|---|---|---|
| **Admin** | `admin@leafy.vn` | `Admin@123` |
| **Khách hàng 1** | `user1@leafy.vn` | `User@123` |
| **Khách hàng 2** | `user2@leafy.vn` | `User@123` |

## 🗄️ Database Engine
- Project hiện dùng SQL Server LocalDB (`Server=(localdb)\mssqllocaldb;Database=LeafyDB;Trusted_Connection=True;`).

> Xin hãy đọc `CONTRIBUTING.md` để hiểu quy trình làm việc trên GitHub trước khi push code lên!
