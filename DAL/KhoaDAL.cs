using System;
using System.Data;
using DTO;

namespace DAL
{
    public class KhoaDAL
    {
        public DataTable GetAllKhoa()
        {
            string query = "SELECT MaKhoa, TenKhoa, VanPhongKhoa, SoDienThoaiKhoa FROM Khoa WITH(NOLOCK)";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public DataTable TimKiemKhoa(string keyword)
        {
            string query = @"
                SELECT MaKhoa, TenKhoa, VanPhongKhoa, SoDienThoaiKhoa 
                FROM Khoa WITH(NOLOCK) 
                WHERE MaKhoa LIKE @key1 OR TenKhoa LIKE @key2";

            string formatKey = "%" + keyword + "%";

            return DataProvider.Instance.ExecuteQuery(query, new object[] { formatKey, formatKey });
        }

        public bool ThemKhoa(Khoa khoa)
        {
            string query = @"
                INSERT INTO Khoa (MaKhoa, TenKhoa, VanPhongKhoa, SoDienThoaiKhoa) 
                VALUES (@MaKhoa, @TenKhoa, @VP, @SDT)";

            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] {
                khoa.MaKhoa, khoa.TenKhoa, khoa.VanPhongKhoa, khoa.SoDienThoaiKhoa
            });

            if (result > 0)
            {
                DataProvider.Instance.WriteLog("Thêm Khoa", $"Mã: {khoa.MaKhoa}, Tên: {khoa.TenKhoa}");
                return true;
            }
            return false;
        }

        public bool SuaKhoa(Khoa khoa)
        {
            string query = @"
                UPDATE Khoa 
                SET TenKhoa = @TenKhoa, VanPhongKhoa = @VP, SoDienThoaiKhoa = @SDT 
                WHERE MaKhoa = @MaKhoa";

            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] {
                khoa.TenKhoa, khoa.VanPhongKhoa, khoa.SoDienThoaiKhoa, khoa.MaKhoa
            });

            if (result > 0)
            {
                DataProvider.Instance.WriteLog("Sửa Khoa", $"Cập nhật mã: {khoa.MaKhoa}");
                return true;
            }
            return false;
        }

        public bool XoaKhoa(string maKhoa)
        {
            string query = "DELETE FROM Khoa WHERE MaKhoa = @MaKhoa";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maKhoa });

            if (result > 0)
            {
                DataProvider.Instance.WriteLog("Xóa Khoa", $"Đã xóa mã: {maKhoa}");
                return true;
            }
            return false;
        }
    }
}