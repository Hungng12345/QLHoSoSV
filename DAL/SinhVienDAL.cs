using System;
using System.Data;
using DTO;

namespace DAL
{
    public class SinhVienDAL
    {
        public DataTable LoadSinhVien()
        {
            string sql = @"
                SELECT sv.*, k.TenKhoa, l.TenLop 
                FROM SinhVien sv WITH(NOLOCK)
                LEFT JOIN Khoa k WITH(NOLOCK) ON sv.MaKhoa = k.MaKhoa
                LEFT JOIN LopHoc l WITH(NOLOCK) ON sv.MaLop = l.MaLop";

            return DataProvider.Instance.ExecuteQuery(sql);
        }

        public DataTable GetDanhSachLinhHoat(string maKhoa, string maLop, string nienKhoa)
        {
            string sql = @"
                SELECT 
                    sv.MaSV, sv.TenSV, sv.NgaySinh, sv.GioiTinh, sv.CCCD, sv.NgayCap, sv.NoiCap, 
                    sv.DanToc, sv.TonGiao, sv.QueQuan, sv.SoDienThoai, sv.Email, 
                    sv.HoKhauThuongTru, sv.DiaChiTamTru, sv.HoTenNguoiThan, 
                    sv.NgheNghiepNguoiThan, sv.SDTNguoiThan, 
                    k.TenKhoa, l.TenLop, sv.ChuyenNganh, sv.NienKhoa, 
                    sv.TrangThaiHocTap, sv.DiemRenLuyen, sv.HocBong, 
                    sv.CongNo, sv.MaBHYT, sv.GhiChuSucKhoe, sv.HoatDongNgoaiKhoa
                FROM SinhVien sv WITH(NOLOCK)
                LEFT JOIN LopHoc l WITH(NOLOCK) ON sv.MaLop = l.MaLop
                LEFT JOIN Khoa k WITH(NOLOCK) ON sv.MaKhoa = k.MaKhoa
                WHERE (@maKhoa1 = '' OR sv.MaKhoa = @maKhoa2)
                  AND (@maLop1 = '' OR sv.MaLop = @maLop2)
                  AND (@nienKhoa1 = '' OR sv.NienKhoa = @nienKhoa2)";

            return DataProvider.Instance.ExecuteQuery(sql, new object[] { maKhoa, maKhoa, maLop, maLop, nienKhoa, nienKhoa });
        }

        public DataTable TimKiemSinhVien(string keyword)
        {
            string sql = @"
                SELECT sv.*, k.TenKhoa, l.TenLop 
                FROM SinhVien sv WITH(NOLOCK)
                LEFT JOIN Khoa k WITH(NOLOCK) ON sv.MaKhoa = k.MaKhoa
                LEFT JOIN LopHoc l WITH(NOLOCK) ON sv.MaLop = l.MaLop
                WHERE sv.MaSV LIKE @key1 OR sv.TenSV LIKE @key2";

            string formatKeyword = "%" + keyword + "%";
            return DataProvider.Instance.ExecuteQuery(sql, new object[] { formatKeyword, formatKeyword });
        }

        public bool ThemSinhVien(SinhVien sv)
        {
            string sql = @"
                INSERT INTO SinhVien (
                    MaSV, TenSV, NgaySinh, GioiTinh, CCCD, NgayCap, NoiCap, DanToc, TonGiao, QueQuan, AnhChungMinh,
                    SoDienThoai, Email, HoKhauThuongTru, DiaChiTamTru, HoTenNguoiThan, NgheNghiepNguoiThan, SDTNguoiThan,
                    MaKhoa, MaLop, ChuyenNganh, NienKhoa, TrangThaiHocTap, DiemRenLuyen,
                    HocBong, CongNo, MaBHYT, GhiChuSucKhoe, HoatDongNgoaiKhoa
                ) VALUES ( 
                    @MaSV, @TenSV, @NgaySinh, @GioiTinh, @CCCD, @NgayCap, @NoiCap, @DanToc, @TonGiao, @QueQuan, @AnhChungMinh,
                    @SoDienThoai, @Email, @HoKhauThuongTru, @DiaChiTamTru, @HoTenNguoiThan, @NgheNghiepNguoiThan, @SDTNguoiThan,
                    @MaKhoa, @MaLop, @ChuyenNganh, @NienKhoa, @TrangThaiHocTap, @DiemRenLuyen,
                    @HocBong, @CongNo, @MaBHYT, @GhiChuSucKhoe, @HoatDongNgoaiKhoa
                )";

            int result = DataProvider.Instance.ExecuteNonQuery(sql, new object[] {
                sv.MaSV, sv.TenSV, sv.NgaySinh, sv.GioiTinh, sv.CCCD, sv.NgayCap, sv.NoiCap, sv.DanToc, sv.TonGiao, sv.QueQuan, sv.AnhChungMinh,
                sv.SoDienThoai, sv.Email, sv.HoKhauThuongTru, sv.DiaChiTamTru, sv.HoTenNguoiThan, sv.NgheNghiepNguoiThan, sv.SDTNguoiThan,
                sv.MaKhoa, sv.MaLop, sv.ChuyenNganh, sv.NienKhoa, sv.TrangThaiHocTap, sv.DiemRenLuyen,
                sv.HocBong, sv.CongNo, sv.MaBHYT, sv.GhiChuSucKhoe, sv.HoatDongNgoaiKhoa
            });

            if (result > 0)
            {
                DataProvider.Instance.WriteLog("Thêm Sinh Viên", $"Mã: {sv.MaSV} - {sv.TenSV}");
                return true;
            }
            return false;
        }

        public bool SuaSinhVien(SinhVien sv)
        {
            string sql = @"
                UPDATE SinhVien SET 
                    TenSV = @TenSV, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh, CCCD = @CCCD, NgayCap = @NgayCap, NoiCap = @NoiCap, 
                    DanToc = @DanToc, TonGiao = @TonGiao, QueQuan = @QueQuan, AnhChungMinh = @AnhChungMinh,
                    SoDienThoai = @SoDienThoai, Email = @Email, HoKhauThuongTru = @HoKhauThuongTru, DiaChiTamTru = @DiaChiTamTru, 
                    HoTenNguoiThan = @HoTenNguoiThan, NgheNghiepNguoiThan = @NgheNghiepNguoiThan, SDTNguoiThan = @SDTNguoiThan,
                    MaKhoa = @MaKhoa, MaLop = @MaLop, ChuyenNganh = @ChuyenNganh, NienKhoa = @NienKhoa, 
                    TrangThaiHocTap = @TrangThaiHocTap, DiemRenLuyen = @DiemRenLuyen,
                    HocBong = @HocBong, CongNo = @CongNo, MaBHYT = @MaBHYT, GhiChuSucKhoe = @GhiChuSucKhoe, HoatDongNgoaiKhoa = @HoatDongNgoaiKhoa
                WHERE MaSV = @MaSV";

            int result = DataProvider.Instance.ExecuteNonQuery(sql, new object[] {
                sv.TenSV, sv.NgaySinh, sv.GioiTinh, sv.CCCD, sv.NgayCap, sv.NoiCap,
                sv.DanToc, sv.TonGiao, sv.QueQuan, sv.AnhChungMinh,
                sv.SoDienThoai, sv.Email, sv.HoKhauThuongTru, sv.DiaChiTamTru,
                sv.HoTenNguoiThan, sv.NgheNghiepNguoiThan, sv.SDTNguoiThan,
                sv.MaKhoa, sv.MaLop, sv.ChuyenNganh, sv.NienKhoa,
                sv.TrangThaiHocTap, sv.DiemRenLuyen,
                sv.HocBong, sv.CongNo, sv.MaBHYT, sv.GhiChuSucKhoe, sv.HoatDongNgoaiKhoa,
                sv.MaSV
            });

            if (result > 0)
            {
                DataProvider.Instance.WriteLog("Sửa Sinh Viên", $"Cập nhật mã: {sv.MaSV}");
                return true;
            }
            return false;
        }

        public bool XoaSinhVien(string maSV)
        {
            // Xóa điểm trước để tránh dính lỗi khóa ngoại (Foreign Key)
            DataProvider.Instance.ExecuteNonQuery("DELETE FROM Diem WHERE MaSV = @ma", new object[] { maSV });
            int result = DataProvider.Instance.ExecuteNonQuery("DELETE FROM SinhVien WHERE MaSV = @ma", new object[] { maSV });

            if (result > 0)
            {
                DataProvider.Instance.WriteLog("Xóa Sinh Viên", $"Đã xóa hồ sơ: {maSV}");
                return true;
            }
            return false;
        }
    }
}