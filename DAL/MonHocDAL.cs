using System;
using System.Data;
using DTO;
// 🚀 TỐI ƯU: Ép kiểu an toàn để tránh lỗi Ambiguous Reference
using DataTable = System.Data.DataTable;

namespace DAL
{
    public class MonHocDAL
    {
        // 1. Lấy toàn bộ môn học 
        public DataTable GetAllMon()
        {
            // 🚀 ĐÃ FIX: Thêm m.SoTinChi vào lệnh SELECT
            string query = @"SELECT m.MaMon, m.TenMon, m.SoTinChi, k.TenKhoa, m.MaKhoa 
                             FROM MonHoc m 
                             INNER JOIN Khoa k ON m.MaKhoa = k.MaKhoa";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        // 2. Lấy môn học theo Mã Khoa 
        public DataTable GetMonHocByKhoa(string maKhoa)
        {
            // 🚀 ĐÃ FIX: Thêm SoTinChi
            string query = "SELECT MaMon, TenMon, SoTinChi FROM MonHoc WHERE MaKhoa = @MaKhoa ";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { maKhoa });
        }

        // 3. Tìm kiếm môn học
        public DataTable TimKiemMon(string keyword)
        {
            // 🚀 ĐÃ FIX: Thêm m.SoTinChi vào lệnh SELECT
            string query = @"SELECT m.MaMon, m.TenMon, m.SoTinChi, k.TenKhoa, m.MaKhoa 
                             FROM MonHoc m 
                             INNER JOIN Khoa k ON m.MaKhoa = k.MaKhoa
                             WHERE m.MaMon LIKE @key1 OR m.TenMon LIKE @key2 ";

            string formatKey = "%" + keyword + "%";

            return DataProvider.Instance.ExecuteQuery(query, new object[] { formatKey, formatKey });
        }

        // 4. Thêm Môn học mới
        public bool ThemMon(MonHoc mon)
        {
            // 🚀 ĐÃ FIX: Thêm cột SoTinChi và tham số @SoTinChi
            string query = "INSERT INTO MonHoc (MaMon, TenMon, MaKhoa, SoTinChi) VALUES ( @MaMon , @TenMon , @MaKhoa , @SoTinChi )";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] {
                mon.MaMon,
                mon.TenMon,
                mon.MaKhoa,
                mon.SoTinChi // 🚀 Bơm giá trị tín chỉ xuống DB
            });

            if (result > 0)
            {
                DataProvider.Instance.WriteLog("Thêm Môn", $"Mã: {mon.MaMon}, Tên: {mon.TenMon}, TC: {mon.SoTinChi}");
                return true;
            }
            return false;
        }

        // 5. Sửa thông tin Môn học
        public bool SuaMon(MonHoc mon)
        {
            // 🚀 ĐÃ FIX: Cập nhật thêm SoTinChi
            string query = "UPDATE MonHoc SET TenMon = @TenMon , MaKhoa = @MaKhoa , SoTinChi = @SoTinChi WHERE MaMon = @MaMon ";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] {
                mon.TenMon,
                mon.MaKhoa,
                mon.SoTinChi, 
                mon.MaMon
            });

            if (result > 0)
            {
                DataProvider.Instance.WriteLog("Sửa Môn", $"Cập nhật mã: {mon.MaMon}");
                return true;
            }
            return false;
        }

        // 6. Xóa Môn học
        public bool XoaMon(string maMon)
        {
            string query = "DELETE FROM MonHoc WHERE MaMon = @MaMon ";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maMon });

            if (result > 0)
            {
                DataProvider.Instance.WriteLog("Xóa Môn", $"Đã xóa mã: {maMon}");
                return true;
            }
            return false;
        }
    }
}