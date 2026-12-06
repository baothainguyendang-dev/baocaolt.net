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

INSERT INTO Topping (TenTopping, DonGia) VALUES
(N'Chả lụa', 8000),
(N'Pate gan', 7000),
(N'Trứng kho', 7000),
(N'Thịt kho tàu', 15000),
(N'Lạp xưởng', 10000),
(N'Ruốc thịt', 5000);
GO

select * from Topping
USE QuanLyBanXoi;
GO

CREATE TABLE TaiKhoan (
    TenDangNhap VARCHAR(50) PRIMARY KEY,
    MatKhau VARCHAR(100) NOT NULL,
    HoTen NVARCHAR(100) NOT NULL,
    Quyen NVARCHAR(30) NOT NULL
);
GO

INSERT INTO TaiKhoan (TenDangNhap, MatKhau, HoTen, Quyen) VALUES
('toan', '123', N'Đỗ Quang Toàn (Chủ Quán)', 'Admin'),
('thai', '123', N'Nguyen Dang Bao Thai', 'NhanVien'),
('tanh', '123', N'Nuyen Cong Tuan Anh', 'NhanVien');
GO
DELETE FROM TaiKhoan WHERE TenDangNhap IN ('admin', 'nhanvien');
UPDATE TaiKhoan
SET Quyen = 'Admin'
WHERE TenDangNhap = 'thai';
UPDATE TaiKhoan
SET Quyen = 'Admin'
WHERE TenDangNhap = 'tanh';

INSERT INTO MonXoi (TenMon, LoaiMon, DonGia, TrangThai)
VALUES 
    (N'Trà Đá', N'Đồ uống', 5000, N'Còn hàng'),
    (N'Coca Cola', N'Đồ uống', 12000, N'Còn hàng'),
    (N'Sữa Đậu Nành Nóng', N'Đồ uống', 10000, N'Còn hàng'),
    (N'Trà Chanh', N'Đồ uống', 10000, N'Còn hàng');

UPDATE TaiKhoan
SET HoTen = N'Nguyễn Đặng Bảo Thái', Quyen = 'Admin'
WHERE TenDangNhap = 'thai';

UPDATE TaiKhoan
SET HoTen = N'Nguyễn Công Tuấn Anh', Quyen = 'Admin'
WHERE TenDangNhap = 'tanh';
ALTER DATABASE QuanLyBanXoi SET AUTO_CLOSE OFF;
GO


USE QuanLyBanXoi;
GO

CREATE TABLE DanhGiaDonHang
(
    MaDanhGia INT IDENTITY(1,1) PRIMARY KEY,
    MaHD INT NOT NULL UNIQUE,
    SoSao INT NOT NULL CHECK (SoSao BETWEEN 1 AND 5),
    NhanXet NVARCHAR(500),
    NgayDanhGia DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_DanhGia_HoaDon
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD)
);
GO

IF COL_LENGTH('HoaDon', 'MaVanDon') IS NULL
BEGIN
    ALTER TABLE HoaDon
    ADD MaVanDon AS
    (
        'XOI' + RIGHT('00000000' +
        CAST(MaHD AS VARCHAR(8)), 8)
    ) PERSISTED;
END;
GO

-- Tạo chỉ mục duy nhất cho mã vận đơn
IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'UX_HoaDon_MaVanDon'
      AND object_id = OBJECT_ID('HoaDon')
)
BEGIN
    CREATE UNIQUE INDEX UX_HoaDon_MaVanDon
    ON HoaDon(MaVanDon);
END;
GO

-- =====================================
-- 2. TẠO BẢNG ĐÁNH GIÁ ĐƠN HÀNG
-- =====================================

IF OBJECT_ID('DanhGiaDonHang', 'U') IS NULL
BEGIN
    CREATE TABLE DanhGiaDonHang
    (
        MaDanhGia INT IDENTITY(1,1) PRIMARY KEY,

        MaHD INT NOT NULL UNIQUE,

        SoSao INT NOT NULL
            CHECK (SoSao BETWEEN 1 AND 5),

        NhanXet NVARCHAR(500),

        NgayDanhGia DATETIME DEFAULT GETDATE(),

        CONSTRAINT FK_DanhGia_HoaDon
        FOREIGN KEY (MaHD)
        REFERENCES HoaDon(MaHD)
    );
END;
GO


USE QuanLyBanXoi;
GO
IF COL_LENGTH('dbo.HoaDon', 'TrangThai') IS NULL
BEGIN
    ALTER TABLE dbo.HoaDon
    ADD TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Chờ duyệt';
END
GO
