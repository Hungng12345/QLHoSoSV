using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public partial class FrmSinhVien : Form
    {
        private readonly SinhVienBUS svBus = new SinhVienBUS();
        private readonly KhoaBUS khoaBus = new KhoaBUS();
        private readonly LopHocBUS lopBus = new LopHocBUS();
        private bool isLoaded = false;

        public FrmSinhVien() => InitializeComponent();

        private void FrmSinhVien_Load(object sender, EventArgs e)
        {
            LoadComboKhoa();
            LoadData();
            isLoaded = true;

            // 🛡️ BẢO MẬT CHIỀU SÂU (RBAC) - Ép xung
            if ((LuuTrangThai.QuyenHan?.Trim().ToLower() ?? "") == "user")
            {
                btnXoa.Enabled = false;
                btnXoa.BackColor = Color.LightGray;
            }
        }

        private void LoadData()
        {
            try
            {
                dgvSinhVien.DataSource = svBus.LoadSinhVien();
                if (dgvSinhVien.Columns.Contains("DiemRenLuyen")) dgvSinhVien.Columns["DiemRenLuyen"].Visible = false;

                // Gộp logic đổi tên cột siêu tốc
                string[] cols = { "MaSV", "TenSV", "NienKhoa", "TenLop", "TenKhoa" };
                string[] heads = { "Mã SV", "Họ và Tên", "Niên Khóa", "Lớp", "Khoa" };
                for (int i = 0; i < cols.Length; i++)
                    if (dgvSinhVien.Columns.Contains(cols[i])) dgvSinhVien.Columns[cols[i]].HeaderText = heads[i];

                dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvSinhVien.ReadOnly = true;
                dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                dgvSinhVien.ScrollBars = ScrollBars.Both;

                foreach (DataGridViewColumn col in dgvSinhVien.Columns)
                {
                    col.MinimumWidth = 100;
                    col.Width = 150;
                }

                if (dgvSinhVien.Columns.Contains("MaSV")) dgvSinhVien.Columns["MaSV"].Width = 80;
                if (dgvSinhVien.Columns.Contains("TenSV")) dgvSinhVien.Columns["TenSV"].Width = 180;
                if (dgvSinhVien.Columns.Contains("Email")) dgvSinhVien.Columns["Email"].Width = 200;
                if (dgvSinhVien.Columns.Contains("HoKhauThuongTru")) dgvSinhVien.Columns["HoKhauThuongTru"].Width = 250;
                if (dgvSinhVien.Columns.Contains("DiaChiTamTru")) dgvSinhVien.Columns["DiaChiTamTru"].Width = 250;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Security Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboKhoa()
        {
            cboKhoa.DisplayMember = "TenKhoa";
            cboKhoa.ValueMember = "MaKhoa";
            cboKhoa.DataSource = khoaBus.GetAllKhoa();
            cboKhoa.SelectedIndex = -1;
        }

        private void cboKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoaded || cboKhoa.SelectedIndex == -1 || cboKhoa.SelectedValue == null || cboKhoa.SelectedValue is DataRowView)
            {
                cboLop.DataSource = null;
                cboLop.Items.Clear();
                cboLop.Text = "";
                return;
            }

            DataTable dtLop = lopBus.GetLopByKhoa(cboKhoa.SelectedValue.ToString());
            cboLop.DisplayMember = "TenLop";
            cboLop.ValueMember = "MaLop";
            cboLop.DataSource = dtLop;

            if (dtLop?.Rows.Count > 0) cboLop.SelectedIndex = -1;
            else { cboLop.DataSource = null; cboLop.Text = "--- Khoa này chưa có lớp ---"; }
        }

        private SinhVien LayDuLieuTuForm()
        {
            double.TryParse(txtHocBong.Text.Trim(), out double hB);
            double.TryParse(txtCongNo.Text.Trim(), out double cN);

            return new SinhVien
            {
                MaSV = txtMaSV.Text.Trim(),
                TenSV = txtTenSV.Text.Trim(),
                NgaySinh = dtNgaySinh.Value,
                GioiTinh = rbNam.Checked ? "Nam" : "Nữ",
                CCCD = txtCCCD.Text.Trim(),
                NgayCap = dtNgayCap.Value,
                NoiCap = txtNoiCap.Text.Trim(),
                DanToc = txtDanToc.Text.Trim(),
                TonGiao = txtTonGiao.Text.Trim(),
                QueQuan = txtQueQuan.Text.Trim(),
                AnhChungMinh = txtAnh.Text.Trim(),
                SoDienThoai = txtSDT.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                HoKhauThuongTru = txtHoKhau.Text.Trim(),
                DiaChiTamTru = txtTamTru.Text.Trim(),
                HoTenNguoiThan = txtTenNguoiThan.Text.Trim(),
                NgheNghiepNguoiThan = txtNgheNghiepNT.Text.Trim(),
                SDTNguoiThan = txtSDTNT.Text.Trim(),
                MaKhoa = cboKhoa.SelectedValue?.ToString() ?? "",
                MaLop = cboLop.SelectedValue?.ToString() ?? "",
                ChuyenNganh = txtChuyenNganh.Text.Trim(),
                NienKhoa = txtNienKhoa.Text.Trim(),
                TrangThaiHocTap = txtTrangThai.Text.Trim(),
                DiemRenLuyen = 0,
                HocBong = hB,
                CongNo = cN,
                MaBHYT = txtBHYT.Text.Trim(),
                GhiChuSucKhoe = txtSucKhoe.Text.Trim(),
                HoatDongNgoaiKhoa = txtNgoaiKhoa.Text.Trim()
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (svBus.ThemSinhVien(LayDuLieuTuForm(), out string msg)) { MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information); LoadData(); btnLamMoi_Click(null, null); }
            else MessageBox.Show(msg, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận cập nhật thông tin hồ sơ này?", "Cảnh báo bảo mật", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                // ==========================================
                // 🛡️ BẬT KHIÊN 2FA TẠI ĐÂY (Bảo vệ nút SỬA)
                // ==========================================
                string otpCode = BUS.OTPService.GenerateOTP();
                string emailNhan = "nguyenthungxz@gmail.com";

                if (BUS.OTPService.SendEmailOTP(emailNhan, otpCode, out string errorMsg))
                {
                    using (frmXacThucOTP fOTP = new frmXacThucOTP(otpCode))
                    {
                        fOTP.ShowDialog();

                        if (!fOTP.IsAuthenticated)
                        {
                            MessageBox.Show("Xác thực 2FA thất bại. Đã chặn lệnh cập nhật!", "SOC Alert", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return; // Dừng, không cho sửa
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Không thể bắn Email OTP!\nChi tiết lỗi: " + errorMsg, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; // Dừng, không cho sửa
                }
                // ==========================================

                // 🚀 VƯỢT QUA 2FA THÀNH CÔNG -> GỌI XUỐNG BUS ĐỂ SỬA
                if (svBus.SuaSinhVien(LayDuLieuTuForm(), out string msg))
                {
                    MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    btnLamMoi_Click(null, null);
                }
                else MessageBox.Show(msg, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            if (string.IsNullOrEmpty(maSV)) { MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            if (MessageBox.Show($"Xác nhận xóa hồ sơ {maSV}?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // ==========================================
                // 🛡️ BẬT KHIÊN 2FA TẠI ĐÂY (Bảo vệ nút XÓA)
                // ==========================================
                string otpCode = BUS.OTPService.GenerateOTP();
                string emailNhan = "nguyenthungxz@gmail.com";

                if (BUS.OTPService.SendEmailOTP(emailNhan, otpCode, out string errorMsg))
                {
                    using (frmXacThucOTP fOTP = new frmXacThucOTP(otpCode))
                    {
                        fOTP.ShowDialog();

                        if (!fOTP.IsAuthenticated)
                        {
                            MessageBox.Show("Xác thực 2FA thất bại. Đã chặn lệnh xóa!", "SOC Alert", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return; // Dừng, không cho xóa
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Không thể bắn Email OTP!\nChi tiết lỗi: " + errorMsg, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; // Dừng, không cho xóa
                }
                // ==========================================

                // 🚀 NẾU VƯỢT QUA 2FA THÌ MỚI XUỐNG ĐÂY CHẠY LỆNH XÓA THẬT
                if (svBus.XoaSinhVien(maSV, out string msg))
                {
                    MessageBox.Show(msg, "Đã xóa an toàn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    btnLamMoi_Click(null, null);
                }
                else MessageBox.Show(msg, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e) => dgvSinhVien.DataSource = svBus.TimKiem(txtSearch.Text);
        private void txtSearch_TextChanged(object sender, EventArgs e) => dgvSinhVien.DataSource = svBus.TimKiem(txtSearch.Text);

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Dùng đệ quy qua Local Function cực kỳ tốc độ
            void ClearControls(Control.ControlCollection controls)
            {
                foreach (Control c in controls)
                {
                    if (c is TextBox txt) txt.Clear();
                    else if (c is ComboBox cbo) cbo.SelectedIndex = -1;
                    else if (c is DateTimePicker dtp) dtp.Value = DateTime.Now;
                    else if (c is RadioButton rb) rb.Checked = false;
                    else if (c is PictureBox pic) pic.Image = null;
                    else if (c.HasChildren) ClearControls(c.Controls);
                }
            }

            ClearControls(this.Controls);
            rbNam.Checked = true;
            txtMaSV.ReadOnly = false;
            txtMaSV.Focus();
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Image Files|*.jpg;*.jpeg;*.png", Title = "Chọn ảnh Sinh viên" })
            {
                if (ofd.ShowDialog() == DialogResult.OK) picAnh.ImageLocation = txtAnh.Text = ofd.FileName;
            }
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvSinhVien.Rows[e.RowIndex];

            txtMaSV.Text = r.Cells["MaSV"].Value?.ToString(); txtMaSV.ReadOnly = true;
            txtTenSV.Text = r.Cells["TenSV"].Value?.ToString();
            if (r.Cells["GioiTinh"].Value?.ToString() == "Nam") rbNam.Checked = true; else rbNu.Checked = true;
            if (r.Cells["NgaySinh"].Value != DBNull.Value) dtNgaySinh.Value = Convert.ToDateTime(r.Cells["NgaySinh"].Value);

            txtCCCD.Text = r.Cells["CCCD"].Value?.ToString();
            if (r.Cells["NgayCap"].Value != DBNull.Value) dtNgayCap.Value = Convert.ToDateTime(r.Cells["NgayCap"].Value);
            txtNoiCap.Text = r.Cells["NoiCap"].Value?.ToString(); txtDanToc.Text = r.Cells["DanToc"].Value?.ToString();
            txtTonGiao.Text = r.Cells["TonGiao"].Value?.ToString(); txtQueQuan.Text = r.Cells["QueQuan"].Value?.ToString();

            txtAnh.Text = r.Cells["AnhChungMinh"].Value?.ToString();
            try { picAnh.ImageLocation = string.IsNullOrEmpty(txtAnh.Text) ? null : txtAnh.Text; } catch { picAnh.Image = null; }

            if (r.Cells["MaKhoa"].Value != null)
            {
                cboKhoa.SelectedValue = r.Cells["MaKhoa"].Value.ToString();
                if (r.Cells["MaLop"].Value != null) cboLop.SelectedValue = r.Cells["MaLop"].Value.ToString();
            }

            txtChuyenNganh.Text = r.Cells["ChuyenNganh"].Value?.ToString(); txtNienKhoa.Text = r.Cells["NienKhoa"].Value?.ToString();
            txtTrangThai.Text = r.Cells["TrangThaiHocTap"].Value?.ToString(); txtSDT.Text = r.Cells["SoDienThoai"].Value?.ToString();
            txtEmail.Text = r.Cells["Email"].Value?.ToString(); txtHoKhau.Text = r.Cells["HoKhauThuongTru"].Value?.ToString();
            txtTamTru.Text = r.Cells["DiaChiTamTru"].Value?.ToString(); txtTenNguoiThan.Text = r.Cells["HoTenNguoiThan"].Value?.ToString();
            txtNgheNghiepNT.Text = r.Cells["NgheNghiepNguoiThan"].Value?.ToString(); txtSDTNT.Text = r.Cells["SDTNguoiThan"].Value?.ToString();
            txtHocBong.Text = r.Cells["HocBong"].Value?.ToString(); txtCongNo.Text = r.Cells["CongNo"].Value?.ToString();
            txtBHYT.Text = r.Cells["MaBHYT"].Value?.ToString(); txtSucKhoe.Text = r.Cells["GhiChuSucKhoe"].Value?.ToString();
            txtNgoaiKhoa.Text = r.Cells["HoatDongNgoaiKhoa"].Value?.ToString();
        }
    }
}