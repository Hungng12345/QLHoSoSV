using System;
using System.Data;
using System.Linq;
using DAL;
using DTO;

namespace BUS
{
    public class KhoaBUS
    {
        private readonly KhoaDAL dal = new KhoaDAL();

        public DataTable GetAllKhoa()
        {
            return dal.GetAllKhoa();
        }

        public DataTable TimKiemKhoa(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return dal.GetAllKhoa();

            return dal.TimKiemKhoa(keyword.Trim());
        }

        public bool ThemKhoa(Khoa khoa, out string msg)
        {
            if (string.IsNullOrWhiteSpace(khoa.MaKhoa) || string.IsNullOrWhiteSpace(khoa.TenKhoa))
            {
                msg = "Mã Khoa và Tên Khoa không được để trống.";
                return false;
            }

            if (!string.IsNullOrEmpty(khoa.SoDienThoaiKhoa) && !khoa.SoDienThoaiKhoa.All(char.IsDigit))
            {
                msg = "Số điện thoại chỉ được chứa chữ số.";
                return false;
            }

            if (dal.ThemKhoa(khoa))
            {
                msg = "Thêm khoa thành công!";
                return true;
            }

            msg = "Thêm thất bại (Trùng mã khoa hoặc lỗi CSDL).";
            return false;
        }

        public bool SuaKhoa(Khoa khoa, out string msg)
        {
            if (string.IsNullOrWhiteSpace(khoa.MaKhoa))
            {
                msg = "Thiếu thông tin Mã Khoa cần sửa.";
                return false;
            }

            if (dal.SuaKhoa(khoa))
            {
                msg = "Cập nhật thành công!";
                return true;
            }

            msg = "Cập nhật thất bại.";
            return false;
        }

        public bool XoaKhoa(string maKhoa, out string msg)
        {
            if (string.IsNullOrWhiteSpace(maKhoa))
            {
                msg = "Thiếu thông tin để xóa.";
                return false;
            }

            if (dal.XoaKhoa(maKhoa))
            {
                msg = "Xóa thành công!";
                return true;
            }

            msg = "Xóa thất bại (Khoa đang chứa dữ liệu Lớp/Sinh viên).";
            return false;
        }
    }
}