using System;
using System.Data;
using DTO;

namespace DAL
{
    public class DiemDAL
    {
        public DataTable GetDanhSachDiem()
        {
            string query = @"
                SELECT d.MaSV, s.TenSV, m.TenMon, 
                       d.DiemChuyenCan, d.DiemGK, d.DiemCK, 
                       ROUND((d.DiemChuyenCan * 0.1 + d.DiemGK * 0.3 + d.DiemCK * 0.6), 2) AS DiemTK 
                FROM Diem d WITH(NOLOCK)
                INNER JOIN SinhVien s WITH(NOLOCK) ON d.MaSV = s.MaSV 
                INNER JOIN MonHoc m WITH(NOLOCK) ON d.MaMon = m.MaMon";

            return DataProvider.Instance.ExecuteQuery(query);
        }

        public DataTable GetBaoCaoDiem(string maLop, string maMon)
        {
            string sql = @"
                SELECT 
                    sv.MaSV AS [Mã SV], 
                    sv.TenSV AS [Họ và Tên], 
                    l.TenLop AS [Lớp Học],
                    m.TenMon AS [Môn Học],
                    d.DiemChuyenCan AS [Chuyên Cần (10%)],
                    d.DiemGK AS [Giữa Kỳ (30%)],
                    d.DiemCK AS [Cuối Kỳ (60%)],
                    ROUND((d.DiemChuyenCan * 0.1 + d.DiemGK * 0.3 + d.DiemCK * 0.6), 2) AS [Điểm Tổng Kết],
                    CASE 
                        WHEN (d.DiemChuyenCan * 0.1 + d.DiemGK * 0.3 + d.DiemCK * 0.6) >= 4.0 THEN N'Qua môn'
                        ELSE N'Học lại'
                    END AS [Trạng Thái]
                FROM Diem d WITH(NOLOCK)
                INNER JOIN SinhVien sv WITH(NOLOCK) ON d.MaSV = sv.MaSV
                INNER JOIN MonHoc m WITH(NOLOCK) ON d.MaMon = m.MaMon
                INNER JOIN LopHoc l WITH(NOLOCK) ON sv.MaLop = l.MaLop
                WHERE (@maLop = '' OR sv.MaLop = @maLop)
                  AND (@maMon = '' OR d.MaMon = @maMon)";

            return DataProvider.Instance.ExecuteQuery(sql, new object[] { maLop, maMon });
        }

        public DataTable GetDiemSinhVienCuThe(string maSV, string maMon)
        {
            string sql = "SELECT TOP 1 * FROM Diem WITH(NOLOCK) WHERE MaSV = @MaSV AND MaMon = @MaMon";
            return DataProvider.Instance.ExecuteQuery(sql, new object[] { maSV, maMon });
        }

        public bool LuuDiem(Diem diem)
        {
            double tk = (diem.DiemChuyenCan * 0.1) + (diem.DiemGK * 0.3) + (diem.DiemCK * 0.6);

            string query = @"
                MERGE Diem AS target
                USING (SELECT @MaSV AS MaSV, @MaMon AS MaMon) AS source
                ON target.MaSV = source.MaSV AND target.MaMon = source.MaMon
                WHEN MATCHED THEN 
                    UPDATE SET DiemChuyenCan = @cc, DiemGK = @gk, DiemCK = @ck
                WHEN NOT MATCHED THEN 
                    INSERT (MaSV, MaMon, DiemChuyenCan, DiemGK, DiemCK) 
                    VALUES (@MaSV, @MaMon, @cc, @gk, @ck);";

            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] {
                diem.MaSV, diem.MaMon, diem.DiemChuyenCan, diem.DiemGK, diem.DiemCK
            });

            if (result > 0)
            {
                DataProvider.Instance.WriteLog("Upsert Điểm", $"Mã SV: {diem.MaSV}, Môn: {diem.MaMon}, Điểm TK: {Math.Round(tk, 2)}");
                return true;
            }
            return false;
        }

        public bool XoaDiem(string maSV, string maMon)
        {
            string sql = "DELETE FROM Diem WHERE MaSV = @MaSV AND MaMon = @MaMon";
            int result = DataProvider.Instance.ExecuteNonQuery(sql, new object[] { maSV, maMon });

            if (result > 0)
            {
                DataProvider.Instance.WriteLog("Xóa điểm", $"Mã SV: {maSV}, Mã Môn: {maMon}");
                return true;
            }
            return false;
        }
    }
}