using System;
using System.Data;
using DAL;
using DTO;

namespace BUS
{
    public class DiemBUS
    {
        private readonly DiemDAL diemDal = new DiemDAL();

        public DataTable GetBaoCaoDiem(string maLop, string maMon)
        {
            return diemDal.GetBaoCaoDiem(maLop ?? "", maMon ?? "");
        }

        public DataTable GetDanhSachDiem()
        {
            return diemDal.GetDanhSachDiem();
        }

        public DataTable GetDiemSinhVienCuThe(string maSV, string maMon)
        {
            if (string.IsNullOrEmpty(maSV) || string.IsNullOrEmpty(maMon))
                return null;

            return diemDal.GetDiemSinhVienCuThe(maSV, maMon);
        }

        public bool LuuDiem(Diem diem, out string msg)
        {
            if (string.IsNullOrWhiteSpace(diem.MaSV) || string.IsNullOrWhiteSpace(diem.MaMon))
            {
                msg = "Thiếu thông tin Sinh viên hoặc Môn học.";
                return false;
            }

            if (IsInvalidScore(diem.DiemChuyenCan) || IsInvalidScore(diem.DiemGK) || IsInvalidScore(diem.DiemCK))
            {
                msg = "Điểm không hợp lệ (yêu cầu 0-10).";
                return false;
            }

            if (diemDal.LuuDiem(diem))
            {
                msg = "Lưu thành công!";
                return true;
            }

            msg = "Lỗi ghi dữ liệu xuống CSDL.";
            return false;
        }

        public bool XoaDiem(string maSV, string maMon, out string msg)
        {
            if (string.IsNullOrEmpty(maSV) || string.IsNullOrEmpty(maMon))
            {
                msg = "Thiếu thông tin để xóa.";
                return false;
            }

            if (diemDal.XoaDiem(maSV, maMon))
            {
                msg = "Xóa thành công!";
                return true;
            }

            msg = "Dữ liệu không tồn tại.";
            return false;
        }

        private bool IsInvalidScore(double score)
        {
            return score < 0 || score > 10;
        }
    }
}