namespace GUI
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.đóngTabHiệnTạiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đăngXuấtToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.đổiMậtKhẩuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thoátToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuanLy = new System.Windows.Forms.ToolStripMenuItem();
            this.hồSơSinhViênToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLíĐiểmToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.danhMụcLớpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.danhMụcMônHọcToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThongKe = new System.Windows.Forms.ToolStripMenuItem();
            this.báoCáoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.báoCáoTàiChínhToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nhânKhẩuYTếToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nhậtKýHệThốngAuditLogToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xuấtDanhSáchToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblThongTin = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblClock = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabTrangChu = new System.Windows.Forms.TabPage();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.lblGuide = new System.Windows.Forms.Label();
            this.timerDongHo = new System.Windows.Forms.Timer(this.components);
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.tabControlMain.SuspendLayout();
            this.tabTrangChu.SuspendLayout();
            this.SuspendLayout();

            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.đóngTabHiệnTạiToolStripMenuItem, this.đăngXuấtToolStripMenuItem1, this.đổiMậtKhẩuToolStripMenuItem, this.thoátToolStripMenuItem });
            this.mnuHeThong.Name = "mnuHeThong"; this.mnuHeThong.Size = new System.Drawing.Size(102, 29); this.mnuHeThong.Text = "Hệ thống";

            this.đóngTabHiệnTạiToolStripMenuItem.Name = "đóngTabHiệnTạiToolStripMenuItem"; this.đóngTabHiệnTạiToolStripMenuItem.Size = new System.Drawing.Size(236, 30); this.đóngTabHiệnTạiToolStripMenuItem.Text = "Đóng Tab hiện tại"; this.đóngTabHiệnTạiToolStripMenuItem.Click += new System.EventHandler(this.đóngTabHiệnTạiToolStripMenuItem_Click);
            this.đăngXuấtToolStripMenuItem1.Name = "đăngXuấtToolStripMenuItem1"; this.đăngXuấtToolStripMenuItem1.Size = new System.Drawing.Size(236, 30); this.đăngXuấtToolStripMenuItem1.Text = "Đăng xuất"; this.đăngXuấtToolStripMenuItem1.Click += new System.EventHandler(this.đăngXuấtToolStripMenuItem1_Click);
            this.đổiMậtKhẩuToolStripMenuItem.Name = "đổiMậtKhẩuToolStripMenuItem"; this.đổiMậtKhẩuToolStripMenuItem.Size = new System.Drawing.Size(236, 30); this.đổiMậtKhẩuToolStripMenuItem.Text = "Đổi mật khẩu"; this.đổiMậtKhẩuToolStripMenuItem.Click += new System.EventHandler(this.đổiMậtKhẩuToolStripMenuItem_Click);
            this.thoátToolStripMenuItem.Name = "thoátToolStripMenuItem"; this.thoátToolStripMenuItem.Size = new System.Drawing.Size(236, 30); this.thoátToolStripMenuItem.Text = "Thoát"; this.thoátToolStripMenuItem.Click += new System.EventHandler(this.thoátToolStripMenuItem_Click);

            this.mnuQuanLy.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.hồSơSinhViênToolStripMenuItem, this.quảnLíĐiểmToolStripMenuItem, this.danhMụcLớpToolStripMenuItem, this.danhMụcMônHọcToolStripMenuItem });
            this.mnuQuanLy.Name = "mnuQuanLy"; this.mnuQuanLy.Size = new System.Drawing.Size(91, 29); this.mnuQuanLy.Text = "Quản lý";

            this.hồSơSinhViênToolStripMenuItem.Name = "hồSơSinhViênToolStripMenuItem"; this.hồSơSinhViênToolStripMenuItem.Size = new System.Drawing.Size(252, 30); this.hồSơSinhViênToolStripMenuItem.Text = "Hồ sơ sinh viên"; this.hồSơSinhViênToolStripMenuItem.Click += new System.EventHandler(this.hồSơSinhViênToolStripMenuItem_Click);
            this.quảnLíĐiểmToolStripMenuItem.Name = "quảnLíĐiểmToolStripMenuItem"; this.quảnLíĐiểmToolStripMenuItem.Size = new System.Drawing.Size(252, 30); this.quảnLíĐiểmToolStripMenuItem.Text = "Quản lý điểm"; this.quảnLíĐiểmToolStripMenuItem.Click += new System.EventHandler(this.quảnLíĐiểmToolStripMenuItem_Click);
            this.danhMụcLớpToolStripMenuItem.Name = "danhMụcLớpToolStripMenuItem"; this.danhMụcLớpToolStripMenuItem.Size = new System.Drawing.Size(252, 30); this.danhMụcLớpToolStripMenuItem.Text = "Danh mục Khoa Lớp"; this.danhMụcLớpToolStripMenuItem.Click += new System.EventHandler(this.danhMụcLớpToolStripMenuItem_Click);
            this.danhMụcMônHọcToolStripMenuItem.Name = "danhMụcMônHọcToolStripMenuItem"; this.danhMụcMônHọcToolStripMenuItem.Size = new System.Drawing.Size(252, 30); this.danhMụcMônHọcToolStripMenuItem.Text = "Danh mục Môn học"; this.danhMụcMônHọcToolStripMenuItem.Click += new System.EventHandler(this.danhMụcMônHọcToolStripMenuItem_Click);

            this.mnuThongKe.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.báoCáoToolStripMenuItem, this.xuấtDanhSáchToolStripMenuItem });
            this.mnuThongKe.Name = "mnuThongKe"; this.mnuThongKe.Size = new System.Drawing.Size(102, 29); this.mnuThongKe.Text = "Thống kê";

            this.báoCáoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.báoCáoTàiChínhToolStripMenuItem, this.nhânKhẩuYTếToolStripMenuItem, this.nhậtKýHệThốngAuditLogToolStripMenuItem });
            this.báoCáoToolStripMenuItem.Name = "báoCáoToolStripMenuItem"; this.báoCáoToolStripMenuItem.Size = new System.Drawing.Size(232, 30); this.báoCáoToolStripMenuItem.Text = "Báo cáo đa chiều";

            this.báoCáoTàiChínhToolStripMenuItem.Name = "báoCáoTàiChínhToolStripMenuItem"; this.báoCáoTàiChínhToolStripMenuItem.Size = new System.Drawing.Size(325, 30); this.báoCáoTàiChínhToolStripMenuItem.Text = "Báo cáo Tài chính"; this.báoCáoTàiChínhToolStripMenuItem.Click += new System.EventHandler(this.báoCáoTàiChínhToolStripMenuItem_Click);
            this.nhânKhẩuYTếToolStripMenuItem.Name = "nhânKhẩuYTếToolStripMenuItem"; this.nhânKhẩuYTếToolStripMenuItem.Size = new System.Drawing.Size(325, 30); this.nhânKhẩuYTếToolStripMenuItem.Text = "Nhân khẩu & Y tế"; this.nhânKhẩuYTếToolStripMenuItem.Click += new System.EventHandler(this.nhânKhẩuYTếToolStripMenuItem_Click);
            this.nhậtKýHệThốngAuditLogToolStripMenuItem.Name = "nhậtKýHệThốngAuditLogToolStripMenuItem"; this.nhậtKýHệThốngAuditLogToolStripMenuItem.Size = new System.Drawing.Size(325, 30); this.nhậtKýHệThốngAuditLogToolStripMenuItem.Text = "Nhật ký hệ thống (Audit Log)"; this.nhậtKýHệThốngAuditLogToolStripMenuItem.Click += new System.EventHandler(this.nhậtKýHệThốngAuditLogToolStripMenuItem_Click);
            this.xuấtDanhSáchToolStripMenuItem.Name = "xuấtDanhSáchToolStripMenuItem"; this.xuấtDanhSáchToolStripMenuItem.Size = new System.Drawing.Size(232, 30); this.xuấtDanhSáchToolStripMenuItem.Text = "Xuất danh sách"; this.xuấtDanhSáchToolStripMenuItem.Click += new System.EventHandler(this.btnXuatDanhSach_Click);

            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 11F); this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20); this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuHeThong, this.mnuQuanLy, this.mnuThongKe });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0); this.menuStrip1.Name = "menuStrip1"; this.menuStrip1.Size = new System.Drawing.Size(1188, 33); this.menuStrip1.TabIndex = 1; this.menuStrip1.Text = "menuStrip1";

            this.statusStrip1.Font = new System.Drawing.Font("Segoe UI", 10F); this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20); this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.lblThongTin, this.lblClock });
            this.statusStrip1.Location = new System.Drawing.Point(0, 582); this.statusStrip1.Name = "statusStrip1"; this.statusStrip1.Size = new System.Drawing.Size(1188, 29); this.statusStrip1.TabIndex = 3; this.statusStrip1.Text = "statusStrip1";

            this.lblThongTin.Name = "lblThongTin"; this.lblThongTin.Size = new System.Drawing.Size(168, 23); this.lblThongTin.Text = "Sẵn sàng hoạt động";
            this.lblClock.Name = "lblClock"; this.lblClock.Size = new System.Drawing.Size(1005, 23); this.lblClock.Spring = true; this.lblClock.Text = "00:00:00"; this.lblClock.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.tabControlMain.Controls.Add(this.tabTrangChu); this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill; this.tabControlMain.Font = new System.Drawing.Font("Segoe UI", 10.2F); this.tabControlMain.Location = new System.Drawing.Point(0, 33); this.tabControlMain.Name = "tabControlMain"; this.tabControlMain.SelectedIndex = 0; this.tabControlMain.Size = new System.Drawing.Size(1188, 549); this.tabControlMain.TabIndex = 4;

            this.tabTrangChu.BackColor = System.Drawing.Color.White; this.tabTrangChu.Controls.Add(this.lblGuide); this.tabTrangChu.Controls.Add(this.lblSubTitle); this.tabTrangChu.Controls.Add(this.lblTitle); this.tabTrangChu.Location = new System.Drawing.Point(4, 32); this.tabTrangChu.Name = "tabTrangChu"; this.tabTrangChu.Padding = new System.Windows.Forms.Padding(3); this.tabTrangChu.Size = new System.Drawing.Size(1180, 513); this.tabTrangChu.TabIndex = 0; this.tabTrangChu.Text = "Trang Chủ";

            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.None; this.lblTitle.AutoSize = true; this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold); this.lblTitle.ForeColor = System.Drawing.Color.MidnightBlue; this.lblTitle.Location = new System.Drawing.Point(127, 160); this.lblTitle.Name = "lblTitle"; this.lblTitle.Size = new System.Drawing.Size(926, 62); this.lblTitle.TabIndex = 0; this.lblTitle.Text = "HỆ THỐNG QUẢN LÝ HỒ SƠ SINH VIÊN"; this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSubTitle.Anchor = System.Windows.Forms.AnchorStyles.None; this.lblSubTitle.AutoSize = true; this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 14F); this.lblSubTitle.ForeColor = System.Drawing.Color.DimGray; this.lblSubTitle.Location = new System.Drawing.Point(293, 230); this.lblSubTitle.Name = "lblSubTitle"; this.lblSubTitle.Size = new System.Drawing.Size(594, 32); this.lblSubTitle.TabIndex = 1; this.lblSubTitle.Text = "ĐẠI HỌC HẢI PHÒNG - KHOA CÔNG NGHỆ THÔNG TIN"; this.lblSubTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblGuide.Anchor = System.Windows.Forms.AnchorStyles.None; this.lblGuide.AutoSize = true; this.lblGuide.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic); this.lblGuide.ForeColor = System.Drawing.Color.Gray; this.lblGuide.Location = new System.Drawing.Point(365, 300); this.lblGuide.Name = "lblGuide"; this.lblGuide.Size = new System.Drawing.Size(450, 23); this.lblGuide.TabIndex = 2; this.lblGuide.Text = "Vui lòng chọn các chức năng từ thanh Menu để bắt đầu..."; this.lblGuide.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.timerDongHo.Enabled = true; this.timerDongHo.Interval = 1000; this.timerDongHo.Tick += new System.EventHandler(this.timerDongHo_Tick);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font; this.ClientSize = new System.Drawing.Size(1188, 611); this.Controls.Add(this.tabControlMain); this.Controls.Add(this.statusStrip1); this.Controls.Add(this.menuStrip1); this.MainMenuStrip = this.menuStrip1; this.Name = "FrmMain"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "HỆ THỐNG QUẢN LÝ HỒ SƠ SINH VIÊN"; this.WindowState = System.Windows.Forms.FormWindowState.Maximized; this.Load += new System.EventHandler(this.FrmMain_Load);

            this.menuStrip1.ResumeLayout(false); this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false); this.statusStrip1.PerformLayout();
            this.tabControlMain.ResumeLayout(false);
            this.tabTrangChu.ResumeLayout(false); this.tabTrangChu.PerformLayout();
            this.ResumeLayout(false); this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem đóngTabHiệnTạiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem đăngXuấtToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem đổiMậtKhẩuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thoátToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuQuanLy;
        private System.Windows.Forms.ToolStripMenuItem hồSơSinhViênToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quảnLíĐiểmToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem danhMụcLớpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem danhMụcMônHọcToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKe;
        private System.Windows.Forms.ToolStripMenuItem báoCáoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem báoCáoTàiChínhToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nhânKhẩuYTếToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nhậtKýHệThốngAuditLogToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xuấtDanhSáchToolStripMenuItem;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblThongTin;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabTrangChu;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Label lblGuide;
        private System.Windows.Forms.ToolStripStatusLabel lblClock;
        private System.Windows.Forms.Timer timerDongHo;
    }
}