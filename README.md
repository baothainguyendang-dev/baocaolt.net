# BÁO CÁO ĐỒ ÁN / BÀI TẬP THỰC HÀNH LẬP TRÌNH C# WINFORMS

## I. THÔNG TIN NHÓM SINH VIÊN & DỰ ÁN
- **Lớp học phần:** Lập trình .NET - Mã Lớp: [Điền Mã Lớp]
- **Đề tài:** Hệ thống Quản lý Bán hàng - Quán Xôi Bà Béo
- **Link Repository:** https://github.com/baothainguyendang-dev/baocaolt.net

### Danh sách thành viên nhóm (3 thành viên):

| STT | Họ và tên | Mã số sinh viên | Vai trò & Phân công phụ trách |
| :---: | :--- | :---: | :--- |
| **1** | **Đỗ Quang Toàn** | 24810320100 | Thiết kế CSDL, `FormMain`, Đăng nhập/Phân quyền, Menu Thực đơn & Chi tiết hộp xôi |
| **2** | **Nguyễn Công Tuấn Anh** | [Điền MSSV 2] | Giỏ hàng, Thanh toán In hóa đơn & Chức năng Tra cứu - Đánh giá đơn hàng |
| **3** | **Nguyễn Đặng Bảo Thái** *(Nhóm trưởng)* | [Điền MSSV 3] | Quản lý Món xôi / Topping & Báo cáo Thống kê Doanh thu |

---

## II. DANH SÁCH CHỨC NĂNG HOÀN THÀNH & TỰ ĐÁNH GIÁ

| Phân hệ | Tiêu đề chức năng | Người thực hiện | Trạng thái | Mức độ hoàn thành (%) |
| :---: | :--- | :---: | :---: | :---: |
| **Hệ thống** | Đăng nhập, Phân quyền Admin/Nhân viên & Trang chủ `FormMain` | Thành viên 1 | Hoàn thành | 100% |
| **Phần 1** | Menu Thực đơn, Bảng giá Topping & Chi tiết Hộp xôi tùy chỉnh | Thành viên 1 | Hoàn thành | 100% |
| **Phần 2** | Giỏ hàng, Thanh toán In hóa đơn & Tra cứu - Đánh giá đơn hàng | Thành viên 2 | Hoàn thành | 100% |
| **Phần 3** | Quản lý Món xôi / Topping & Báo cáo Thống kê Doanh thu | Thành viên 3 | Hoàn thành | 100% |

---

## III. MINH HỌA GIAO DIỆN & KỸ THUẬT NỔI BẬT

### 1. Hệ thống Đăng nhập & Giao diện Trang chủ (`FormMain`)
- **Kỹ thuật áp dụng:** Kiến trúc 3 lớp (`DTO` - `BUS` - `DAL`) kết nối SQL Server qua ADO.NET; truyền dữ liệu phiên đăng nhập bằng `TaiKhoanDTO`; phân quyền động theo vai trò (`Admin` / `NhanVien`); quản lý mở Form con an toàn qua `Func<Form>` chống lỗi `ObjectDisposedException` và bố cục responsive bằng `TableLayoutPanel`.
- **Hình ảnh minh họa Giao diện:**

!![Giao diện Đăng nhập hệ thống](QuanLyBanXoi/Images/login_main.png)
*Mô tả: Màn hình đăng nhập xác thực tài khoản từ cơ sở dữ liệu SQL Server.*

!![Giao diện Đăng nhập hệ thống](QuanLyBanXoi/Images/login_main.png)
*Mô tả: Trang chủ Quán Xôi Bà Béo chia 3 nhóm chức năng rõ ràng và tự động khóa/mở quyền Quản trị theo tài khoản đăng nhập.*

---

### 2. Phần 1: Menu Thực đơn & Chi tiết Hộp Xôi Chọn Topping
- **Kỹ thuật áp dụng:** Hiển thị danh mục món xôi và topping kèm giá trực quan; tự động tính tổng tiền hộp xôi theo thời gian thực khi khách hàng chọn thêm/bớt các loại topping kèm theo.
- **Hình ảnh minh họa Giao diện:**

![Giao diện Menu Thực đơn và Chọn Topping](docs/menu_topping.png)
*Mô tả: Giao diện xem thực đơn phân loại món xôi, bảng giá topping và tùy chỉnh chi tiết từng hộp xôi.*

---

### 3. Phần 2: Đặt món, Thanh toán & Tra cứu - Đánh giá Đơn hàng
- **Kỹ thuật áp dụng:** Quản lý giỏ hàng động (`DataGridView`), xử lý giao dịch lưu hóa đơn (`HoaDon`, `ChiTietHoaDon`) xuống SQL Server kèm trạng thái đơn hàng (`TrangThai`), tính tiền thừa/giảm giá và chức năng tra cứu lịch sử đơn để gửi đánh giá phản hồi.
- **Hình ảnh minh họa Giao diện:**

![Giao diện Giỏ hàng và Thanh toán](docs/giohang_thanhtoan.png)
*Mô tả: Màn hình giỏ hàng tùy chỉnh số lượng món và xuất hóa đơn thanh toán tại quầy.*

![Giao diện Tra cứu và Đánh giá đơn hàng](docs/tracuu_danhgia.png)
*Mô tả: Tra cứu thông tin đơn hàng theo mã/trạng thái và ghi nhận đánh giá chất lượng phục vụ.*

---

### 4. Phần 3: Quản lý Danh mục Món & Báo cáo Thống kê Doanh thu
- **Kỹ thuật áp dụng:** Nghiệp vụ CRUD (Thêm, Sửa, Xóa, Tìm kiếm) danh sách món xôi và topping; truy vấn tổng hợp doanh thu và thống kê lịch sử đơn hàng theo khoảng thời gian (chỉ mở khóa đối với tài khoản `Admin`).
- **Hình ảnh minh họa Giao diện:**

![Giao diện Quản lý Món và Thống kê](docs/quanly_thongke.png)
*Mô tả: Giao diện cập nhật giá bán món ăn và xem báo cáo doanh thu của quán.*

---

## IV. HƯỚNG DẪN CÀI ĐẶT & CHẠY DỰ ÁN
1. **Clone Repository về máy:**
   ```bash
   git clone [https://github.com/baothainguyendang-dev/baocaolt.net.git](https://github.com/baothainguyendang-dev/baocaolt.net.git)