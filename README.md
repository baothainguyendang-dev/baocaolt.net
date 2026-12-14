# Hệ thống Quản lý Bán hàng - Quán Xôi Bà Béo (`QuanLyBanXoi`)

Phần mềm quản lý bán xôi được xây dựng bằng **C# Windows Forms**, nền tảng **.NET 10.0 (`net10.0-windows`)** và cơ sở dữ liệu **Microsoft SQL Server** theo kiến trúc 3 lớp (`GUI` - `BUS` - `DAL` - `DTO`). Dự án phục vụ đồ án / bài tập thực hành môn **Lập trình .NET** — Khoa Công nghệ Thông tin, Trường Đại học Điện Lực (EPU).

- **Link Repository:** https://github.com/baothainguyendang-dev/baocaolt.net
- **Lớp học phần:** Lập trình .NET — Mã lớp: D19QTANM1

---

## 1. Danh sách thành viên & Phân công nhiệm vụ

| STT | Họ và tên | Mã số sinh viên | Vai trò & Phân công phụ trách |
| :---: | :--- | :---: | :--- |
| **1** | **Đỗ Quang Toàn** | `24810320100` | Thiết kế CSDL (`ScriptDB.sql`), Hệ thống Đăng nhập/Phân quyền, Trang chủ `FormMain`, Menu Thực đơn, Bảng giá Topping & Chi tiết Hộp xôi |
| **2** | **Nguyễn Công Tuấn Anh** | `24810320317` | Quản lý Giỏ hàng (`frmGioHang`), Thanh toán & Xuất mã vận đơn (`frmThanhToan`), Tra cứu & Đánh giá đơn hàng (`frmTraCuuDonHang`) |
| **3** | **Nguyễn Đặng Bảo Thái** *(Nhóm trưởng)* | `24810320333` | Quản lý Danh mục Món xôi / Đồ uống / Topping (`FormQuanLyMon`), Duyệt đơn & Báo cáo Thống kê Doanh thu (`FormThongKe`), Quản lý Repository |

---

## 2. Công nghệ & Môi trường phát triển

| Thành phần | Công nghệ / Phiên bản |
| :--- | :--- |
| **Ngôn ngữ lập trình** | C# (Nullable enabled, ImplicitUsings enabled) |
| **Nền tảng & Giao diện** | .NET 10.0 (`net10.0-windows`) — Windows Forms (WinForms) |
| **Cơ sở dữ liệu** | Microsoft SQL Server (`Database/ScriptDB.sql`) |
| **Thư viện kết nối & cấu hình** | `Microsoft.Data.SqlClient` (v7.1.2), `System.Configuration.ConfigurationManager` (v11.0.0) |
| **IDE & Quản lý mã nguồn** | Visual Studio 2022 / 2026 (`QuanLyBanXoi.slnx`), Git & GitHub |

---

## 3. Danh sách chức năng hoàn thành & Tự đánh giá

| Phân hệ | Tiêu đề chức năng | Form / Lớp xử lý chính | Người thực hiện | Trạng thái | Hoàn thành |
| :---: | :--- | :--- | :---: | :---: | :---: |
| **Hệ thống** | Đăng nhập, Phân quyền (`Admin` / `NhanVien`), Trang chủ & Giao diện đồng bộ | `FormDangNhap`, `FormMain`, `ThemeHelper`, `TaiKhoan*` | Đỗ Quang Toàn | Hoàn thành | 100% |
| **Phần 1** | Menu Phân loại Món xôi / Đồ uống, Bảng giá Topping & Tùy chỉnh Hộp xôi | `FormMenuThucDon`, `FormMenuTopping`, `FormChiTietHopXoi` | Đỗ Quang Toàn | Hoàn thành | 100% |
| **Phần 2** | Giỏ hàng động, Thanh toán tính tiền thừa, Tra cứu mã vận đơn & Đánh giá sao | `frmGioHang`, `frmThanhToan`, `frmTraCuuDonHang`, `HoaDon*`, `DonHang*`, `DanhGia*` | Nguyễn Công Tuấn Anh | Hoàn thành | 100% |
| **Phần 3** | CRUD Món xôi / Đồ uống / Topping, Duyệt trạng thái đơn & Thống kê doanh thu | `FormQuanLyMon`, `FormThongKe`, `MonXoi*`, `Topping*`, `ThongKe*` | Nguyễn Đặng Bảo Thái | Hoàn thành | 100% |

---

## 4. Kiến trúc hệ thống & Cấu trúc thư mục

Ứng dụng tổ chức theo mô hình phân tầng rõ ràng:

```text
GUI (WinForms) ──▶ BUS (Nghiệp vụ & Kiểm tra dữ liệu) ──▶ DAL (ADO.NET / SQL Server)
     │                                                          │
     └──────────────────────▶ DTO (Đối tượng truyền dữ liệu) ◀──┘
	 ```
	 
## 5. Cấu trúc thư mục dự án
``` text
baocaolt.net/
├── .gitignore
├── README.md
├── QuanLyBanXoi.slnx
├── Database/
│   └── ScriptDB.sql                  # Script khởi tạo CSDL, bảng, chỉ mục và dữ liệu mẫu
└── QuanLyBanXoi/
    ├── App.config                    # Chuỗi kết nối SQL Server (QuanLyBanXoiConn)
    ├── Program.cs                    # Điểm khởi chạy ứng dụng
    ├── QuanLyBanXoi.csproj           # Cấu hình project .NET 10.0-windows
    ├── BUS/                          # Tầng xử lý nghiệp vụ
    │   ├── DanhGiaBUS.cs
    │   ├── DonHangBUS.cs
    │   ├── HoaDonBUS.cs
    │   ├── MonXoiBUS.cs
    │   ├── TaiKhoanBUS.cs
    │   ├── ThongkeBUS.cs
    │   └── ToppingBUS.cs
    ├── DAL/                          # Tầng truy xuất cơ sở dữ liệu
    │   ├── DBConnect.cs
    │   ├── DanhGiaDAL.cs
    │   ├── DonHangDAL.cs
    │   ├── HoaDonDAL.cs
    │   ├── MonXoiDAL.cs
    │   ├── TaiKhoanDAL.cs
    │   ├── ThongKeDaL.cs
    │   └── ToppingDAL.cs
    ├── DTO/                          # Các đối tượng truyền dữ liệu
    │   ├── ChiTietHoaDonDTO.cs
    │   ├── HoaDonDTO.cs
    │   ├── MonXoiDTO.cs
    │   ├── TaiKhoanDTO.cs
    │   └── ToppingDTO.cs
    ├── GUI/                          # Giao diện người dùng Windows Forms
    │   ├── FormChiTietHopXoi.cs
    │   ├── FormDangNhap.cs / .resx
    │   ├── FormMain.cs / .resx
    │   ├── FormMenuThucDon.cs / .resx
    │   ├── FormMenuTopping.cs
    │   ├── FormQuanLyMon.cs / .resx
    │   ├── FormThongKe.cs / .Designer.cs / .resx
    │   ├── FormTraCuuDonHang.cs
    │   ├── ThemeHelper.cs
    │   ├── frmGioHang.cs / .Designer.cs / .resx
    │   ├── frmThanhToan.cs / .Designer.cs / .resx
    │   └── frmTraCuuDonHang.cs / .Designer.cs / .resx
    └── Images/                       # Tài nguyên hình ảnh giao diện
        ├── banner.png
        ├── form_main.png
        └── login_main.png


### Ý nghĩa các tầng:
- **GUI (Presentation)**: Hiển thị giao diện WinForms, nhận thao tác người dùng và gọi xuống tầng nghiệp vụ (`BUS`).
- **BUS (Business Logic)**: Kiểm tra tính hợp lệ của dữ liệu đầu vào (`validate`), tính toán giá/chiết khấu/tiền thừa và xử lý quy tắc nghiệp vụ.
- **DAL (Data Access)**: Thực hiện truy vấn và giao dịch SQL Server qua `DBConnect.cs` và ADO.NET.
- **DTO (Data Transfer Object)**: Các lớp đối tượng chứa và luân chuyển dữ liệu giữa các tầng (`TaiKhoanDTO`, `MonXoiDTO`, `ToppingDTO`, `HoaDonDTO`, `ChiTietHoaDonDTO`).

### Quan hệ tham chiếu đề xuất:

GUI -> BUS -> DAL -> SQL Server
GUI -> DTO
BUS -> DTO
DAL -> DTO
```

> ⛔ **Quy tắc quan trọng:**
> - Không để Form/GUI viết câu lệnh SQL trực tiếp hoặc bỏ qua tầng nghiệp vụ/dữ liệu khi không cần thiết.
> - Không đặt mật khẩu thật hoặc chuỗi kết nối nhạy cảm lên GitHub

---

## 6. Cơ sở dữ liệu dùng chung
Cả nhóm thống nhất dùng cơ sở dữ liệu **`QuanLyBanXoi`** trên SQL Server với cùng schema định nghĩa trong `Database/ScriptDB.sql`.

### Các bảng và cột chính:
1. `TaiKhoan` (`TenDangNhap`, `MatKhau`, `HoTen`, `Quyen`)
2. `MonXoi` (`MaMon`, `TenMon`, `LoaiMon`, `DonGia`, `TrangThai`)
3. `Topping` (`MaTopping`, `TenTopping`, `DonGia`, `TrangThai`)
4. `HoaDon` (`MaHD`, `NgayLap`, `TenKhach`, `TongTien`, `GhiChu`, `MaVanDon` tính tự động dạng `XOI00000001` có unique index `UX_HoaDon_MaVanDon`, `TrangThai`)
5. `ChiTietHoaDon` (`MaCTHD`, `MaHD`, `MaMon`, `SoLuong`, `ToppingKem`, `ThanhTien`)
6. `DanhGiaDonHang` (`MaDanhGia`, `MaHD`, `SoSao` từ `1` đến `5`, `NhanXet`, `NgayDanhGia`)

### Quan hệ nghiệp vụ chính:
- `ChiTietHoaDon.MaHD` tham chiếu `HoaDon.MaHD` (`ON DELETE CASCADE`) và `ChiTietHoaDon.MaMon` tham chiếu `MonXoi.MaMon`.
- `DanhGiaDonHang.MaHD` tham chiếu `HoaDon.MaHD` (`UNIQUE`, mỗi hóa đơn một đánh giá)

> **Quy tắc quan trọng:** Người phụ trách thiết kế CSDL (**Đỗ Quang Toàn**) giữ bản schema chuẩn (`Database/ScriptDB.sql`). Khi cần sửa bảng hoặc cột, phải thông báo cho cả nhóm và cập nhật script SQL trước khi sửa code

### Tạo database trong SSMS:
Mở SQL Server Management Studio (SSMS), kết nối tới SQL Server và chạy file **`Database/ScriptDB.sql`** để tạo database `QuanLyBanXoi`, các bảng, chỉ mục và dữ liệu mẫu

### Kết nối SQL Server
Cấu hình chuỗi kết nối `QuanLyBanXoiConn` trong `QuanLyBanXoi/App.config`:
```xml
<?xml version="1.0" encoding="utf-8" ?>
<configuration>
	<connectionStrings>
		<add name="QuanLyBanXoiConn"
			 connectionString="Server=localhost\SQLEXPRESS02;Database=QuanLyBanXoi;Integrated Security=True;TrustServerCertificate=True;"
			 providerName="Microsoft.Data.SqlClient" />
	</connectionStrings>
</configuration>
```
- Thay `Server=localhost\SQLEXPRESS02` cho khớp với tên instance SQL Server trên máy từng thành viên (ví dụ `localhost` hoặc `.\SQLEXPRESS`).
- Không commit mật khẩu thật lên repository

---

## 7. Quy trình nghiệp vụ cần thống nhất

### Đăng nhập & Phân quyền trên `FormMain`
1. Người dùng nhập tài khoản và mật khẩu trên `FormDangNhap`.
2. Hệ thống xác thực qua `TaiKhoanBUS` / `TaiKhoanDAL`, lưu phiên `TaiKhoanDTO` và mở `FormMain`.
3. `FormMain` phân quyền hiển thị/sử dụng các chức năng theo `Quyen` (`Admin` / `NhanVien`)

### Chọn món, Tùy chỉnh hộp xôi & Thanh toán
1. Chọn món xôi/đồ uống và các topping đi kèm; hệ thống tính tổng tiền hộp xôi theo thời gian thực.
2. Thêm món vào giỏ hàng (`frmGioHang`), điều chỉnh số lượng nếu cần.
3. Nhập mức giảm giá (nếu có) và số tiền khách đưa; hệ thống tính tổng thanh toán và tiền thừa.
4. Xác nhận thanh toán (`frmThanhToan`): lưu `HoaDon` và `ChiTietHoaDon` (kèm `ToppingKem`, `ThanhTien`, `MaVanDon`, `TrangThai`) vào SQL Server, sau đó xuất/in hóa đơn[cite: 4, 8].

### Tra cứu & Đánh giá đơn hàng
1. Tìm kiếm đơn hàng theo mã hóa đơn / mã vận đơn hoặc trạng thái.
2. Xem lại thông tin đơn hàng và gửi đánh giá (`SoSao` từ 1–5, `NhanXet`) lưu vào bảng `DanhGiaDonHang`.

### Quản lý món & Thống kê doanh thu (`Admin`)
1. Thêm mới, chỉnh sửa đơn giá/trạng thái, tìm kiếm hoặc xóa món xôi/đồ uống (`MonXoi`) và topping (`Topping`) trên `FormQuanLyMon`.
2. Lọc dữ liệu theo khoảng thời gian trên `FormThongKe` để xem tổng hợp doanh thu và lịch sử đơn hàng.

---

## 8. Quy ước Git và GitHub

### Nhánh Git
```text
main
└── develop
    ├── feature/auth-main-menu        # Thành viên 1: Đăng nhập, FormMain, Menu & Topping
    ├── feature/cart-checkout-review    # Thành viên 2: Giỏ hàng, Thanh toán, Tra cứu & Đánh giá
    └── feature/catalog-statistics      # Thành viên 3: Quản lý món/topping & Thống kê doanh thu
```
- `main`: Nhánh ổn định dùng để nộp bài và demo với giảng viên.
- `develop`: Nhánh tích hợp các chức năng của nhóm.
- `feature/...`: Nhánh làm việc theo từng phân hệ

### Lần đầu lấy project về máy
```bash
git clone https://github.com/baothainguyendang-dev/baocaolt.net.git
cd baocaolt.net
```

### Tạo nhánh cá nhân (Ví dụ Thành viên 3)
```bash
git checkout develop
git pull origin develop
git checkout -b feature/catalog-statistics
```

### Lưu và đẩy code lên GitHub
```bash
git status
git add .
git commit -m "feat(report): Hoan thien chuc nang thong ke doanh thu"
git push -u origin feature/catalog-statistics
```
Những lần tiếp theo:
```bash
git add .
git commit -m "fix(catalog): Kiem tra du lieu khi cap nhat gia mon"
git push
```

### Cập nhật code mới từ nhóm
Trước khi bắt đầu làm việc:
```bash
git checkout develop
git pull origin develop
git checkout feature/catalog-statistics
git merge develop
```
*Nếu xảy ra xung đột (conflict), cần xử lý rõ ràng từng file và build lại thành công trong Visual Studio trước khi commit[cite: 1].*

### Quy tắc làm việc nhóm trên Git:
- Không đẩy code thiếu kiểm thử hoặc lỗi build lên nhánh chung.
- Không sửa chồng chéo cùng một Form khi chưa trao đổi.
- Dùng thông điệp commit rõ ràng (`feat:`, `fix:`, `chore:`, `docs:`).
- Tuân thủ `.gitignore` để không commit `bin/`, `obj/`, `.vs/`, `*.user`, file database cục bộ (`*.mdf`, `*.ldf`) và mật khẩu thật.
- Luôn cập nhật code mới từ nhóm trước khi bắt đầu phiên làm việc.

---

## 9. Quy trình tích hợp Form

1. Thành viên hoàn thiện Form và các lớp `DTO` / `BUS` / `DAL` thuộc phân hệ của mình.
2. Build và kiểm thử từng chức năng trên máy cá nhân.
3. Đẩy code lên nhánh cá nhân và tích hợp vào nhánh chung sau khi kiểm tra không lỗi.
4. Khi mở Form con từ `FormMain`, dùng cơ chế mở Form thống nhất qua `Func<Form>` để tránh lỗi `ObjectDisposedException` và giữ bố cục gọn gàng trong `TableLayoutPanel`.
5. Cả nhóm cập nhật bản mới nhất và kiểm thử luồng xuyên suốt từ đăng nhập -> chọn món -> thanh toán -> tra cứu/đánh giá -> quản lý/thống kê.

---

## 10. Quy ước code

- Đặt tên Class, Method, Property rõ nghĩa theo chuẩn C# (`PascalCase`), tên biến cục bộ/tham số hợp lý (`camelCase`).
- Tên Form thống nhất theo quy ước hiện có trong `GUI/` (`Form...` / `frm...`, ví dụ `FormMain`, `FormDangNhap`, `frmGioHang`).
- Phân tách rõ trách nhiệm giữa giao diện (`GUI`), đối tượng dữ liệu (`DTO`), nghiệp vụ (`BUS`) và truy cập dữ liệu (`DAL`).
- Tên bảng và tên cột phải khớp chính xác với `Database/ScriptDB.sql` (`MonXoi`, `Topping`, `HoaDon`, `ChiTietHoaDon`, `TaiKhoan`, `DanhGiaDonHang`).
- Dùng **Parameterized Queries** cho câu lệnh SQL để tránh SQL Injection và lỗi định dạng dữ liệu.
- Kiểm tra dữ liệu đầu vào trước khi lưu/cập nhật và thông báo rõ ràng cho người dùng.
- Giải phóng tài nguyên kết nối/command/reader (`using` hoặc `Dispose()`) đúng cách.

---

## 11. Checklist trước khi hoàn thành

###  Môi trường
- [ ] Cả 3 máy thành viên đã cài đặt Visual Studio 2022 với workload *.NET desktop development* và SDK `.NET 10`.
- [ ] SQL Server và SSMS chạy ổn định.
- [ ] Clone được repository `[https://github.com/baothainguyendang-dev/baocaolt.net](https://github.com/baothainguyendang-dev/baocaolt.net)` và mở được `QuanLyBanXoi.slnx`.

### ️ Database
- [ ] Chạy thành công `Database/ScriptDB.sql` tạo CSDL `QuanLyBanXoi`, bảng, chỉ mục và dữ liệu mẫu.
- [ ] Chuỗi kết nối `QuanLyBanXoiConn` trong `QuanLyBanXoi/App.config` khớp với instance SQL Server của máy chạy thử.
- [ ] Không để lộ mật khẩu thật trong code.

### Chức năng
- [ ] Đăng nhập, lưu `TaiKhoanDTO` và phân quyền `Admin` / `NhanVien` hoạt động đúng.
- [ ] Menu thực đơn, bảng giá topping và tùy chỉnh hộp xôi cập nhật tổng tiền chính xác.
- [ ] Giỏ hàng, giảm giá, tiền thừa, lưu `HoaDon` / `ChiTietHoaDon` (`MaVanDon`, `TrangThai`) và in hóa đơn chạy ổn định.
- [ ] Tra cứu đơn hàng và đánh giá (`SoSao`, `NhanXet`) lưu và hiển thị chính xác.
- [ ] CRUD món xôi/đồ uống/topping và báo cáo thống kê doanh thu theo khoảng thời gian hoạt động đúng quyền `Admin`.

### Tích hợp
- [ ] Mở Form con qua `Func<Form>` không gặp `ObjectDisposedException`.
- [ ] Giao diện hiển thị cân đối với `TableLayoutPanel`.
- [ ] Build Solution không có lỗi (0 Error), kiểm thử luồng bán hàng hoàn chỉnh trước khi nộp báo cáo.

---

## 12. Hướng dẫn chạy dự án

1. Cài đặt **Visual Studio 2022 Community** (workload *.NET desktop development*, SDK `.NET 10`) và **Microsoft SQL Server + SSMS**.
2. Clone repository về máy:
   ```bash
   git clone https://github.com/baothainguyendang-dev/baocaolt.net.git
```
## 13. Nguyên tắc phối hợp của nhóm

1. **Thống nhất thiết kế CSDL trước khi sửa cấu trúc dữ liệu**: Mọi thay đổi bảng/cột cần báo trước cho nhóm.
2. **Thống nhất quy ước đặt tên và kiến trúc**: Giữ đồng nhất cách đặt tên Form, DTO, BUS/BLL, DAL và chuỗi kết nối.
3. **Trách nhiệm đúng phân công**: Mỗi thành viên hoàn thiện đầy đủ phần chức năng và tài liệu/ảnh minh họa phụ trách.
4. **Tôn trọng mã nguồn của nhau**: Không tự ý xóa hoặc sửa đổi lớn phần code người khác phụ trách khi chưa trao đổi.
5. **Minh bạch tiến độ**: Cập nhật thường xuyên tình trạng hoàn thiện và lỗi phát sinh cho nhóm.
6. **Kiểm thử tích hợp sớm**: Ghép và chạy thử các phân hệ sớm để kịp chỉnh sửa trước hạn nộp.

> **Mục tiêu cuối cùng:** Cả nhóm hoàn thiện ứng dụng **Quán Xôi Bà Béo** bằng C# WinForms và SQL Server đúng phân công, chạy ổn định trên máy demo và nộp báo cáo đầy đủ, chính xác.

---
```
## Ảnh Banner 
![Banner](Screenshots/banner.png)

## Ảnh Màn hình đăng nhập
![Màn hình đăng nhập](Screenshots/login_main.png)

## Ảnh Màn hình chính
![Màn hình chính](Screenshots/form_main.png)