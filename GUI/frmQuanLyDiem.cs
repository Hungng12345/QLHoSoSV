using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;
using ClosedXML.Excel;

namespace GUI
{
    public partial class frmQuanLyDiem : Form
    {
        private readonly DiemBUS diemBus = new DiemBUS();
        private readonly MonHocBUS monBus = new MonHocBUS();
        private readonly LopHocBUS lopBus = new LopHocBUS();

        private bool isInit = true;
        private readonly Timer typingTimer = new Timer { Interval = 500 };

        public frmQuanLyDiem()
        {
            InitializeComponent();
            typingTimer.Tick += (s, e) => { typingTimer.Stop(); if (!isInit) CheckAndLoadScore(); TinhToanDiem(); };

            numCC.ValueChanged += (s, e) => TinhToanDiem();
            numGK.ValueChanged += (s, e) => TinhToanDiem();
            numCK.ValueChanged += (s, e) => TinhToanDiem();
            txtMaSV.TextChanged += (s, e) => { typingTimer.Stop(); typingTimer.Start(); };
            cbxMonHoc.SelectedIndexChanged += (s, e) => { if (!isInit) CheckAndLoadScore(); TinhToanDiem(); };
        }

        private void frmQuanLyDiem_Load(object sender, EventArgs e)
        {
            LoadComboBoxMonHoc();
            LoadBoLocBaoCao();
            LoadBangDiem();

            // 🛡️ PHÂN QUYỀN BẢO MẬT CHIỀU SÂU (RBAC)
            if ((LuuTrangThai.QuyenHan?.Trim().ToLower() ?? "") == "user")
            {
                btnLuuDiem.Enabled = btnXoaDiem.Enabled = cbxMonHoc.Enabled = numCC.Enabled = numGK.Enabled = numCK.Enabled = false;
                btnLuuDiem.BackColor = btnXoaDiem.BackColor = Color.LightGray;
                txtMaSV.ReadOnly = true;
                this.Text += " - [CHỈ DÀNH CHO XEM VÀ XUẤT BÁO CÁO]";
            }

            ResetLabels();
            isInit = false;
        }

        // ⌨️ UX PRO & TÍNH ĐIỂM
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                if (txtMaSV.Focused) { cbxMonHoc.Focus(); return true; }
                if (cbxMonHoc.Focused) { numCC.Focus(); return true; }
                if (numCC.Focused) { numGK.Focus(); return true; }
                if (numGK.Focused) { numCK.Focus(); return true; }
                if (numCK.Focused && btnLuuDiem.Enabled) { btnLuuDiem.PerformClick(); return true; }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void CheckAndLoadScore()
        {
            if (txtMaSV.Text.Trim().Length < 2 || cbxMonHoc.SelectedValue == null) return;
            DataTable dt = diemBus.GetDiemSinhVienCuThe(txtMaSV.Text.Trim(), cbxMonHoc.SelectedValue.ToString());

            isInit = true;
            numCC.Value = dt?.Rows.Count > 0 ? Convert.ToDecimal(dt.Rows[0]["DiemChuyenCan"]) : 0;
            numGK.Value = dt?.Rows.Count > 0 ? Convert.ToDecimal(dt.Rows[0]["DiemGK"]) : 0;
            numCK.Value = dt?.Rows.Count > 0 ? Convert.ToDecimal(dt.Rows[0]["DiemCK"]) : 0;
            isInit = false;
        }

        private void TinhToanDiem()
        {
            if (isInit) return;
            if (string.IsNullOrWhiteSpace(txtMaSV.Text)) { ResetLabels(); return; }

            double diemTK = (double)numCC.Value * 0.1 + (double)numGK.Value * 0.3 + (double)numCK.Value * 0.6;
            lblDiemTongKet.Text = Math.Round(diemTK, 2).ToString("0.00");

            (lblXepLoai.Text, lblXepLoai.ForeColor) = diemTK >= 8.5 ? ("Giỏi (A)", Color.DarkGreen) :
                                                      diemTK >= 7.0 ? ("Khá (B)", Color.DarkBlue) :
                                                      diemTK >= 5.5 ? ("Trung bình (C)", Color.DarkOrange) :
                                                      diemTK >= 4.0 ? ("Yếu (D)", Color.SaddleBrown) :
                                                                      ("Kém (F) - Rớt", Color.Red);
        }

        private void ResetLabels() { lblDiemTongKet.Text = "---"; lblXepLoai.Text = "Chờ nhập liệu..."; lblXepLoai.ForeColor = Color.Gray; }

        private void ClearFields()
        {
            isInit = true;
            if (!txtMaSV.ReadOnly) { txtMaSV.Clear(); txtMaSV.Focus(); }
            if (cbxMonHoc.Enabled) cbxMonHoc.SelectedIndex = -1;
            numCC.Value = numGK.Value = numCK.Value = 0;
            ResetLabels();
            isInit = false;
        }

        // 🚀 QUẢN LÝ (THÊM/SỬA/XÓA)
        private void btnLuuDiem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text) || cbxMonHoc.SelectedValue == null) return;

            if (MessageBox.Show("Xác nhận lưu/cập nhật điểm số cho sinh viên này?", "Xác thực bảo mật", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // ==========================================
                // 🛡️ BẬT KHIÊN 2FA (Lưu/Sửa Điểm)
                // ==========================================
                string otpCode = BUS.OTPService.GenerateOTP();
                string emailNhan = "nguyenthungxz@gmail.com";
                if (BUS.OTPService.SendEmailOTP(emailNhan, otpCode, out string errorMsg))
                {
                    using (frmXacThucOTP fOTP = new frmXacThucOTP(otpCode))
                    {
                        fOTP.ShowDialog();
                        if (!fOTP.IsAuthenticated) return;
                    }
                }
                else { MessageBox.Show("Lỗi gửi OTP: " + errorMsg); return; }
                // ==========================================

                Diem d = new Diem { MaSV = txtMaSV.Text.Trim(), MaMon = cbxMonHoc.SelectedValue.ToString(), DiemChuyenCan = (double)numCC.Value, DiemGK = (double)numGK.Value, DiemCK = (double)numCK.Value };
                if (diemBus.LuuDiem(d, out string msg)) { LoadBangDiem(); ClearFields(); MessageBox.Show(msg, "Thành công"); }
                else MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaDiem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text) || cbxMonHoc.SelectedValue == null) return;
            if (MessageBox.Show($"CẢNH BÁO: Bạn đang thực hiện xóa điểm của sinh viên {txtMaSV.Text}. Tiếp tục?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                // ==========================================
                // 🛡️ BẬT KHIÊN 2FA (Xóa Điểm)
                // ==========================================
                string otpCode = BUS.OTPService.GenerateOTP();
                string emailNhan = "nguyenthungxz@gmail.com";
                if (BUS.OTPService.SendEmailOTP(emailNhan, otpCode, out string errorMsg))
                {
                    using (frmXacThucOTP fOTP = new frmXacThucOTP(otpCode))
                    {
                        fOTP.ShowDialog();
                        if (!fOTP.IsAuthenticated) return;
                    }
                }
                else { MessageBox.Show("Lỗi gửi OTP: " + errorMsg); return; }
                // ==========================================

                if (diemBus.XoaDiem(txtMaSV.Text.Trim(), cbxMonHoc.SelectedValue.ToString(), out string msg)) { LoadBangDiem(); ClearFields(); MessageBox.Show(msg, "Đã xóa"); }
                else MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHienTatCa_Click(object sender, EventArgs e) { LoadBangDiem(); ClearFields(); }
        private void btnLocBaoCao_Click(object sender, EventArgs e) => dgvDiem.DataSource = diemBus.GetBaoCaoDiem(cboLocLop.SelectedValue?.ToString() ?? "", cboLocMon.SelectedValue?.ToString() ?? "");

        // 📊 TRÍCH XUẤT & NẠP DỮ LIỆU
        private void BindComboAll(ComboBox cbo, DataTable dt, string display, string value, string allText)
        {
            if (dt == null) return;
            DataRow r = dt.NewRow(); r[value] = ""; r[display] = allText;
            dt.Rows.InsertAt(r, 0);
            cbo.DataSource = dt; cbo.DisplayMember = display; cbo.ValueMember = value; cbo.SelectedIndex = 0;
        }

        private void LoadComboBoxMonHoc() { cbxMonHoc.DataSource = monBus.GetAllMon(); cbxMonHoc.DisplayMember = "TenMon"; cbxMonHoc.ValueMember = "MaMon"; cbxMonHoc.SelectedIndex = -1; }
        private void LoadBoLocBaoCao() { BindComboAll(cboLocLop, lopBus.GetAllLop(), "TenLop", "MaLop", "--- Tất cả Lớp ---"); BindComboAll(cboLocMon, monBus.GetAllMon(), "TenMon", "MaMon", "--- Tất cả Môn ---"); }

        private void LoadBangDiem()
        {
            dgvDiem.DataSource = diemBus.GetDanhSachDiem();
            string[] cols = { "MaSV", "TenSV", "TenMon", "DiemTK" }, heads = { "Mã SV", "Họ Tên", "Môn Học", "Tổng Kết" };
            for (int i = 0; i < cols.Length; i++) if (dgvDiem.Columns.Contains(cols[i])) dgvDiem.Columns[cols[i]].HeaderText = heads[i];
        }

        private void dgvDiem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            isInit = true;
            DataGridViewRow r = dgvDiem.Rows[e.RowIndex];

            string GetCell(string c1, string c2) => dgvDiem.Columns.Contains(c1) ? r.Cells[c1].Value?.ToString() : (dgvDiem.Columns.Contains(c2) ? r.Cells[c2].Value?.ToString() : "0");

            if (!txtMaSV.ReadOnly) txtMaSV.Text = GetCell("MaSV", "Mã SV");
            string tenMon = GetCell("TenMon", "Môn Học");
            if (!string.IsNullOrEmpty(tenMon) && cbxMonHoc.Enabled) cbxMonHoc.Text = tenMon;

            decimal.TryParse(GetCell("DiemChuyenCan", "Chuyên Cần (10%)"), out decimal cc); numCC.Value = cc;
            decimal.TryParse(GetCell("DiemGK", "Giữa Kỳ (30%)"), out decimal gk); numGK.Value = gk;
            decimal.TryParse(GetCell("DiemCK", "Cuối Kỳ (60%)"), out decimal ck); numCK.Value = ck;

            isInit = false;
            TinhToanDiem();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (!(dgvDiem.DataSource is DataTable dt) || dt.Rows.Count == 0) { MessageBox.Show("Không có dữ liệu để xuất!", "Cảnh báo"); return; }

            if (MessageBox.Show("Dữ liệu điểm số là thông tin nhạy cảm. Bạn có chắc chắn muốn trích xuất báo cáo?", "Cảnh báo rò rỉ dữ liệu (DLP)", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                // ==========================================
                // 🛡️ BẬT KHIÊN 2FA (Xuất Excel)
                // ==========================================
                string otpCode = BUS.OTPService.GenerateOTP();
                string emailNhan = "nguyenthungxz@gmail.com";
                if (BUS.OTPService.SendEmailOTP(emailNhan, otpCode, out string errorMsg))
                {
                    using (frmXacThucOTP fOTP = new frmXacThucOTP(otpCode))
                    {
                        fOTP.ShowDialog();
                        if (!fOTP.IsAuthenticated) return;
                    }
                }
                else { MessageBox.Show("Lỗi gửi OTP: " + errorMsg); return; }
                // ==========================================

                using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = $"BaoCaoDiem_{DateTime.Now:yyyyMMdd_HHmm}.xlsx" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        using (var wb = new XLWorkbook())
                        {
                            var ws = wb.Worksheets.Add("Bảng Điểm");
                            ws.Cell("A1").Value = "BÁO CÁO KẾT QUẢ HỌC TẬP SINH VIÊN";
                            ws.Range("A1:I1").Merge().Style.Font.SetBold().Font.FontColor = XLColor.DarkBlue;
                            ws.Cell("A2").Value = $"Ngày xuất báo cáo: {DateTime.Now:dd/MM/yyyy HH:mm}";
                            ws.Range("A2:I2").Merge().Style.Font.SetItalic();
                            ws.Cell(4, 1).InsertTable(dt).Theme = XLTableTheme.TableStyleMedium9;
                            ws.Columns().AdjustToContents();
                            wb.SaveAs(sfd.FileName);
                        }
                        MessageBox.Show("Xuất báo cáo an toàn thành công!", "Hệ thống SOC");
                    }
                }
            }
        }
    }
}