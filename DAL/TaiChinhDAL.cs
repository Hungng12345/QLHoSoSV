using System.Data;

namespace DAL
{
    public class TaiChinhDAL
    {
        public DataTable GetBaoCaoTaiChinh(string maKhoa, string maLop, int loaiBaoCao)
        {
            string sql = @"
                SELECT 
                    sv.MaSV AS [Mã SV], 
                    sv.TenSV AS [Họ và Tên], 
                    k.TenKhoa AS [Khoa],
                    l.TenLop AS [Lớp Học],
                    sv.SoDienThoai AS [Số Điện Thoại],
                    sv.HocBong AS [Học Bổng (VNĐ)],
                    sv.CongNo AS [Công Nợ (VNĐ)]
                FROM SinhVien sv WITH(NOLOCK)
                INNER JOIN LopHoc l WITH(NOLOCK) ON sv.MaLop = l.MaLop
                INNER JOIN Khoa k WITH(NOLOCK) ON sv.MaKhoa = k.MaKhoa
                WHERE (@maKhoa1 = '' OR sv.MaKhoa = @maKhoa2)
                  AND (@maLop1 = '' OR sv.MaLop = @maLop2)";

            // 1: Báo cáo nợ học phí | 2: Báo cáo sinh viên nhận học bổng
            if (loaiBaoCao == 1) sql += " AND sv.CongNo > 0";
            else if (loaiBaoCao == 2) sql += " AND sv.HocBong > 0";

            // Truyền chuẩn 4 tham số để khớp tuyệt đối với 4 biến @ trong chuỗi SQL
            return DataProvider.Instance.ExecuteQuery(sql, new object[] { maKhoa, maKhoa, maLop, maLop });
        }
    }
}