namespace DTO
{
    public class MonHoc
    {
        public string MaMon { get; set; }
        public string TenMon { get; set; }
        public string MaKhoa { get; set; }
        public int SoTinChi { get; set; }

        // 1. Constructor không tham số
        public MonHoc() { }

        // 2. Constructor đầy đủ tham số (Đã thêm soTinChi)
        public MonHoc(string maMon, string tenMon, string maKhoa, int soTinChi)
        {
            this.MaMon = maMon;
            this.TenMon = tenMon;
            this.MaKhoa = maKhoa;
            this.SoTinChi = soTinChi; 
        }
    }
}