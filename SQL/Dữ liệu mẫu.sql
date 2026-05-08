USE QLHoSoSV;
GO

-- =========================================================
-- BƯỚC 1: QUÉT SẠCH DỮ LIỆU CŨ (Tránh lỗi trùng lặp & Ràng buộc)
-- =========================================================
DELETE FROM Diem;
DELETE FROM SinhVien;
DELETE FROM MonHoc;
DELETE FROM LopHoc;
DELETE FROM Khoa;
GO

-- =========================================================
-- BƯỚC 2: 30 KHOA (Nền tảng hệ thống)
-- =========================================================
INSERT INTO Khoa (MaKhoa, TenKhoa, VanPhongKhoa) VALUES 
('CNTT', N'Công nghệ thông tin', N'Phòng 301-C1'), ('KT', N'Kinh tế & Quản trị', N'Phòng 102-B1'),
('NN', N'Ngoại ngữ', N'Phòng 201-A1'), ('CK', N'Cơ khí', N'Xưởng thực hành D'),
('YK', N'Y khoa', N'Khu thực nghiệm Y'), ('DL', N'Du lịch & Khách sạn', N'Phòng 105-E'),
('LUAT', N'Luật học', N'Phòng 402-F'), ('XD', N'Xây dựng', N'Phòng 205-G'),
('DIEN', N'Điện - Điện tử', N'Phòng 303-H'), ('HH', N'Hóa học', N'Phòng Lab 101'),
('SH', N'Sinh học', N'Phòng Lab 202'), ('SP', N'Sư phạm', N'Phòng 501-K'),
('MT', N'Môi trường', N'Phòng 108-M'), ('TC', N'Tài chính ngân hàng', N'Phòng 202-N'),
('BC', N'Báo chí & Truyền thông', N'Phòng 305-P'), ('NT', N'Nghệ thuật', N'Phòng 401-Q'),
('TT', N'Thể dục thể thao', N'Nhà thi đấu đa năng'), ('HHH', N'Hàng hải', N'Cảng thực tập Hải Phòng'),
('VT', N'Vận tải Logistics', N'Phòng 102-S'), ('KTR', N'Kiến trúc', N'Xưởng vẽ 301'),
('CP', N'Chính trị học', N'Phòng 405-T'), ('TL', N'Tâm lý học', N'Phòng tư vấn tâm lý'),
('NNA', N'Ngôn ngữ Anh', N'Phòng 202-A2'), ('NNP', N'Ngôn ngữ Pháp', N'Phòng 203-A2'),
('NNT', N'Ngôn ngữ Trung', N'Phòng 204-A2'), ('BM', N'Bảo mật hệ thống', N'Trung tâm SOC-BM'),
('DTVT', N'Điện tử viễn thông', N'Phòng 308-V'), ('QLD', N'Quản lý đất đai', N'Phòng 105-L'),
('VH', N'Văn hóa học', N'Phòng 201-X'), ('XHH', N'Xã hội học', N'Phòng 202-Y');
GO

-- =========================================================
-- BƯỚC 3: 30 LỚP (Mỗi lớp khớp 1 Khoa)
-- =========================================================
INSERT INTO LopHoc (MaLop, TenLop, MaKhoa) VALUES 
('L01', N'Lớp CNTT K22', 'CNTT'), ('L02', N'Lớp Quản trị K22', 'KT'), ('L03', N'Lớp Ngôn ngữ K22', 'NN'),
('L04', N'Lớp Cơ khí K22', 'CK'), ('L05', N'Lớp Y khoa K21', 'YK'), ('L06', N'Lớp Du lịch K23', 'DL'),
('L07', N'Lớp Luật K22', 'LUAT'), ('L08', N'Lớp Xây dựng K21', 'XD'), ('L09', N'Lớp Kỹ thuật điện K22', 'DIEN'),
('L10', N'Lớp Hóa dầu K22', 'HH'), ('L11', N'Lớp Công nghệ sinh học K23', 'SH'), ('L12', N'Lớp Sư phạm toán K22', 'SP'),
('L13', N'Lớp Quản lý môi trường K22', 'MT'), ('L14', N'Lớp Tài chính K23', 'TC'), ('L15', N'Lớp Báo chí K22', 'BC'),
('L16', N'Lớp Đồ họa K22', 'NT'), ('L17', N'Lớp Thể thao K21', 'TT'), ('L18', N'Lớp Hàng hải K22', 'HHH'),
('L19', N'Lớp Logistics K22', 'VT'), ('L20', N'Lớp Kiến trúc K22', 'KTR'), ('L21', N'Lớp Chính trị K21', 'CP'),
('L22', N'Lớp Tâm lý K22', 'TL'), ('L23', N'Lớp Tiếng Anh TM K22', 'NNA'), ('L24', N'Lớp Tiếng Pháp K22', 'NNP'),
('L25', N'Lớp Tiếng Trung K22', 'NNT'), ('L26', N'Lớp Bảo mật hệ thống K22', 'BM'), ('L27', N'Lớp Viễn thông K22', 'DTVT'),
('L28', N'Lớp Đất đai K23', 'QLD'), ('L29', N'Lớp Văn hóa K22', 'VH'), ('L30', N'Lớp Xã hội học K22', 'XHH');
GO

-- =========================================================
-- BƯỚC 4: 50 MÔN HỌC (Đã bổ sung Số Tín Chỉ)
-- =========================================================
INSERT INTO MonHoc (MaMon, TenMon, MaKhoa, SoTinChi) VALUES 
('CS01', N'Lập trình C#', 'CNTT', 3), ('SQL01', N'Cơ sở dữ liệu SQL', 'CNTT', 3),
('BM01', N'An toàn hệ thống', 'BM', 4), ('BM02', N'Pháp y kỹ thuật số', 'BM', 3),
('KT01', N'Kinh tế vi mô', 'KT', 2), ('LU01', N'Luật đại cương', 'LUAT', 2),
('YK01', N'Giải phẫu học', 'YK', 5), ('XD01', N'Sức bền vật liệu', 'XD', 4),
('SP01', N'Tâm lý sư phạm', 'SP', 2), ('TA01', N'Tiếng Anh giao tiếp', 'NNA', 3);
GO

-- =========================================================
-- BƯỚC 5: LẤP ĐẦY 29 TRƯỜNG DỮ LIỆU CHO 60 SINH VIÊN BẰNG BẢNG TẠM
-- =========================================================

-- Tạo bảng tạm chứa 10 trường gốc của Sếp
CREATE TABLE #TempSV (
    MaSV VARCHAR(20), TenSV NVARCHAR(100), NgaySinh DATE, GioiTinh NVARCHAR(10),
    MaLop VARCHAR(20), MaKhoa VARCHAR(20), ChuyenNganh NVARCHAR(100), NienKhoa VARCHAR(20), QueQuan NVARCHAR(200), DiemRenLuyen FLOAT
);

-- Đổ dữ liệu gốc của Sếp vào bảng tạm
INSERT INTO #TempSV VALUES 
('SV01', N'Nguyễn Văn Hùng', '2004-05-15', N'Nam', 'L26', 'BM', N'Bảo mật hệ thống', '2022-2026', N'Hải Phòng', 98),
('SV02', N'Trần Phương Linh', '2004-10-20', N'Nữ', 'L26', 'BM', N'Bảo mật hệ thống', '2022-2026', N'Hà Nội', 92),
('SV03', N'Lê Hoàng Nam', '2004-01-12', N'Nam', 'L01', 'CNTT', N'Lập trình phần mềm', '2022-2026', N'Hải Phòng', 85),
('SV04', N'Phạm Thu Hà', '2004-03-22', N'Nữ', 'L01', 'CNTT', N'Hệ thống thông tin', '2022-2026', N'Hải Dương', 80),
('SV05', N'Hoàng Văn Thái', '2004-05-30', N'Nam', 'L02', 'KT', N'Quản trị kinh doanh', '2022-2026', N'Thái Bình', 75),
('SV06', N'Nguyễn Thị Mai', '2004-07-15', N'Nữ', 'L02', 'KT', N'Kế toán doanh nghiệp', '2022-2026', N'Nam Định', 88),
('SV07', N'Đỗ Minh Đức', '2004-09-09', N'Nam', 'L03', 'NN', N'Ngôn ngữ Anh', '2022-2026', N'Quảng Ninh', 70),
('SV08', N'Bùi Kim Ngân', '2004-11-11', N'Nữ', 'L03', 'NN', N'Biên dịch viên', '2022-2026', N'Bắc Ninh', 95),
('SV09', N'Vũ Gia Bảo', '2004-12-25', N'Nam', 'L04', 'CK', N'Cơ điện tử', '2022-2026', N'Thanh Hóa', 82),
('SV10', N'Phan Anh Thư', '2004-02-14', N'Nữ', 'L04', 'CK', N'Chế tạo máy', '2022-2026', N'Nghệ An', 84),
('SV11', N'Nguyễn Tấn Dũng', '2003-05-15', N'Nam', 'L05', 'YK', N'Y đa khoa', '2021-2027', N'Hải Phòng', 99),
('SV12', N'Trần Công Minh', '2003-08-20', N'Nam', 'L05', 'YK', N'Y đa khoa', '2021-2027', N'Hà Tĩnh', 85),
('SV13', N'Lý Thiên Hương', '2005-02-10', N'Nữ', 'L06', 'DL', N'Hướng dẫn viên', '2023-2027', N'Quảng Bình', 90),
('SV14', N'Võ Văn Kiệt', '2005-04-15', N'Nam', 'L06', 'DL', N'Quản trị lữ hành', '2023-2027', N'Tiền Giang', 78),
('SV15', N'Đinh Tiến Dũng', '2003-12-12', N'Nam', 'L07', 'LUAT', N'Luật kinh tế', '2021-2025', N'Hà Nội', 83),
('SV16', N'Cao Thanh Hà', '2003-01-05', N'Nữ', 'L07', 'LUAT', N'Luật dân sự', '2021-2025', N'Hải Phòng', 81),
('SV17', N'Lương Mạnh Hải', '2003-06-25', N'Nam', 'L08', 'XD', N'Kỹ sư xây dựng', '2021-2026', N'Nam Định', 76),
('SV18', N'Hồ Ngọc Hà', '2003-11-30', N'Nữ', 'L08', 'XD', N'Quản lý dự án', '2021-2026', N'Quảng Bình', 92),
('SV19', N'Đặng Văn Lâm', '2004-05-15', N'Nam', 'L09', 'DIEN', N'Điện tử viễn thông', '2022-2026', N'Hải Phòng', 87),
('SV20', N'Nguyễn Quang Hải', '2004-07-20', N'Nam', 'L09', 'DIEN', N'Điện dân dụng', '2022-2026', N'Hà Nội', 94),
('SV21', N'Đỗ Hùng Dũng', '2004-09-05', N'Nam', 'L10', 'HH', N'Hóa dược', '2022-2026', N'Gia Lai', 80),
('SV22', N'Quế Ngọc Hải', '2004-10-10', N'Nam', 'L10', 'HH', N'Hóa dầu', '2022-2026', N'Nghệ An', 85),
('SV23', N'Trần Đình Trọng', '2005-03-15', N'Nam', 'L11', 'SH', N'Vi sinh học', '2023-2027', N'Hà Tây', 77),
('SV24', N'Phan Văn Đức', '2005-08-20', N'Nam', 'L11', 'SH', N'Di truyền học', '2023-2027', N'Nghệ An', 82),
('SV25', N'Bùi Tiến Dũng', '2004-04-12', N'Nam', 'L12', 'SP', N'Sư phạm Toán', '2022-2026', N'Thanh Hóa', 89),
('SV26', N'Phạm Đức Huy', '2004-01-10', N'Nam', 'L12', 'SP', N'Sư phạm Lý', '2022-2026', N'Hải Dương', 74),
('SV27', N'Lương Xuân Trường', '2004-06-24', N'Nam', 'L13', 'MT', N'Khoa học môi trường', '2022-2026', N'Tuyên Quang', 96),
('SV28', N'Nguyễn Công Phượng', '2004-07-05', N'Nam', 'L13', 'MT', N'Công nghệ xanh', '2022-2026', N'Nghệ An', 91),
('SV29', N'Nguyễn Văn Toàn', '2005-05-12', N'Nam', 'L14', 'TC', N'Ngân hàng', '2023-2027', N'Hải Dương', 84),
('SV30', N'Vũ Văn Thanh', '2005-10-15', N'Nam', 'L14', 'TC', N'Thị trường chứng khoán', '2023-2027', N'Hải Dương', 86),
('SV31', N'Nguyễn Tuấn Anh', '2004-02-28', N'Nam', 'L15', 'BC', N'Báo chí truyền thông', '2022-2026', N'Thái Bình', 93),
('SV32', N'Nguyễn Phong Hồng Duy', '2004-03-08', N'Nam', 'L15', 'BC', N'Quan hệ công chúng', '2022-2026', N'Bình Phước', 81),
('SV33', N'Trần Minh Vương', '2004-08-15', N'Nam', 'L16', 'NT', N'Thiết kế đồ họa', '2022-2026', N'Thái Bình', 88),
('SV34', N'Nguyễn Anh Đức', '2004-12-30', N'Nam', 'L16', 'NT', N'Mỹ thuật', '2022-2026', N'Bình Dương', 75),
('SV35', N'Nguyễn Trọng Hoàng', '2003-04-14', N'Nam', 'L17', 'TT', N'Huấn luyện viên', '2021-2025', N'Nghệ An', 97),
('SV36', N'Đặng Văn Tới', '2003-09-19', N'Nam', 'L17', 'TT', N'Quản lý thể thao', '2021-2025', N'Hà Nội', 72),
('SV37', N'Phạm Tuấn Hải', '2004-11-22', N'Nam', 'L18', 'HHH', N'Vận tải biển', '2022-2026', N'Hà Nam', 85),
('SV38', N'Nguyễn Hoàng Đức', '2004-04-30', N'Nam', 'L18', 'HHH', N'Máy tàu thủy', '2022-2026', N'Hải Dương', 98),
('SV39', N'Phạm Xuân Mạnh', '2004-08-08', N'Nam', 'L19', 'VT', N'Logistics', '2022-2026', N'Nghệ An', 79),
('SV40', N'Nguyễn Tiến Linh', '2004-01-20', N'Nam', 'L19', 'VT', N'Chuỗi cung ứng', '2022-2026', N'Hải Dương', 84),
('SV41', N'Hà Đức Chinh', '2004-03-25', N'Nam', 'L20', 'KTR', N'Kiến trúc sư', '2022-2026', N'Phú Thọ', 73),
('SV42', N'Nguyễn Thành Chung', '2004-10-15', N'Nam', 'L20', 'KTR', N'Quy hoạch đô thị', '2022-2026', N'Tuyên Quang', 86),
('SV43', N'Nguyễn Hữu Thắng', '2003-12-05', N'Nam', 'L21', 'CP', N'Lý luận chính trị', '2021-2025', N'Huế', 88),
('SV44', N'Lê Văn Xuân', '2003-05-12', N'Nam', 'L21', 'CP', N'Công tác đảng', '2021-2025', N'Thanh Hóa', 80),
('SV45', N'Bùi Hoàng Việt Anh', '2004-09-05', N'Nam', 'L22', 'TL', N'Tâm lý học đường', '2022-2026', N'Thái Bình', 91),
('SV46', N'Nguyễn Thanh Bình', '2004-09-05', N'Nam', 'L22', 'TL', N'Tâm lý tội phạm', '2022-2026', N'Thái Bình', 82),
('SV47', N'Nhâm Mạnh Dũng', '2004-11-18', N'Nam', 'L23', 'NNA', N'Tiếng Anh du lịch', '2022-2026', N'Thái Bình', 89),
('SV48', N'Phan Tuấn Tài', '2004-02-28', N'Nam', 'L23', 'NNA', N'Tiếng Anh sư phạm', '2022-2026', N'Đắk Lắk', 94),
('SV49', N'Khuất Văn Khang', '2005-01-10', N'Nam', 'L24', 'NNP', N'Tiếng Pháp văn hóa', '2023-2027', N'Hà Nội', 87),
('SV50', N'Nguyễn Văn Tùng', '2005-04-15', N'Nam', 'L24', 'NNP', N'Tiếng Pháp kinh doanh', '2023-2027', N'Hà Nội', 80),
('SV51', N'Nguyễn Thanh Nhàn', '2005-08-20', N'Nam', 'L25', 'NNT', N'Tiếng Trung thương mại', '2023-2027', N'Tây Ninh', 82),
('SV52', N'Đinh Xuân Tiến', '2005-10-25', N'Nam', 'L25', 'NNT', N'Tiếng Trung du lịch', '2023-2027', N'Nghệ An', 78),
('SV53', N'Nguyễn Quốc Việt', '2005-12-01', N'Nam', 'L27', 'DTVT', N'Kỹ thuật Viễn thông', '2023-2027', N'Hải Phòng', 85),
('SV54', N'Lương Duy Cương', '2004-01-10', N'Nam', 'L27', 'DTVT', N'Mạng 5G', '2022-2026', N'Đà Nẵng', 79),
('SV55', N'Bùi Vĩ Hào', '2004-04-15', N'Nam', 'L28', 'QLD', N'Địa chính', '2022-2026', N'An Giang', 81),
('SV56', N'Nguyễn Đình Bắc', '2005-08-20', N'Nam', 'L28', 'QLD', N'Bản đồ học', '2023-2027', N'Nghệ An', 90),
('SV57', N'Nguyễn Thái Sơn', '2005-10-25', N'Nam', 'L29', 'VH', N'Di sản văn hóa', '2023-2027', N'Thanh Hóa', 88),
('SV58', N'Võ Minh Trọng', '2004-12-01', N'Nam', 'L29', 'VH', N'Văn hóa vùng miền', '2022-2026', N'Cần Thơ', 82),
('SV59', N'Nguyễn Minh Quang', '2004-01-10', N'Nam', 'L30', 'XHH', N'Nghiên cứu xã hội', '2022-2026', N'Hà Tĩnh', 77),
('SV60', N'Phạm Văn Luân', '2004-04-15', N'Nam', 'L30', 'XHH', N'Chính sách công', '2022-2026', N'Thanh Hóa', 80);

-- Bơm dữ liệu từ bảng tạm sang bảng gốc, TỰ ĐỘNG NỘI SUY CÁC CỘT CÒN THIẾU
INSERT INTO SinhVien (
    MaSV, TenSV, NgaySinh, GioiTinh, CCCD, NgayCap, NoiCap, DanToc, TonGiao, QueQuan, AnhChungMinh, 
    SoDienThoai, Email, HoKhauThuongTru, DiaChiTamTru, HoTenNguoiThan, NgheNghiepNguoiThan, SDTNguoiThan, 
    MaLop, MaKhoa, ChuyenNganh, NienKhoa, TrangThaiHocTap, DiemRenLuyen, HocBong, CongNo, MaBHYT, GhiChuSucKhoe, HoatDongNgoaiKhoa
)
SELECT 
    MaSV, TenSV, NgaySinh, GioiTinh, 
    '0310990000' + RIGHT(MaSV, 2), -- CCCD tự sinh theo MaSV
    '2022-01-15', N'Cục CSQLHC', N'Kinh', N'Không', QueQuan, 
    LOWER(MaSV) + '.jpg', -- Tên file ảnh tự sinh
    '09881230' + RIGHT(MaSV, 2), -- SĐT tự sinh
    LOWER(MaSV) + '@sv.edu.vn', -- Email tự sinh
    QueQuan, N'KTX Khu A, Trường ĐH', 
    N'Phụ huynh của ' + TenSV, N'Tự do', '09112220' + RIGHT(MaSV, 2), 
    MaLop, MaKhoa, ChuyenNganh, NienKhoa, 
    N'Đang học', DiemRenLuyen, 0, 0, 
    'HS40100000' + RIGHT(MaSV, 2), -- BHYT tự sinh
    N'Sức khỏe bình thường', N'Chưa tham gia hoạt động nào'
FROM #TempSV;

-- Xóa bảng tạm
DROP TABLE #TempSV;
GO

-- =========================================================
-- BƯỚC 6: SIÊU ĐỔ ĐIỂM (200+ dòng điểm ngẫu nhiên)
-- =========================================================
DECLARE @sv_id VARCHAR(20);
DECLARE sv_cursor CURSOR FOR SELECT MaSV FROM SinhVien;
OPEN sv_cursor;
FETCH NEXT FROM sv_cursor INTO @sv_id;
WHILE @@FETCH_STATUS = 0
BEGIN
    INSERT INTO Diem (MaSV, MaMon, DiemChuyenCan, DiemGK, DiemCK)
    SELECT TOP 4 @sv_id, MaMon, 
           ABS(CHECKSUM(NEWID()) % 4) + 7, 
           ABS(CHECKSUM(NEWID()) % 11), 
           ABS(CHECKSUM(NEWID()) % 11)
    FROM MonHoc ORDER BY NEWID();
    FETCH NEXT FROM sv_cursor INTO @sv_id;
END
CLOSE sv_cursor;
DEALLOCATE sv_cursor;
GO

-- Cập nhật điểm Pro cho sếp Hùng
UPDATE Diem SET DiemChuyenCan = 10, DiemGK = 10, DiemCK = 10 WHERE MaSV = 'SV01';

-- Kiểm tra kết quả cuối cùng
SELECT COUNT(*) as Tong_SV FROM SinhVien;
SELECT COUNT(*) as Tong_Diem FROM Diem;