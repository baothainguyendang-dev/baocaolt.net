CREATE DATABASE QuanLyBanXoi;
GO
USE QuanLyBanXoi;
GO

-- Bảng Món Xôi chính
CREATE TABLE MonXoi (
    MaMon INT IDENTITY(1,1) PRIMARY KEY,
    TenMon NVARCHAR(100) NOT NULL,
    LoaiMon NVARCHAR(50) NOT NULL, -- Xôi mặn, Xôi ngọt, Đồ uống
    DonGia DECIMAL(18, 0) NOT NULL,
    TrangThai NVARCHAR(50) DEFAULT N'Còn hàng'
);

-- Bảng Topping ăn kèm
CREATE TABLE Topping (
    MaTopping INT IDENTITY(1,1) PRIMARY KEY,
    TenTopping NVARCHAR(100) NOT NULL,
    DonGia DECIMAL(18, 0) NOT NULL,
    TrangThai NVARCHAR(50) DEFAULT N'Còn hàng'
);

-- Bảng Hóa Đơn
CREATE TABLE HoaDon (
    MaHD INT IDENTITY(1,1) PRIMARY KEY,
    NgayLap DATETIME DEFAULT GETDATE(),
    TenKhach NVARCHAR(100) DEFAULT N'Khách lẻ',
    TongTien DECIMAL(18, 0) NOT NULL,
    GhiChu NVARCHAR(255)
);

-- Bảng Chi Tiết Hóa Đơn (Lưu từng hộp xôi + danh sách topping đi kèm)
CREATE TABLE ChiTietHoaDon (
    MaCTHD INT IDENTITY(1,1) PRIMARY KEY,
    MaHD INT FOREIGN KEY REFERENCES HoaDon(MaHD) ON DELETE CASCADE,
    MaMon INT FOREIGN KEY REFERENCES MonXoi(MaMon),
    SoLuong INT NOT NULL,
    ToppingKem NVARCHAR(255), -- VD: Chả lụa, Pate, Trứng kho
    ThanhTien DECIMAL(18, 0) NOT NULL
);

-- Dữ liệu mẫu
INSERT INTO MonXoi (TenMon, LoaiMon, DonGia) VALUES
(N'Xôi Xéo Hà Nội', N'Xôi mặn', 15000),
(N'Xôi Trắng Thập Cẩm', N'Xôi mặn', 12000),
(N'Xôi Gấc Đậu Xanh', N'Xôi ngọt', 20000),
(N'Xôi Ngô Hành Phi', N'Xôi mặn', 15000),
(N'Sữa Đậu Nành', N'Đồ uống', 10000);

INSERT INTO Topping (TenTopping, DonGia) VALUES
(N'Chả lụa', 8000),
(N'Pate gan', 7000),
(N'Trứng kho', 7000),
(N'Thịt kho tàu', 15000),
(N'Lạp xưởng', 10000),
(N'Ruốc thịt', 5000);
GO


IF OBJECT_ID('dbo.TaiKhoan', 'U') IS NULL
BEGIN
    CREATE TABLE TaiKhoan (
        MaTK INT IDENTITY(1,1) PRIMARY KEY,
        TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
        MatKhau NVARCHAR(100) NOT NULL,
        HoTen NVARCHAR(100),
        VaiTro NVARCHAR(50) DEFAULT N'Nhân viên'
    );

    INSERT INTO TaiKhoan (TenDangNhap, MatKhau, HoTen, VaiTro)
    VALUES
        (N'admin', N'123456', N'Quản trị viên', N'Admin'),
        (N'nhanvien', N'123456', N'Nhân viên bán hàng', N'Nhân viên');
END
GO
ALTER TABLE TaiKhoan
ADD Quyen NVARCHAR(50) DEFAULT N'Nhân viên';
GO

UPDATE TaiKhoan
SET Quyen = N'Admin'
WHERE TenDangNhap = N'admin';
GO