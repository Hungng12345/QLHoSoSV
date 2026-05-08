USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = N'QLHoSoSV')
BEGIN
    ALTER DATABASE QLHoSoSV SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QLHoSoSV;
END
GO

CREATE DATABASE QLHoSoSV;
GO

USE QLHoSoSV;
GO

-- =============================================
-- PHẦN 1: TẠO DANH MỤC CƠ SỞ
-- =============================================

-- 1. Bảng Tài Khoản
CREATE TABLE TaiKhoan (
    Username VARCHAR(50) PRIMARY KEY,
    Password VARCHAR(255) NOT NULL,
    Role VARCHAR(20) NOT NULL -- 'Admin' hoặc 'User'
);

-- 2. Bảng Khoa
CREATE TABLE Khoa (
    MaKhoa VARCHAR(20) PRIMARY KEY,
    TenKhoa NVARCHAR(100) NOT NULL,
    VanPhongKhoa NVARCHAR(200),
    SoDienThoaiKhoa VARCHAR(20)
);

-- 3. Bảng Lớp Học (Nối với Khoa)
CREATE TABLE LopHoc (
    MaLop VARCHAR(20) PRIMARY KEY,
    TenLop NVARCHAR(100) NOT NULL,
    MaKhoa VARCHAR(20) NOT NULL,
    FOREIGN KEY (MaKhoa) REFERENCES Khoa(MaKhoa)
);

-- 4. Bảng Môn Học 
CREATE TABLE MonHoc (
    MaMon VARCHAR(20) PRIMARY KEY,
    TenMon NVARCHAR(100) NOT NULL,
    MaKhoa VARCHAR(20) NOT NULL,
    SoTinChi INT NOT NULL DEFAULT 3, 
    FOREIGN KEY (MaKhoa) REFERENCES Khoa(MaKhoa)
);

-- =============================================
-- PHẦN 2: BẢNG DỮ LIỆU CHÍNH
-- =============================================

-- 5. SIÊU BẢNG: Hồ Sơ Sinh Viên (Đủ 29 trường)
CREATE TABLE SinhVien (
    -- Thông tin cơ bản
    MaSV VARCHAR(20) PRIMARY KEY,
    TenSV NVARCHAR(100) NOT NULL,
    NgaySinh DATE,
    GioiTinh NVARCHAR(10),
    CCCD VARCHAR(20),
    NgayCap DATE,
    NoiCap NVARCHAR(100),
    DanToc NVARCHAR(50),
    TonGiao NVARCHAR(50),
    QueQuan NVARCHAR(200),
    AnhChungMinh NVARCHAR(255), 

    -- Liên hệ & Nhân thân
    SoDienThoai VARCHAR(20),
    Email VARCHAR(100),
    HoKhauThuongTru NVARCHAR(200),
    DiaChiTamTru NVARCHAR(200),
    HoTenNguoiThan NVARCHAR(100),       
    NgheNghiepNguoiThan NVARCHAR(100),  
    SDTNguoiThan VARCHAR(20),           
    
    -- Học tập
    MaLop VARCHAR(20) NOT NULL,
    MaKhoa VARCHAR(20) NOT NULL,
    ChuyenNganh NVARCHAR(100),
    NienKhoa VARCHAR(20) NOT NULL, 
    TrangThaiHocTap NVARCHAR(50) DEFAULT N'Đang học',
    DiemRenLuyen FLOAT DEFAULT 0,

    -- Tài chính & Khác
    HocBong FLOAT DEFAULT 0,
    CongNo FLOAT DEFAULT 0,
    MaBHYT VARCHAR(50),
    GhiChuSucKhoe NVARCHAR(200),
    HoatDongNgoaiKhoa NVARCHAR(500),

    FOREIGN KEY (MaLop) REFERENCES LopHoc(MaLop),
    FOREIGN KEY (MaKhoa) REFERENCES Khoa(MaKhoa)
);

-- 6. Bảng Điểm
CREATE TABLE Diem (
    MaSV VARCHAR(20),
    MaMon VARCHAR(20),
    DiemChuyenCan FLOAT DEFAULT 0,
    DiemGK FLOAT DEFAULT 0,
    DiemCK FLOAT DEFAULT 0,
    PRIMARY KEY (MaSV, MaMon),
    FOREIGN KEY (MaSV) REFERENCES SinhVien(MaSV),
    FOREIGN KEY (MaMon) REFERENCES MonHoc(MaMon)
);

-- 7. Bảng Nhật ký (Audit Log - SOC Security)
CREATE TABLE AuditLog (
    LogId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50),
    HanhDong NVARCHAR(100),
    ChiTiet NVARCHAR(MAX),
    ThoiGian DATETIME DEFAULT GETDATE()
);
GO

-- =============================================
-- PHẦN 3: NẠP DỮ LIỆU MẪU ĐÃ ĐỒNG BỘ
-- =============================================

-- Tài khoản
INSERT INTO TaiKhoan VALUES 
('admin', '123456', 'Admin'), 
('hung', '123', 'User');

-- Khoa
INSERT INTO Khoa (MaKhoa, TenKhoa) VALUES 
('CNTT', N'Công nghệ thông tin'), 
('KT', N'Kinh tế & QTKD');

-- Lớp
INSERT INTO LopHoc (MaLop, TenLop, MaKhoa) VALUES 
('CNTT1', N'Công nghệ thông tin 1', 'CNTT'), 
('KT1', N'Quản trị kinh doanh 1', 'KT');

-- Môn Học 
INSERT INTO MonHoc (MaMon, TenMon, MaKhoa, SoTinChi) VALUES 
('CS', N'Lập trình C#', 'CNTT', 3), 
('SQL', N'Cơ sở dữ liệu', 'CNTT', 3), 
('MKT', N'Marketing', 'KT', 2);

-- Sinh Viên (Dữ liệu của Sếp Hưng)
INSERT INTO SinhVien (MaSV, TenSV, NgaySinh, GioiTinh, MaLop, MaKhoa, ChuyenNganh, NienKhoa, DiemRenLuyen)
VALUES 
('SV01', N'Nguyễn Thành Hưng', '2005-05-15', N'Nam', 'CNTT1', 'CNTT', N'Quản trị và Bảo mật hệ thống', '2022-2026', 95.0),       
('SV02', N'Linh Linh', '2004-10-20', N'Nữ', 'CNTT1', 'CNTT', N'Quản trị hệ thống', '2022-2026', 88.0);

-- Điểm
INSERT INTO Diem (MaSV, MaMon, DiemChuyenCan, DiemGK, DiemCK) VALUES 
('SV01', 'CS', 10, 8.5, 9.0), 
('SV01', 'SQL', 9, 7.5, 8.5);
GO

-- Truy vấn kiểm tra
SELECT * FROM MonHoc;
SELECT * FROM SinhVien;