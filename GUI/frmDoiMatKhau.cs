using BUS;
using DTO;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmDoiMatKhau : Form
    {
        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void frmDoiMatKhau_Load(object sender, EventArgs e)
        {
            lblTenHienTai.Text = "Tài khoản hiện tại: " + LuuTrangThai.TenHienThi;
            lblTenHienTai.ForeColor = Color.DarkBlue;
            lblTenHienTai.Font = new Font(lblTenHienTai.Font, FontStyle.Bold);

            // Mặc định ẩn mật khẩu
            txtMKCu.UseSystemPasswordChar = true;
            txtMKMoi.UseSystemPasswordChar = true;
            txtXacNhan.UseSystemPasswordChar = true;
        }

        // 🚀 UX PRO: Dùng phím Enter để nhảy TextBox
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                if (txtMKCu.Focused) { txtMKMoi.Focus(); return true; }
                if (txtMKMoi.Focused) { txtXacNhan.Focus(); return true; }
                if (txtXacNhan.Focused) { btnLuu.PerformClick(); return true; }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMKCu.Text) ||
                string.IsNullOrWhiteSpace(txtMKMoi.Text) ||
                string.IsNullOrWhiteSpace(txtXacNhan.Text))
            {
                MessageBox.Show("Sếp vui lòng điền đầy đủ cả 3 ô mật khẩu nhé!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtMKMoi.Text != txtXacNhan.Text)
            {
                MessageBox.Show("Mật khẩu mới và xác nhận không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtXacNhan.Focus();
                txtXacNhan.SelectAll();
                return;
            }

            TaiKhoanBUS bus = new TaiKhoanBUS();
            if (bus.DoiMatKhau(LuuTrangThai.TenHienThi, txtMKCu.Text, txtMKMoi.Text, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMKCu.Focus();
                txtMKCu.SelectAll();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // 🚀 BỔ SUNG TÍNH NĂNG: Ẩn/Hiện Mật khẩu (Sếp có thể tự tạo Checkbox trên Designer và gắn vào đây)
        private void chkHienMK_CheckedChanged(object sender, EventArgs e)
        {
            // Giả sử có 1 checkbox tên là chkHienMK
            bool anMK = !chkHienMK.Checked;
            txtMKCu.UseSystemPasswordChar = anMK;
            txtMKMoi.UseSystemPasswordChar = anMK;
            txtXacNhan.UseSystemPasswordChar = anMK;
        }
    }
}