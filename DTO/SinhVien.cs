using System;

namespace DTO
{
    public class SinhVien
    {
        // ==========================================
        // NHÓM 1: THÔNG TIN CÁ NHÂN CƠ BẢN
        // ==========================================
        public string MaSV { get; set; }
        public string TenSV { get; set; }
        public DateTime? NgaySinh { get; set; } // Dùng ? để tránh lỗi nếu DB để Null
        public string GioiTinh { get; set; }
        public string CCCD { get; set; }
        public DateTime? NgayCap { get; set; }
        public string NoiCap { get; set; }
        public string DanToc { get; set; }
        public string TonGiao { get; set; }
        public string QueQuan { get; set; }
        public string AnhChungMinh { get; set; }

        // ==========================================
        // NHÓM 2: THÔNG TIN LIÊN HỆ & NHÂN THÂN
        // ==========================================
        public string HoKhauThuongTru { get; set; }
        public string DiaChiTamTru { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string HoTenNguoiThan { get; set; }
        public string NgheNghiepNguoiThan { get; set; }
        public string SDTNguoiThan { get; set; }

        // ==========================================
        // NHÓM 3: THÔNG TIN QUÁ TRÌNH HỌC TẬP
        // ==========================================
        public string MaLop { get; set; }
        public string MaKhoa { get; set; } // Đã khớp với Foreign Key
        public string ChuyenNganh { get; set; }
        public string NienKhoa { get; set; } // Để lọc danh sách 2022-2026 cực chuẩn
        public string TrangThaiHocTap { get; set; }
        public double DiemRenLuyen { get; set; }

        // ==========================================
        // NHÓM 4: THÔNG TIN TÀI CHÍNH
        // ==========================================
        public double HocBong { get; set; }
        public double CongNo { get; set; }

        // ==========================================
        // NHÓM 5: Y TẾ & HOẠT ĐỘNG NGOẠI KHÓA
        // ==========================================
        public string MaBHYT { get; set; }
        public string GhiChuSucKhoe { get; set; }
        public string HoatDongNgoaiKhoa { get; set; }

        // --- CONSTRUCTOR MẶC ĐỊNH (Bắt buộc phải có) ---
        public SinhVien()
        {
            // Khởi tạo các giá trị mặc định để tránh lỗi NullReference
            this.NgaySinh = DateTime.Now;
            this.NgayCap = DateTime.Now;
            this.DiemRenLuyen = 0;
            this.TrangThaiHocTap = "Đang học";
        }
    }
}