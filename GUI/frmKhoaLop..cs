using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public partial class frmKhoaLop : Form
    {
        private readonly KhoaBUS khoaBus = new KhoaBUS();
        private readonly LopHocBUS lopBus = new LopHocBUS();

        private string currentMaKhoa = "";
        private bool isThemMoiKhoa = true;
        private bool isThemMoiLop = true;

        public frmKhoaLop()
        {
            InitializeComponent();
        }

        private void frmKhoaLop_Load(object sender, EventArgs e) => LoadDataKhoa();

        private void LoadDataKhoa()
        {
            dgvKhoa.DataSource = khoaBus.GetAllKhoa();
            dgvKhoa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ResetKhoa();
        }

        private void ResetKhoa()
        {
            txtMaKhoa.Clear(); txtTenKhoa.Clear(); txtVanPhongKhoa.Clear(); txtSDTKhoa.Clear();
            txtMaKhoa.ReadOnly = false;
            isThemMoiKhoa = true;
            dgvLop.DataSource = null;
            lblLopCuaKhoa.Text = "Danh sách Lớp (Vui lòng chọn Khoa)";
            currentMaKhoa = "";
            ResetLop();
        }

        private void dgvKhoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvKhoa.Rows[e.RowIndex];
            currentMaKhoa = row.Cells["MaKhoa"].Value?.ToString();
            txtMaKhoa.Text = currentMaKhoa;
            txtTenKhoa.Text = row.Cells["TenKhoa"].Value?.ToString();

            if (dgvKhoa.Columns.Contains("VanPhongKhoa")) txtVanPhongKhoa.Text = row.Cells["VanPhongKhoa"].Value?.ToString();
            if (dgvKhoa.Columns.Contains("SoDienThoaiKhoa")) txtSDTKhoa.Text = row.Cells["SoDienThoaiKhoa"].Value?.ToString();

            txtMaKhoa.ReadOnly = true;
            isThemMoiKhoa = false;

            LoadDataLopByKhoa(currentMaKhoa);
            lblLopCuaKhoa.Text = $"Danh sách Lớp thuộc khoa: {txtTenKhoa.Text}";
            ResetLop();
        }

        private void btnLuuKhoa_Click(object sender, EventArgs e)
        {
            Khoa k = new Khoa
            {
                MaKhoa = txtMaKhoa.Text.Trim(),
                TenKhoa = txtTenKhoa.Text.Trim(),
                VanPhongKhoa = txtVanPhongKhoa.Text.Trim(),
                SoDienThoaiKhoa = txtSDTKhoa.Text.Trim()
            };

            // Nếu là sửa, yêu cầu xác thực 2FA
            if (!isThemMoiKhoa)
            {
                if (MessageBox.Show("Xác nhận cập nhật thông tin Khoa?", "Bảo mật", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // ==========================================
                    // 🛡️ BẬT KHIÊN 2FA (Sửa Khoa)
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
                }
                else return;
            }

            bool result = isThemMoiKhoa ? khoaBus.ThemKhoa(k, out string msg) : khoaBus.SuaKhoa(k, out msg);

            if (result)
            {
                MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataKhoa();
            }
            else MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnXoaKhoa_Click(object sender, EventArgs e)
        {
            if (isThemMoiKhoa) return;
            if (MessageBox.Show("CẢNH BÁO: Xóa Khoa có thể mất dữ liệu các Lớp trực thuộc! Xác nhận?", "Nguy hiểm", MessageBoxButtons.YesNo, MessageBoxIcon.Stop) == DialogResult.Yes)
            {
                // ==========================================
                // 🛡️ BẬT KHIÊN 2FA (Xóa Khoa)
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

                if (khoaBus.XoaKhoa(txtMaKhoa.Text, out string msg)) LoadDataKhoa();
                else MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoiKhoa_Click(object sender, EventArgs e) => ResetKhoa();

        private void txtTimKiemKhoa_TextChanged(object sender, EventArgs e) => dgvKhoa.DataSource = khoaBus.TimKiemKhoa(txtTimKiemKhoa.Text.Trim());

        private void LoadDataLopByKhoa(string maKhoa)
        {
            dgvLop.DataSource = lopBus.GetLopByKhoa(maKhoa);
            dgvLop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ResetLop()
        {
            txtMaLop.Clear(); txtTenLop.Clear();
            txtMaLop.ReadOnly = false;
            isThemMoiLop = true;
        }

        private void dgvLop_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvLop.Rows[e.RowIndex];
            txtMaLop.Text = row.Cells["MaLop"].Value?.ToString();
            txtTenLop.Text = row.Cells["TenLop"].Value?.ToString();
            txtMaLop.ReadOnly = true;
            isThemMoiLop = false;
        }

        private void btnLuuLop_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaKhoa))
            {
                MessageBox.Show("Chưa chọn Khoa để thêm Lớp!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Nếu là sửa lớp, yêu cầu xác thực
            if (!isThemMoiLop)
            {
                // ==========================================
                // 🛡️ BẬT KHIÊN 2FA (Sửa Lớp)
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
            }

            LopHoc lop = new LopHoc { MaLop = txtMaLop.Text.Trim(), TenLop = txtTenLop.Text.Trim(), MaKhoa = currentMaKhoa };
            bool result = isThemMoiLop ? lopBus.ThemLop(lop, out string msg) : lopBus.SuaLop(lop, out msg);

            if (result)
            {
                MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataLopByKhoa(currentMaKhoa);
                ResetLop();
            }
            else MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnXoaLop_Click(object sender, EventArgs e)
        {
            if (isThemMoiLop) return;
            if (MessageBox.Show("Xác nhận xóa Lớp này?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                // ==========================================
                // 🛡️ BẬT KHIÊN 2FA (Xóa Lớp)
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

                if (lopBus.XoaLop(txtMaLop.Text, out string msg))
                {
                    LoadDataLopByKhoa(currentMaKhoa);
                    ResetLop();
                }
                else MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoiLop_Click(object sender, EventArgs e) => ResetLop();
    }
}