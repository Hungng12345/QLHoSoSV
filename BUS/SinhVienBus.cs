using System;
using System.Data;
using System.Text.RegularExpressions;
using DAL;
using DTO;

namespace BUS
{
    public class SinhVienBUS
    {
        private readonly SinhVienDAL dal = new SinhVienDAL();

        public DataTable LoadSinhVien() => dal.LoadSinhVien();

        public DataTable TimKiem(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return dal.LoadSinhVien();

            return dal.TimKiemSinhVien(keyword.Trim());
        }

        public DataTable GetDanhSachXuat(string maKhoa, string maLop, string nienKhoa)
        {
            return dal.GetDanhSachLinhHoat(maKhoa ?? "", maLop ?? "", nienKhoa ?? "");
        }

        private bool KiemTraDuLieu(SinhVien sv, out string errorMsg)
        {
            errorMsg = "";

            if (string.IsNullOrWhiteSpace(sv.MaSV) ||
                string.IsNullOrWhiteSpace(sv.TenSV) ||
                string.IsNullOrWhiteSpace(sv.MaKhoa) ||
                string.IsNullOrWhiteSpace(sv.MaLop) ||
                string.IsNullOrWhiteSpace(sv.NienKhoa) ||
                string.IsNullOrWhiteSpace(sv.ChuyenNganh))
            {
                errorMsg = "Thiếu thông tin bắt buộc.";
                return false;
            }

            if (sv.DiemRenLuyen < 0 || sv.DiemRenLuyen > 100)
            {
                errorMsg = "Điểm rèn luyện không hợp lệ (0-100).";
                return false;
            }

            if (sv.HocBong < 0 || sv.CongNo < 0)
            {
                errorMsg = "Tài chính không được âm.";
                return false;
            }

            if (sv.NgaySinh >= DateTime.Now.AddYears(-15))
            {
                errorMsg = "Sinh viên phải từ 15 tuổi trở lên.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(sv.Email) && !Regex.IsMatch(sv.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errorMsg = "Sai định dạng Email.";
                return false;
            }

            return true;
        }

        public bool ThemSinhVien(SinhVien sv, out string msg)
        {
            if (!KiemTraDuLieu(sv, out msg)) return false;

            if (dal.ThemSinhVien(sv))
            {
                msg = "Thêm sinh viên thành công!";
                return true;
            }

            msg = "Thêm thất bại (Trùng mã SV).";
            return false;
        }

        public bool SuaSinhVien(SinhVien sv, out string msg)
        {
            if (!KiemTraDuLieu(sv, out msg)) return false;

            if (dal.SuaSinhVien(sv))
            {
                msg = "Cập nhật thành công!";
                return true;
            }

            msg = "Cập nhật thất bại.";
            return false;
        }

        public bool XoaSinhVien(string maSV, out string msg)
        {
            if (string.IsNullOrWhiteSpace(maSV))
            {
                msg = "Chưa chọn sinh viên.";
                return false;
            }

            if (dal.XoaSinhVien(maSV))
            {
                msg = "Xóa thành công!";
                return true;
            }

            msg = "Xóa thất bại.";
            return false;
        }
    }
}