using System;
using System.Data;
using System.Windows.Forms;
using System.IO;
using BUS;
using ClosedXML.Excel;
// Chốt chặn an toàn: Ép kiểu DataTable về System.Data
using DataTable = System.Data.DataTable;

namespace GUI
{
    public partial class frmXuatDanhSachSV : Form
    {
        private SinhVienBUS svBus = new SinhVienBUS();
        private KhoaBUS khoaBus = new KhoaBUS();
        private LopHocBUS lopBus = new LopHocBUS();
        private bool isLoaded = false;

        public frmXuatDanhSachSV()
        {
            InitializeComponent();
        }

        private void frmXuatDanhSachSV_Load(object sender, EventArgs e)
        {
            LoadComboKhoa();
            LoadNienKhoa();
            isLoaded = true;

            // Vừa mở form là hiện sương sương toàn bộ SV 
            btnLoc_Click(null, null);
        }

        #region 🗂️ NẠP DỮ LIỆU BỘ LỌC
        private void LoadComboKhoa()
        {
            DataTable dt = khoaBus.GetAllKhoa();

            DataRow row = dt.NewRow();
            row["MaKhoa"] = "";
            row["TenKhoa"] = "--- Tất cả các Khoa ---";
            dt.Rows.InsertAt(row, 0);

            cboKhoa.DataSource = dt;
            cboKhoa.DisplayMember = "TenKhoa";
            cboKhoa.ValueMember = "MaKhoa";
            cboKhoa.SelectedIndex = 0;
        }

        private void cboKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoaded || cboKhoa.SelectedValue == null || cboKhoa.SelectedValue is DataRowView) return;

            string maKhoa = cboKhoa.SelectedValue.ToString();
            DataTable dtLop = lopBus.GetLopByKhoa(maKhoa);

            DataRow row = dtLop.NewRow();
            row["MaLop"] = "";
            row["TenLop"] = "--- Tất cả các Lớp ---";
            dtLop.Rows.InsertAt(row, 0);

            cboLop.DataSource = dtLop;
            cboLop.DisplayMember = "TenLop";
            cboLop.ValueMember = "MaLop";
            cboLop.SelectedIndex = 0;
        }

        private void LoadNienKhoa()
        {
            cboNienKhoa.Items.Clear();
            cboNienKhoa.Items.Add("--- Tất cả các Khóa ---");
            cboNienKhoa.Items.Add("2022-2026");
            cboNienKhoa.Items.Add("2023-2027");
            cboNienKhoa.Items.Add("2024-2028");
            cboNienKhoa.SelectedIndex = 0;
        }
        #endregion

        #region 🚀 CHỨC NĂNG CHÍNH (LỌC & XUẤT EXCEL)
        private void btnLoc_Click(object sender, EventArgs e)
        {
            try
            {
                string maKhoa = cboKhoa.SelectedValue?.ToString() ?? "";
                string maLop = cboLop.SelectedValue?.ToString() ?? "";
                string nienKhoa = cboNienKhoa.SelectedIndex == 0 ? "" : cboNienKhoa.Text;

                DataTable dt = svBus.GetDanhSachXuat(maKhoa, maLop, nienKhoa);

                // 1. PHONG TỎA CHẾ ĐỘ TỰ ĐỘNG (Để mình tự quyết độ rộng)
                dgvDanhSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                dgvDanhSach.ScrollBars = ScrollBars.Both; // Ép hiện cả 2 thanh cuộn
                dgvDanhSach.DataSource = dt;

                if (dgvDanhSach.Columns.Count > 0)
                {
                    // 2. ĐẶT HEADER FULL KHÔNG CẮT BỚT
                    if (dgvDanhSach.Columns["MaSV"] != null) dgvDanhSach.Columns["MaSV"].HeaderText = "Mã SV";
                    if (dgvDanhSach.Columns["TenSV"] != null) dgvDanhSach.Columns["TenSV"].HeaderText = "Họ Và Tên";
                    if (dgvDanhSach.Columns["NgaySinh"] != null) dgvDanhSach.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
                    if (dgvDanhSach.Columns["GioiTinh"] != null) dgvDanhSach.Columns["GioiTinh"].HeaderText = "Giới Tính";
                    if (dgvDanhSach.Columns["CCCD"] != null) dgvDanhSach.Columns["CCCD"].HeaderText = "Số CCCD";
                    if (dgvDanhSach.Columns["SoDienThoai"] != null) dgvDanhSach.Columns["SoDienThoai"].HeaderText = "Số Điện Thoại";
                    if (dgvDanhSach.Columns["Email"] != null) dgvDanhSach.Columns["Email"].HeaderText = "Địa chỉ Email";
                    if (dgvDanhSach.Columns["QueQuan"] != null) dgvDanhSach.Columns["QueQuan"].HeaderText = "Quê Quán";
                    if (dgvDanhSach.Columns["DiaChiTamTru"] != null) dgvDanhSach.Columns["DiaChiTamTru"].HeaderText = "Địa Chỉ Tạm Trú";
                    if (dgvDanhSach.Columns["TenLop"] != null) dgvDanhSach.Columns["TenLop"].HeaderText = "Lớp";
                    if (dgvDanhSach.Columns["TenKhoa"] != null) dgvDanhSach.Columns["TenKhoa"].HeaderText = "Khoa";
                    if (dgvDanhSach.Columns["ChuyenNganh"] != null) dgvDanhSach.Columns["ChuyenNganh"].HeaderText = "Chuyên Ngành";
                    if (dgvDanhSach.Columns["NienKhoa"] != null) dgvDanhSach.Columns["NienKhoa"].HeaderText = "Khóa Học";
                    if (dgvDanhSach.Columns["TrangThaiHocTap"] != null) dgvDanhSach.Columns["TrangThaiHocTap"].HeaderText = "Trạng Thái";
                    if (dgvDanhSach.Columns["HoTenNguoiThan"] != null) dgvDanhSach.Columns["HoTenNguoiThan"].HeaderText = "Người Thân";
                    if (dgvDanhSach.Columns["SDTNguoiThan"] != null) dgvDanhSach.Columns["SDTNguoiThan"].HeaderText = "SĐT Người Thân";
                    if (dgvDanhSach.Columns["DiemRenLuyen"] != null) dgvDanhSach.Columns["DiemRenLuyen"].HeaderText = "Điểm RL";
                    if (dgvDanhSach.Columns["HocBong"] != null) dgvDanhSach.Columns["HocBong"].HeaderText = "Học Bổng";
                    if (dgvDanhSach.Columns["CongNo"] != null) dgvDanhSach.Columns["CongNo"].HeaderText = "Công Nợ";
                    if (dgvDanhSach.Columns["MaBHYT"] != null) dgvDanhSach.Columns["MaBHYT"].HeaderText = "Mã BHYT";
                    if (dgvDanhSach.Columns["GhiChuSucKhoe"] != null) dgvDanhSach.Columns["GhiChuSucKhoe"].HeaderText = "Sức Khỏe";

                    // 3. CHIÊU CUỐI: ÉP ĐỘ RỘNG CỨNG ĐỂ TRÀN MÀN HÌNH
                    foreach (DataGridViewColumn col in dgvDanhSach.Columns)
                    {
                        col.Width = 130; // Mỗi cột rộng ít nhất 130px
                    }

                    // Một số cột cần rộng hơn để xem cho rõ
                    if (dgvDanhSach.Columns["TenSV"] != null) dgvDanhSach.Columns["TenSV"].Width = 180;
                    if (dgvDanhSach.Columns["Email"] != null) dgvDanhSach.Columns["Email"].Width = 200;
                    if (dgvDanhSach.Columns["QueQuan"] != null) dgvDanhSach.Columns["QueQuan"].Width = 250;
                    if (dgvDanhSach.Columns["DiaChiTamTru"] != null) dgvDanhSach.Columns["DiaChiTamTru"].Width = 250;
                }

                dgvDanhSach.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy dữ liệu: " + ex.Message, "Cảnh báo");
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = (DataTable)dgvDanhSach.DataSource;
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Chưa có dữ liệu trên bảng thì xuất gì sếp ơi!", "Nhắc nhở");
                    return;
                }

                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "Excel Workbook|*.xlsx",
                    FileName = $"DanhSachSinhVien_ChuanHanhChinh_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var ws = workbook.Worksheets.Add("Danh sách Sinh viên");

                        // 1. ⚙️ CÀI ĐẶT FONT CHUẨN HÀNH CHÍNH QUỐC GIA
                        ws.Style.Font.FontName = "Times New Roman";
                        ws.Style.Font.FontSize = 13; // Chuẩn size văn bản

                        // Tính toán tổng số cột để dàn trang cho cân
                        int totalCols = dt.Columns.Count + 1; // +1 cho cột STT
                        if (totalCols < 8) totalCols = 8; // Ép độ rộng tối thiểu để Header không bị dồn

                        // =========================================================
                        // 2. 🏛️ PHẦN HEADER THEO NGHỊ ĐỊNH 30/2020/NĐ-CP
                        // =========================================================

                        // --- GÓC TRÁI: CƠ QUAN CHỦ QUẢN & ĐƠN VỊ ---
                        ws.Range("A1:C1").Merge().Value = "UBND THÀNH PHỐ HẢI PHÒNG";
                        ws.Range("A1:C1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        ws.Range("A1:C1").Style.Font.FontSize = 12;

                        ws.Range("A2:C2").Merge().Value = "TRƯỜNG ĐẠI HỌC HẢI PHÒNG";
                        ws.Range("A2:C2").Style.Font.Bold = true;
                        ws.Range("A2:C2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Range("A3:C3").Merge().Value = "KHOA CÔNG NGHỆ THÔNG TIN";
                        ws.Range("A3:C3").Style.Font.Bold = true;
                        ws.Range("A3:C3").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        ws.Range("A3:C3").Style.Border.BottomBorder = XLBorderStyleValues.Medium; // Gạch chân tên cơ quan

                        // --- GÓC PHẢI: QUỐC HIỆU & TIÊU NGỮ ---
                        int rightStartCol = totalCols - 4;
                        int rightEndCol = totalCols;

                        ws.Range(1, rightStartCol, 1, rightEndCol).Merge().Value = "CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM";
                        ws.Range(1, rightStartCol, 1, rightEndCol).Style.Font.Bold = true;
                        ws.Range(1, rightStartCol, 1, rightEndCol).Style.Font.FontSize = 12;
                        ws.Range(1, rightStartCol, 1, rightEndCol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Range(2, rightStartCol, 2, rightEndCol).Merge().Value = "Độc lập - Tự do - Hạnh phúc";
                        ws.Range(2, rightStartCol, 2, rightEndCol).Style.Font.Bold = true;
                        ws.Range(2, rightStartCol, 2, rightEndCol).Style.Font.FontSize = 13;
                        ws.Range(2, rightStartCol, 2, rightEndCol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        ws.Range(2, rightStartCol, 2, rightEndCol).Style.Border.BottomBorder = XLBorderStyleValues.Medium; // Gạch chân tiêu ngữ

                        // Ngày tháng năm
                        ws.Range(3, rightStartCol, 3, rightEndCol).Merge().Value = $"Hải Phòng, ngày {DateTime.Now.Day:00} tháng {DateTime.Now.Month:00} năm {DateTime.Now.Year}";
                        ws.Range(3, rightStartCol, 3, rightEndCol).Style.Font.Italic = true;
                        ws.Range(3, rightStartCol, 3, rightEndCol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;


                        // =========================================================
                        // 3. 📜 TÊN VĂN BẢN (TIÊU ĐỀ BÁO CÁO)
                        // =========================================================
                        ws.Range(5, 1, 5, totalCols).Merge().Value = "DANH SÁCH TRÍCH NGANG HỒ SƠ SINH VIÊN";
                        ws.Range(5, 1, 5, totalCols).Style.Font.Bold = true;
                        ws.Range(5, 1, 5, totalCols).Style.Font.FontSize = 14;
                        ws.Range(5, 1, 5, totalCols).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Range(6, 1, 6, totalCols).Merge().Value = "(Kèm theo Báo cáo học phần Môi trường Lập trình Trực quan)";
                        ws.Range(6, 1, 6, totalCols).Style.Font.Italic = true;
                        ws.Range(6, 1, 6, totalCols).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;


                        // =========================================================
                        // 4. 🗂️ ĐỔ DỮ LIỆU & BẢNG BIỂU
                        // =========================================================
                        int currentRow = 8; // Bắt đầu kẻ bảng từ dòng số 8

                        // Header bảng
                        ws.Cell(currentRow, 1).Value = "STT";
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            ws.Cell(currentRow, i + 2).Value = dgvDanhSach.Columns[dt.Columns[i].ColumnName].HeaderText;
                        }

                        // Format Header bảng
                        var headerRange = ws.Range(currentRow, 1, currentRow, totalCols);
                        headerRange.Style.Font.Bold = true;
                        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        headerRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

                        // Đổ Data
                        currentRow++;
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            ws.Cell(currentRow + i, 1).Value = i + 1; // STT
                            for (int j = 0; j < dt.Columns.Count; j++)
                            {
                                ws.Cell(currentRow + i, j + 2).Value = dt.Rows[i][j].ToString();
                            }
                        }

                        // 📏 Kẻ khung (Border) cho toàn bộ bảng
                        int lastRow = currentRow + dt.Rows.Count - 1;
                        var dataRange = ws.Range(8, 1, lastRow, totalCols);
                        dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                        // Căn giữa riêng cột STT
                        ws.Range(9, 1, lastRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        ws.Columns().AdjustToContents(); // Tự giãn cột


                        // =========================================================
                        // 5. ✍️ KHU VỰC CHỮ KÝ 2 BÊN (CHUẨN HÀNH CHÍNH)
                        // =========================================================
                        int signRow = lastRow + 2;

                        // Bên Trái: Người lập bảng
                        ws.Range(signRow, 2, signRow, 3).Merge().Value = "NGƯỜI LẬP BẢNG";
                        ws.Range(signRow, 2, signRow, 3).Style.Font.Bold = true;
                        ws.Range(signRow, 2, signRow, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Range(signRow + 1, 2, signRow + 1, 3).Merge().Value = "(Ký, ghi rõ họ tên)";
                        ws.Range(signRow + 1, 2, signRow + 1, 3).Style.Font.Italic = true;
                        ws.Range(signRow + 1, 2, signRow + 1, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Range(signRow + 5, 2, signRow + 5, 3).Merge().Value = "Nguyễn Thành Hưng";
                        ws.Range(signRow + 5, 2, signRow + 5, 3).Style.Font.Bold = true;
                        ws.Range(signRow + 5, 2, signRow + 5, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        // Bên Phải: Trưởng đơn vị
                        ws.Range(signRow, rightStartCol, signRow, rightEndCol).Merge().Value = "TRƯỞNG KHOA";
                        ws.Range(signRow, rightStartCol, signRow, rightEndCol).Style.Font.Bold = true;
                        ws.Range(signRow, rightStartCol, signRow, rightEndCol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Range(signRow + 1, rightStartCol, signRow + 1, rightEndCol).Merge().Value = "(Ký, đóng dấu, ghi rõ họ tên)";
                        ws.Range(signRow + 1, rightStartCol, signRow + 1, rightEndCol).Style.Font.Italic = true;
                        ws.Range(signRow + 1, rightStartCol, signRow + 1, rightEndCol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        // =========================================================
                        // 6. LƯU FILE
                        // =========================================================
                        workbook.SaveAs(sfd.FileName);
                        MessageBox.Show("Xuất danh sách chuẩn văn bản hành chính Việt Nam thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất file: " + ex.Message, "Lỗi System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion
    }
}