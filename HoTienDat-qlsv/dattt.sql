-- Tạo database
CREATE DATABASE QuanLySinhVien;
GO
USE QuanLySinhVien;
GO

-- Bảng người dùng
CREATE TABLE NguoiDung (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
    MatKhau NVARCHAR(256) NOT NULL,
    Quyen NVARCHAR(20) NOT NULL
);
GO

-- Bảng sinh viên
CREATE TABLE SinhVien (
    MaSV NVARCHAR(20) PRIMARY KEY,
    TenSV NVARCHAR(100) NOT NULL,
    NamSinh INT NULL,
    DiaChi NVARCHAR(200) NULL,
    Diem FLOAT NULL
);
GO

-- Dữ liệu mẫu
INSERT INTO NguoiDung (TenDangNhap, MatKhau, Quyen) VALUES
('admin', '123456', 'Admin'),
('user1', '123456', 'User');

INSERT INTO SinhVien (MaSV, TenSV, NamSinh, DiaChi, Diem) VALUES
('SV001','Nguyen Van A',1999,'Ha Noi',8.5),
('SV002','Tran Thi B',2000,'Hai Phong',7.2),
('SV003','Le Van C',1998,'Da Nang',6.8);
GO
