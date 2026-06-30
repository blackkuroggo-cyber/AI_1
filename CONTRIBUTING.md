# Hướng dẫn đóng góp dự án Leafy (Cho Team 5 người)

## 1. Branching Workflow

- Nhánh chính: `main` (Luôn phải chạy được, không push thẳng lên đây).
- Khi nhận task, tạo nhánh mới từ `main` với cú pháp: `feature/ten-tinh-nang` hoặc `fix/ten-bug`.

Ví dụ:
```bash
git checkout main
git pull origin main
git checkout -b feature/product-list
```

## 2. Quy trình Commit

Sử dụng Conventional Commits:
- `feat: thêm chức năng tìm kiếm sản phẩm`
- `fix: sửa lỗi giỏ hàng tính sai tiền`
- `style: cập nhật CSS cho nút mua hàng`
- `refactor: tối ưu code Controller`
- `docs: cập nhật README`

## 3. Pull Request (PR)

- Khi code xong, push nhánh của bạn lên GitHub:
  ```bash
  git push origin feature/product-list
  ```
- Lên GitHub tạo Pull Request (PR) vào nhánh `main`.
- Master sẽ review code và approve (cần 1 lượt approve để merge).
- Sau khi merge, nhớ xóa nhánh feature để repo gọn gàng.

## 4. Xử lý Conflict
Nếu bị conflict, pull nhánh main về nhánh feature của bạn và giải quyết cục bộ:
```bash
git checkout main
git pull origin main
git checkout feature/product-list
git merge main
# Resolve conflicts in Visual Studio
git add .
git commit -m "fix: resolve merge conflicts"
git push origin feature/product-list
```

## 5. Quy tắc chung
- KHÔNG cài thêm thư viện NuGet trừ khi có sự đồng ý của cả nhóm/Master.
- KHÔNG tự ý thay đổi file cấu trúc database (Models, DbContext) trừ khi bạn là người được giao task đó.
- Code phải compile thành công trước khi push.
