namespace DTO
{
    public class LopHoc
    {
        // Các thuộc tính ánh xạ 1-1 với bảng LopHoc trong SQL Server
        public string MaLop { get; set; }
        public string TenLop { get; set; }
        public string MaKhoa { get; set; }

        // 1. Constructor không tham số (Bắt buộc phải có để tránh lỗi Binding dữ liệu)
        public LopHoc() { }

        // 2. Constructor đầy đủ tham số
        public LopHoc(string maLop, string tenLop, string maKhoa)
        {
            this.MaLop = maLop;
            this.TenLop = tenLop;
            this.MaKhoa = maKhoa;
        }
    }
}