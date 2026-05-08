namespace DTO
{
    public class Khoa
    {
        // Các thuộc tính ánh xạ 1-1 với bảng Khoa trong Database
        public string MaKhoa { get; set; }
        public string TenKhoa { get; set; }
        public string VanPhongKhoa { get; set; }
        public string SoDienThoaiKhoa { get; set; }

        // Constructor không tham số (Rất quan trọng để tránh lỗi khi làm việc với BindingSource)
        public Khoa() { }

        // Constructor đầy đủ tham số để sếp khởi tạo nhanh tại tầng GUI
        public Khoa(string maKhoa, string tenKhoa, string vanPhong, string sdt)
        {
            this.MaKhoa = maKhoa;
            this.TenKhoa = tenKhoa;
            this.VanPhongKhoa = vanPhong;
            this.SoDienThoaiKhoa = sdt;
        }
    }
}