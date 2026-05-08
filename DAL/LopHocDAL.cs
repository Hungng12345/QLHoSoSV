using System;
using System.Data;
using DTO;

namespace DAL
{
    public class LopHocDAL
    {
        public DataTable GetAllLop()
        {
            string query = @"
                SELECT l.MaLop, l.TenLop, k.TenKhoa, l.MaKhoa 
                FROM LopHoc l WITH(NOLOCK)
                INNER JOIN Khoa k WITH(NOLOCK) ON l.MaKhoa = k.MaKhoa";

            return DataProvider.Instance.ExecuteQuery(query);
        }

        public DataTable GetLopByKhoa(string maKhoa)
        {
            string query = "SELECT MaLop, TenLop FROM LopHoc WITH(NOLOCK) WHERE MaKhoa = @MaKhoa";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { maKhoa });
        }

        public DataTable TimKiemLop(string keyword)
        {
            string query = @"
                SELECT l.MaLop, l.TenLop, k.TenKhoa, l.MaKhoa 
                FROM LopHoc l WITH(NOLOCK)
                INNER JOIN Khoa k WITH(NOLOCK) ON l.MaKhoa = k.MaKhoa
                WHERE l.MaLop LIKE @key1 OR l.TenLop LIKE @key2";

            string formatKey = "%" + keyword + "%";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { formatKey, formatKey });
        }

        public bool ThemLop(LopHoc lop)
        {
            string query = "INSERT INTO LopHoc (MaLop, TenLop, MaKhoa) VALUES (@MaLop, @TenLop, @MaKhoa)";

            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] {
                lop.MaLop, lop.TenLop, lop.MaKhoa
            });

            if (result > 0)
            {
                DataProvider.Instance.WriteLog("Thêm Lớp", $"Mã: {lop.MaLop}, Thuộc Khoa: {lop.MaKhoa}");
                return true;
            }
            return false;
        }

        public bool SuaLop(LopHoc lop)
        {
            string query = "UPDATE LopHoc SET TenLop = @TenLop, MaKhoa = @MaKhoa WHERE MaLop = @MaLop";

            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] {
                lop.TenLop, lop.MaKhoa, lop.MaLop
            });

            if (result > 0)
            {
                DataProvider.Instance.WriteLog("Sửa Lớp", $"Cập nhật mã: {lop.MaLop}");
                return true;
            }
            return false;
        }

        public bool XoaLop(string maLop)
        {
            string query = "DELETE FROM LopHoc WHERE MaLop = @MaLop";

            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maLop });

            if (result > 0)
            {
                DataProvider.Instance.WriteLog("Xóa Lớp", $"Đã xóa mã: {maLop}");
                return true;
            }
            return false;
        }
    }
}