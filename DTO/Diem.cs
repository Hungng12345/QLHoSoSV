namespace DTO
{
    public class Diem
    {
        // Các trường dữ liệu khớp 100% với Database
        public string MaSV { get; set; }
        public string MaMon { get; set; }
        public double DiemChuyenCan { get; set; }
        public double DiemGK { get; set; }
        public double DiemCK { get; set; }

        // Constructor không tham số (Bắt buộc để tránh lỗi khi dùng một số thư viện)
        public Diem() { }

        // Constructor đầy đủ tham số để sếp khởi tạo nhanh ở tầng GUI
        public Diem(string maSV, string maMon, double cc, double gk, double ck)
        {
            this.MaSV = maSV;
            this.MaMon = maMon;
            this.DiemChuyenCan = cc;
            this.DiemGK = gk;
            this.DiemCK = ck;
        }

        public double DiemTongKet
        {
            get
            {
                return (DiemChuyenCan * 0.1) + (DiemGK * 0.3) + (DiemCK * 0.6);
            }
        }
    }
}