using System;
using System.Data;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public partial class frmMonHoc : Form
    {
        private readonly MonHocBUS monBus = new MonHocBUS();
        private readonly KhoaBUS khoaBus = new KhoaBUS();
        private bool isNew = true;

        public frmMonHoc()
        {
            InitializeComponent();
        }

        private void frmMonHoc_Load(object sender, EventArgs e)
        {
            LoadComboKhoa();
            LoadDanhSach();
            SetControlState(false);
        }

        private void LoadComboKhoa()
        {
            DataTable dtKhoa = khoaBus.GetAllKhoa();
            if (dtKhoa != null && dtKhoa.Rows.Count > 0)
            {
                cboKhoa.DataSource = dtKhoa;
                cboKhoa.DisplayMember = "TenKhoa";
                cboKhoa.ValueMember = "MaKhoa";
            }
        }

        private void LoadDanhSach()
        {
            dgvMonHoc.DataSource = monBus.GetAllMon();
            if (dgvMonHoc.Columns.Count > 0)
            {
                dgvMonHoc.Columns["MaMon"].HeaderText = "Mã Môn Học";
                dgvMonHoc.Columns["TenMon"].HeaderText = "Tên Môn Học";
                dgvMonHoc.Columns["SoTinChi"].HeaderText = "Số Tín Chỉ";
                dgvMonHoc.Columns["TenKhoa"].HeaderText = "Trực Thuộc Khoa";

                if (dgvMonHoc.Columns.Contains("MaKhoa")) dgvMonHoc.Columns["MaKhoa"].Visible = false;
                dgvMonHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void SetControlState(bool isEditing)
        {
            txtMaMon.Enabled = isEditing && isNew;
            txtTenMon.Enabled = numTinChi.Enabled = cboKhoa.Enabled = isEditing;
            btnLuu.Enabled = btnHuy.Enabled = isEditing;

            btnThem.Enabled = !isEditing;
            btnSua.Enabled = btnXoa.Enabled = (!isEditing && dgvMonHoc.Rows.Count > 0);
        }

        private void ResetFields()
        {
            txtMaMon.Clear(); txtTenMon.Clear();
            numTinChi.Value = 3;
            if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;
        }

        private void dgvMonHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvMonHoc.Rows[e.RowIndex];
            txtMaMon.Text = row.Cells["MaMon"].Value?.ToString();
            txtTenMon.Text = row.Cells["TenMon"].Value?.ToString();
            numTinChi.Value = Convert.ToDecimal(row.Cells["SoTinChi"].Value ?? 3);
            cboKhoa.SelectedValue = row.Cells["MaKhoa"].Value?.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isNew = true;
            ResetFields();
            SetControlState(true);
            txtMaMon.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaMon.Text))
            {
                MessageBox.Show("Chưa chọn môn học!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            isNew = false;
            SetControlState(true);
            txtTenMon.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaMon.Text)) return;

            if (MessageBox.Show($"Xác nhận xóa môn {txtTenMon.Text}?", "SOC Alert", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                // ==========================================
                // 🛡️ BẬT KHIÊN 2FA TẠI ĐÂY (Xóa Môn Học)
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
                            MessageBox.Show("Xác thực thất bại! Đã chặn thao tác xóa môn học.", "Security", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Lỗi bắn OTP: " + errorMsg, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                // ==========================================

                if (monBus.XoaMon(txtMaMon.Text, out string msg))
                {
                    LoadDanhSach();
                    ResetFields();
                    MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else MessageBox.Show(msg, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaMon.Text) || string.IsNullOrWhiteSpace(txtTenMon.Text) || cboKhoa.SelectedValue == null)
            {
                MessageBox.Show("Thiếu thông tin hoặc chưa chọn Khoa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Nếu là hành động Sửa (Cập nhật môn học cũ) -> Yêu cầu 2FA
            if (!isNew)
            {
                if (MessageBox.Show("Xác nhận lưu thay đổi thông tin môn học?", "Xác nhận bảo mật", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // ==========================================
                    // 🛡️ BẬT KHIÊN 2FA TẠI ĐÂY (Sửa Môn Học)
                    // ==========================================
                    string otpCode = BUS.OTPService.GenerateOTP();
                    string emailNhan = "nguyenthungxz@gmail.com";

                    if (BUS.OTPService.SendEmailOTP(emailNhan, otpCode, out string errorMsg))
                    {
                        using (frmXacThucOTP fOTP = new frmXacThucOTP(otpCode))
                        {
                            fOTP.ShowDialog();
                            if (!fOTP.IsAuthenticated) return; // Dừng lại nếu xác thực fail
                        }
                    }
                    else
                    {
                        MessageBox.Show("Lỗi gửi OTP: " + errorMsg, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else return;
            }

            MonHoc mon = new MonHoc
            {
                MaMon = txtMaMon.Text.Trim(),
                TenMon = txtTenMon.Text.Trim(),
                MaKhoa = cboKhoa.SelectedValue.ToString(),
                SoTinChi = (int)numTinChi.Value
            };

            bool success = isNew ? monBus.ThemMon(mon, out string msg) : monBus.SuaMon(mon, out msg);

            if (success)
            {
                LoadDanhSach();
                SetControlState(false);
                MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else MessageBox.Show(msg, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            SetControlState(false);
            ResetFields();
        }
    }
}