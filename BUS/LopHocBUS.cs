using System;
using System.Data;
using DAL;
using DTO;

namespace BUS
{
    public class LopHocBUS
    {
        private readonly LopHocDAL dal = new LopHocDAL();

        public DataTable GetAllLop()
        {
            return dal.GetAllLop();
        }

        public DataTable GetLopByKhoa(string maKhoa)
        {
            if (string.IsNullOrEmpty(maKhoa))
                return new DataTable();

            return dal.GetLopByKhoa(maKhoa);
        }

        public DataTable TimKiemLop(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return dal.GetAllLop();

            return dal.TimKiemLop(keyword.Trim());
        }

        public bool ThemLop(LopHoc lop, out string msg)
        {
            if (string.IsNullOrWhiteSpace(lop.MaLop) || string.IsNullOrWhiteSpace(lop.TenLop) || string.IsNullOrWhiteSpace(lop.MaKhoa))
            {
                msg = "Thiếu thông tin bắt buộc (Mã/Tên/Khoa).";
                return false;
            }

            if (dal.ThemLop(lop))
            {
                msg = "Thêm thành công!";
                return true;
            }

            msg = "Thêm thất bại (Trùng mã).";
            return false;
        }

        public bool SuaLop(LopHoc lop, out string msg)
        {
            if (string.IsNullOrWhiteSpace(lop.MaLop) || string.IsNullOrWhiteSpace(lop.TenLop) || string.IsNullOrWhiteSpace(lop.MaKhoa))
            {
                msg = "Thiếu thông tin bắt buộc.";
                return false;
            }

            if (dal.SuaLop(lop))
            {
                msg = "Cập nhật thành công!";
                return true;
            }

            msg = "Cập nhật thất bại.";
            return false;
        }

        public bool XoaLop(string maLop, out string msg)
        {
            if (string.IsNullOrWhiteSpace(maLop))
            {
                msg = "Thiếu mã lớp.";
                return false;
            }

            if (dal.XoaLop(maLop))
            {
                msg = "Xóa thành công!";
                return true;
            }

            msg = "Xóa thất bại (Lớp đang chứa Sinh viên).";
            return false;
        }
    }
}