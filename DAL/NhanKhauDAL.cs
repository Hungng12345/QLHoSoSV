using System.Data;

namespace DAL
{
    public class NhanKhauDAL
    {
        public DataTable GetThongKeVungMien()
        {
            string sql = @"
                SELECT 
                    QueQuan AS [Tỉnh/Thành Phố], 
                    COUNT(MaSV) AS [Số Lượng] 
                FROM SinhVien WITH(NOLOCK)
                WHERE QueQuan IS NOT NULL AND QueQuan <> ''
                GROUP BY QueQuan 
                ORDER BY [Số Lượng] DESC";

            return DataProvider.Instance.ExecuteQuery(sql);
        }

        public DataTable GetDanhSachYTe(string tuKhoa)
        {
            string sql = @"
                SELECT 
                    sv.MaSV AS [Mã SV], 
                    sv.TenSV AS [Họ Tên], 
                    l.TenLop AS [Lớp Học], 
                    sv.SoDienThoai AS [SĐT Liên Hệ], 
                    sv.GhiChuSucKhoe AS [Lưu Ý Y Tế (QUAN TRỌNG)]
                FROM SinhVien sv WITH(NOLOCK)
                INNER JOIN LopHoc l WITH(NOLOCK) ON sv.MaLop = l.MaLop
                WHERE sv.GhiChuSucKhoe IS NOT NULL 
                  AND sv.GhiChuSucKhoe <> ''
                  AND (sv.TenSV LIKE @key1 OR sv.MaSV LIKE @key2)";

            string formatKey = "%" + tuKhoa + "%";

            // Truyền chuẩn 2 tham số để bít hoàn toàn lỗi Out of Index của mảng object
            return DataProvider.Instance.ExecuteQuery(sql, new object[] { formatKey, formatKey });
        }
    }
}