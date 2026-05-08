using System;
using System.Data;
using DAL;

using DataTable = System.Data.DataTable;

namespace BUS
{
    public class AuditLogBUS
    {
        private readonly AuditLogDAL logDal = new AuditLogDAL();

        // 1. Kéo dữ liệu Log
        public DataTable GetLogs(DateTime tuNgay, DateTime denNgay, string username, string hanhDong)
        {
            if (tuNgay > denNgay)
            {
                DateTime temp = tuNgay;
                tuNgay = denNgay;
                denNgay = temp;
            }

            string safeUser = string.IsNullOrWhiteSpace(username) ? "" : username.Trim();
            string safeAction = string.IsNullOrWhiteSpace(hanhDong) ? "" : hanhDong.Trim();

            return logDal.GetLogs(tuNgay, denNgay, safeUser, safeAction);
        }

        // 2. Dọn rác hệ thống (Đã nâng cấp thêm tham số out string msg để báo cáo UI)
        public bool ClearOldLogs(int soNgayGiuLai, out string msg)
        {
            if (soNgayGiuLai <= 0)
            {
                msg = "Số ngày giữ lại phải lớn hơn 0 sếp nhé!";
                return false;
            }

            try
            {
                int rowsAffected = logDal.ClearOldLogs(soNgayGiuLai);
                msg = $"Đã dọn dẹp thành công {rowsAffected} dòng nhật ký rác!";
                return true;
            }
            catch (Exception ex)
            {
                msg = "Lỗi SQL: Không thể dọn dẹp log lúc này! " + ex.Message;
                return false;
            }
        }
    }
}