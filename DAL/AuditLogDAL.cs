using System;
using System.Data;

using DataTable = System.Data.DataTable;

namespace DAL
{
    public class AuditLogDAL
    {
        // 1. Kéo dữ liệu Log với bộ lọc
        public DataTable GetLogs(DateTime tuNgay, DateTime denNgay, string username, string hanhDong)
        {
            // Định dạng lại ngày để quét trọn vẹn đến 23:59:59 của ngày kết thúc
            string tuNgayStr = tuNgay.ToString("yyyy-MM-dd 00:00:00");
            string denNgayStr = denNgay.ToString("yyyy-MM-dd 23:59:59");

            string sql = @"
                SELECT 
                    LogId AS [Mã Trace],
                    ThoiGian AS [Thời Gian],
                    Username AS [Tài Khoản],
                    HanhDong AS [Hành Động],
                    ChiTiet AS [Chi Tiết Sự Kiện]
                FROM AuditLog
                WHERE ThoiGian >= @tuNgay AND ThoiGian <= @denNgay 
                  AND ( @username = '' OR Username LIKE @username )
                  AND ( @hanhDong = '' OR HanhDong = @hanhDong )
                ORDER BY ThoiGian DESC"; // Mới nhất lên đầu

            string formatUser = string.IsNullOrEmpty(username) ? "" : "%" + username + "%";

            return DataProvider.Instance.ExecuteQuery(sql, new object[] { tuNgayStr, denNgayStr, formatUser, hanhDong });
        }

        // 2. Hàm dọn rác hệ thống (Xóa log cũ)
        public int ClearOldLogs(int soNgayGiuLai)
        {
            string sql = "DELETE FROM AuditLog WHERE ThoiGian < DATEADD(day, - @ngay , GETDATE())";
            return DataProvider.Instance.ExecuteNonQuery(sql, new object[] { soNgayGiuLai });
        }
    }
}