using System;
using System.Data;
using DAL;
using DTO;

namespace BUS
{
    public class MonHocBUS
    {
        private readonly MonHocDAL dal = new MonHocDAL();

        public DataTable GetAllMon()
        {
            return dal.GetAllMon();
        }

        public DataTable GetMonHocByKhoa(string maKhoa)
        {
            if (string.IsNullOrEmpty(maKhoa))
                return new DataTable();

            return dal.GetMonHocByKhoa(maKhoa);
        }

        public DataTable TimKiemMon(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return dal.GetAllMon();

            return dal.TimKiemMon(keyword.Trim());
        }

        public bool ThemMon(MonHoc mon, out string msg)
        {
            if (string.IsNullOrWhiteSpace(mon.MaMon) || string.IsNullOrWhiteSpace(mon.TenMon) || string.IsNullOrWhiteSpace(mon.MaKhoa))
            {
                msg = "Thiếu thông tin bắt buộc (Mã/Tên/Khoa).";
                return false;
            }

            if (mon.SoTinChi <= 0)
            {
                msg = "Số tín chỉ phải lớn hơn 0.";
                return false;
            }

            if (dal.ThemMon(mon))
            {
                msg = "Thêm thành công!";
                return true;
            }

            msg = "Thêm thất bại (Trùng mã môn).";
            return false;
        }

        public bool SuaMon(MonHoc mon, out string msg)
        {
            if (string.IsNullOrWhiteSpace(mon.MaMon) || string.IsNullOrWhiteSpace(mon.TenMon) || string.IsNullOrWhiteSpace(mon.MaKhoa))
            {
                msg = "Thiếu thông tin bắt buộc.";
                return false;
            }

            if (mon.SoTinChi <= 0)
            {
                msg = "Số tín chỉ phải lớn hơn 0.";
                return false;
            }

            if (dal.SuaMon(mon))
            {
                msg = "Cập nhật thành công!";
                return true;
            }

            msg = "Cập nhật thất bại.";
            return false;
        }

        public bool XoaMon(string maMon, out string msg)
        {
            if (string.IsNullOrWhiteSpace(maMon))
            {
                msg = "Thiếu mã môn.";
                return false;
            }

            if (dal.XoaMon(maMon))
            {
                msg = "Xóa thành công!";
                return true;
            }

            msg = "Xóa thất bại (Môn học đang chứa dữ liệu Điểm).";
            return false;
        }
    }
}