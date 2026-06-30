# HƯỚNG DẪN PHÂN CHIA NHIỆM VỤ & QUY TRÌNH GIT — DỰ ÁN LEAFY

Tài liệu này hướng dẫn cách phân chia nhiệm vụ lập trình cho nhóm **4 thành viên** trên hệ thống mã nguồn khung sườn (skeleton code) đã được thiết lập sẵn, cùng với quy trình làm việc trên GitHub để Trưởng nhóm (User) dễ dàng quản lý và duyệt code.

---

## 1. Phân chia Vai trò & Các file phụ trách

Mỗi thành viên chịu trách nhiệm độc lập trên các phần file được định nghĩa rõ ràng để tránh xung đột mã nguồn (merge conflicts):

### 🌿 THÀNH VIÊN 1: Luồng Xác thực (Authentication Flow)
* **Nhiệm vụ**: Lập trình chức năng Đăng ký, Đăng nhập, Đăng xuất, Quên mật khẩu qua AJAX API. Kết nối với ASP.NET Core Identity.
* **Các file phụ trách chính**:
  * [AccountController.cs](file:///c:/Users/aogkt/.gemini/antigravity/scratch/Leafy/Leafy/Controllers/AccountController.cs) (Tự viết logic xử lý dữ liệu và phiên đăng nhập ở các hàm `Login`, `Register`, `ForgotPassword`, `Logout`).
  * [site.js](file:///c:/Users/aogkt/.gemini/antigravity/scratch/Leafy/Leafy/wwwroot/js/site.js) (Tự hoàn thiện các hàm AJAX gửi dữ liệu form và nhận JSON trả về).
  * [_AuthModalPartial.cshtml](file:///c:/Users/aogkt/.gemini/antigravity/scratch/Leafy/Leafy/Views/Shared/_AuthModalPartial.cshtml) (Chỉnh sửa các thẻ form, bổ sung validation nếu cần).

### 🌿 THÀNH VIÊN 2: Luồng Giao diện chính & Cửa hàng (Homepage & Product Catalog)
* **Nhiệm vụ**: Lấy dữ liệu sản phẩm, danh mục, đánh giá, chi tiết cây trồng từ cơ sở dữ liệu hiển thị lên trang chủ và trang tìm kiếm/lọc sản phẩm.
* **Các file phụ trách chính**:
  * [HomeController.cs](file:///c:/Users/aogkt/.gemini/antigravity/scratch/Leafy/Leafy/Controllers/HomeController.cs) (Thay thế dữ liệu giả bằng các truy vấn LINQ/EF Core từ `ApplicationDbContext` ở các hàm `Index`, `Products`, `ProductDetail`).
  * [Index.cshtml](file:///c:/Users/aogkt/.gemini/antigravity/scratch/Leafy/Leafy/Views/Home/Index.cshtml), [Products.cshtml](file:///c:/Users/aogkt/.gemini/antigravity/scratch/Leafy/Leafy/Views/Home/Products.cshtml), [ProductDetail.cshtml](file:///c:/Users/aogkt/.gemini/antigravity/scratch/Leafy/Leafy/Views/Home/ProductDetail.cshtml) (Tối ưu giao diện, hiển thị thông tin sinh học, kích thước, ảnh đại diện của cây).

### 🌿 THÀNH VIÊN 3: Luồng Giỏ hàng & Thanh toán (Cart & Checkout Flow)
* **Nhiệm vụ**: Quản lý giỏ hàng của người dùng (thêm, sửa số lượng, xóa) và thực hiện quy trình điền thông tin đặt hàng, áp coupon giảm giá, lưu thông tin vào bảng `Order`, `OrderDetail` và hiển thị hóa đơn thành công.
* **Các file phụ trách chính**:
  * [CartController.cs](file:///c:/Users/aogkt/.gemini/antigravity/scratch/Leafy/Leafy/Controllers/CartController.cs) (Lập trình logic xử lý giỏ hàng và đặt hàng thực tế).
  * [Views/Cart/Index.cshtml](file:///c:/Users/aogkt/.gemini/antigravity/scratch/Leafy/Leafy/Views/Cart/Index.cshtml) (Trang giỏ hàng).
  * [Views/Cart/Checkout.cshtml](file:///c:/Users/aogkt/.gemini/antigravity/scratch/Leafy/Leafy/Views/Cart/Checkout.cshtml) (Trang thanh toán thông tin đơn hàng).
  * [Views/Cart/Success.cshtml](file:///c:/Users/aogkt/.gemini/antigravity/scratch/Leafy/Leafy/Views/Cart/Success.cshtml) (Trang hóa đơn thành công).

### 🌿 THÀNH VIÊN 4: Luồng Quản trị hệ thống (Admin Dashboard)
* **Nhiệm vụ**: Lập trình bảng điều khiển Admin, thống kê doanh thu/đơn hàng và các chức năng CRUD (Thêm, Sửa, Xóa) cho Danh mục (Categories) và Sản phẩm (Products/Variants).
* **Các file phụ trách chính**:
  * [AdminController.cs](file:///c:/Users/aogkt/.gemini/antigravity/scratch/Leafy/Leafy/Controllers/AdminController.cs) (Xử lý các truy vấn thống kê, viết các API POST để CRUD danh mục/sản phẩm).
  * [Views/Admin/Index.cshtml](file:///c:/Users/aogkt/.gemini/antigravity/scratch/Leafy/Leafy/Views/Admin/Index.cshtml) (Trang Dashboard quản trị).
  * [Views/Admin/Categories.cshtml](file:///c:/Users/aogkt/.gemini/antigravity/scratch/Leafy/Leafy/Views/Admin/Categories.cshtml) (Bảng danh mục, form CRUD).
  * [Views/Admin/Products.cshtml](file:///c:/Users/aogkt/.gemini/antigravity/scratch/Leafy/Leafy/Views/Admin/Products.cshtml) (Bảng sản phẩm, form CRUD).
  * [Views/Admin/Orders.cshtml](file:///c:/Users/aogkt/.gemini/antigravity/scratch/Leafy/Leafy/Views/Admin/Orders.cshtml) (Xem danh sách đơn hàng và cập nhật trạng thái đơn).

---

## 2. Quy trình làm việc trên Git & GitHub cho Nhóm

Trưởng nhóm (User) sẽ làm việc trên nhánh chính, các thành viên tạo nhánh tính năng để đẩy lên duyệt:

### Bước 1: Khởi tạo Git & Đẩy khung sườn lên kho chứa (Repository)
Trưởng nhóm thực hiện các lệnh sau tại thư mục gốc dự án:
```bash
git init
git add .
git commit -m "Initialize Leafy skeleton architecture for 4 members"
# Tạo repository trên GitHub và liên kết:
git remote add origin <URL_REPOSITORY_CUA_BAN>
git branch -M main
git push -u origin main
```

### Bước 2: Thành viên kéo mã nguồn về và tạo nhánh làm việc riêng
Mỗi thành viên cần `clone` dự án về máy và tạo nhánh tính năng đúng tên vai trò của mình:
* **Thành viên 1**: `git checkout -b feature/auth`
* **Thành viên 2**: `git checkout -b feature/storefront`
* **Thành viên 3**: `git checkout -b feature/cart-checkout`
* **Thành viên 4**: `git checkout -b feature/admin-dashboard`

### Bước 3: Lập trình và Commit code hàng ngày
Trong quá trình code, các thành viên commit code theo định dạng rõ ràng:
```bash
git add .
git commit -m "feat(auth): implement real Identity login handler in AccountController"
```

### Bước 4: Đẩy nhánh lên GitHub và tạo Pull Request (PR)
Khi hoàn thành một phần việc, thành viên đẩy nhánh của mình lên GitHub:
```bash
git push origin feature/auth
```
Sau đó, truy cập GitHub Repository của dự án, bấm vào nút **"Compare & pull request"**, đặt tiêu đề rõ ràng mô tả các thay đổi và gửi yêu cầu.

### Bước 5: Trưởng nhóm xem xét và Duyệt (Merge) code
Là Trưởng nhóm, bạn sẽ:
1. Vào mục **Pull Requests** trên GitHub.
2. Kiểm tra phần thay đổi mã nguồn (Files changed) xem có lỗi hoặc code xấu hay không.
3. Chạy thử nhánh đó trên máy cục bộ của bạn để kiểm tra tính năng.
4. Nếu đạt yêu cầu, bấm nút **"Merge pull request"** để gộp code vào nhánh `main`.
5. Yêu cầu các thành viên khác gộp code mới từ `main` về nhánh của họ để tránh xung đột:
   ```bash
   git checkout main
   git pull origin main
   git checkout <ten_nhanh_thanh_vien>
   git merge main
   ```

---

## 3. Hướng dẫn Lập trình trên Khung sườn (Skeletons)

Tất cả các vị trí cần code của từng thành viên đều được đánh dấu bằng chú thích đặc biệt:
```csharp
// =================================================================================
// TODO: THÀNH VIÊN X - [Mô tả nhiệm vụ cần viết code tại đây]
// =================================================================================
```
Mỗi thành viên chỉ cần tìm các chú thích `TODO` thuộc vai trò của mình trong các file được phân công để triển khai chức năng. Khung sườn đã được viết an toàn với cơ chế giả lập dữ liệu tĩnh (Mockup) giúp dự án **luôn luôn build thành công** và chạy thử được toàn bộ giao diện mà không gặp bất kỳ lỗi biên dịch hay 404 nào.
