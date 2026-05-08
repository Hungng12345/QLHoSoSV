using System;
using System.Windows.Forms;
using DTO;

namespace GUI
{
    // 🚀 Ép thêm Interface IMessageFilter để làm "Radar" quét thao tác toàn cục
    public partial class FrmMain : Form, IMessageFilter
    {
        private DateTime lastActivity = DateTime.Now; // Biến lưu thời gian tương tác cuối cùng

        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            lblThongTin.Text = $"Xin chào: {LuuTrangThai.TenHienThi} | Quyền: {LuuTrangThai.QuyenHan}";

            // Bật Radar theo dõi thao tác phím/chuột
            Application.AddMessageFilter(this);

            if ((LuuTrangThai.QuyenHan?.Trim().ToLower() ?? "") == "user")
            {
                danhMụcLớpToolStripMenuItem.Visible = false;
                danhMụcMônHọcToolStripMenuItem.Visible = false;
                quảnLíĐiểmToolStripMenuItem.Visible = false;
                nhậtKýHệThốngAuditLogToolStripMenuItem.Visible = false;
            }
        }

        // =======================================================================
        // 🛡️ LÕI BẢO MẬT: BỘ LỌC BẮT SÓNG THAO TÁC CỦA WINDOWS
        // =======================================================================
        public bool PreFilterMessage(ref Message m)
        {
            // Mã lệnh của Windows: 0x0200 (Chuột di chuyển), 0x0201 (Click chuột trái), 0x0100 (Gõ phím)
            if (m.Msg == 0x0200 || m.Msg == 0x0201 || m.Msg == 0x0100)
            {
                lastActivity = DateTime.Now; // Reset lại thời gian nếu có thao tác
            }
            return false; // Cho phép message đi qua bình thường (không nuốt mất thao tác)
        }

        private void timerDongHo_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

            // Kiểm tra timeout: NẾU QUÁ 15 PHÚT KHÔNG LÀM GÌ
            if ((DateTime.Now - lastActivity).TotalMinutes >= 15)
            {
                timerDongHo.Stop();
                Application.RemoveMessageFilter(this); // Tắt radar

                MessageBox.Show("Sếp đã vắng mặt quá 15 phút. Hệ thống tự động đóng để bảo mật thông tin!", "Security Alert (Session Timeout)", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // Khởi động lại toàn bộ app, đá văng về form Login, làm sạch mọi bộ nhớ đệm
                Application.Restart();
            }
        }

        // =======================================================================
        // ⚙️ CƠ CHẾ QUẢN LÝ TAB VÀ CHUYỂN FORM 
        // =======================================================================
        private void OpenFormInTab(Form childForm, string tabName)
        {
            foreach (TabPage tab in tabControlMain.TabPages)
            {
                if (tab.Text == tabName) { tabControlMain.SelectedTab = tab; return; }
            }

            TabPage newTab = new TabPage(tabName) { AutoScroll = true, BackColor = System.Drawing.Color.WhiteSmoke };
            childForm.TopLevel = false; childForm.FormBorderStyle = FormBorderStyle.None; childForm.Dock = DockStyle.Fill;

            newTab.Controls.Add(childForm);
            tabControlMain.TabPages.Add(newTab);
            childForm.Show();
            tabControlMain.SelectedTab = newTab;
        }

        private void đóngTabHiệnTạiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tabControlMain.TabPages.Count > 0 && tabControlMain.SelectedTab != null)
            {
                if (tabControlMain.SelectedTab.Text != "Trang Chủ") tabControlMain.TabPages.Remove(tabControlMain.SelectedTab);
                else MessageBox.Show("Sếp không thể đóng Trang Chủ được đâu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // =========================================================================
        // 🚀 CÁC NÚT MỞ FORM - EXPRESSION BODY GỌN NHẸ
        // =========================================================================
        private void hồSơSinhViênToolStripMenuItem_Click(object sender, EventArgs e) => OpenFormInTab(new FrmSinhVien(), "Hồ Sơ Sinh Viên");
        private void quảnLíĐiểmToolStripMenuItem_Click(object sender, EventArgs e) => OpenFormInTab(new frmQuanLyDiem(), "Quản Lý & Báo Cáo Điểm");
        private void danhMụcLớpToolStripMenuItem_Click(object sender, EventArgs e) => OpenFormInTab(new frmKhoaLop(), "Khoa & Lớp");
        private void danhMụcMônHọcToolStripMenuItem_Click(object sender, EventArgs e) => OpenFormInTab(new frmMonHoc(), "Danh Mục Môn Học");
        private void btnXuatDanhSach_Click(object sender, EventArgs e) => OpenFormInTab(new frmXuatDanhSachSV(), "Danh Sách Sinh Viên");

        // 📊 SUB-MENU BÁO CÁO SOC & TÀI CHÍNH
        private void báoCáoTàiChínhToolStripMenuItem_Click(object sender, EventArgs e) => OpenFormInTab(new frmBaoCaoTaiChinh(), "Báo Cáo Tài Chính");
        private void nhânKhẩuYTếToolStripMenuItem_Click(object sender, EventArgs e) => OpenFormInTab(new frmBaoCaoNhanKhau(), "Nhân Khẩu & Y Tế");
        private void nhậtKýHệThốngAuditLogToolStripMenuItem_Click(object sender, EventArgs e) => OpenFormInTab(new frmAuditLog(), "Nhật Ký Hệ Thống (SOC)");

        // ⚙️ TÀI KHOẢN & HỆ THỐNG
        private void đổiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e) => new frmDoiMatKhau { StartPosition = FormStartPosition.CenterParent }.ShowDialog();

        private void đăngXuấtToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Sếp muốn đăng xuất?", "Hệ thống", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) Application.Restart();
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận thoát toàn bộ phần mềm?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes) Application.Exit();
        }

        // =========================================================================
        // 🛡️ VÙNG CHỐNG LỖI DESIGNER
        // =========================================================================
        private void báoCáoToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e) { }
    }
}