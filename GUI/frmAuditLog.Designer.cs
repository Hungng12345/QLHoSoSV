namespace GUI
{
    partial class frmAuditLog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBoxBoLoc = new System.Windows.Forms.GroupBox();
            this.chkLive = new System.Windows.Forms.CheckBox();
            this.btnXoaLogCu = new System.Windows.Forms.Button();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.cboHanhDong = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvLog = new System.Windows.Forms.DataGridView();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.lblTrangThaiLive = new System.Windows.Forms.Label();
            this.groupBoxBoLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).BeginInit();
            this.SuspendLayout();

            this.groupBoxBoLoc.Controls.Add(this.chkLive);
            this.groupBoxBoLoc.Controls.Add(this.btnXoaLogCu);
            this.groupBoxBoLoc.Controls.Add(this.btnXuatExcel);
            this.groupBoxBoLoc.Controls.Add(this.btnTimKiem);
            this.groupBoxBoLoc.Controls.Add(this.cboHanhDong);
            this.groupBoxBoLoc.Controls.Add(this.label4);
            this.groupBoxBoLoc.Controls.Add(this.txtUser);
            this.groupBoxBoLoc.Controls.Add(this.label3);
            this.groupBoxBoLoc.Controls.Add(this.dtpDenNgay);
            this.groupBoxBoLoc.Controls.Add(this.label2);
            this.groupBoxBoLoc.Controls.Add(this.dtpTuNgay);
            this.groupBoxBoLoc.Controls.Add(this.label1);
            this.groupBoxBoLoc.Location = new System.Drawing.Point(12, 12);
            this.groupBoxBoLoc.Name = "groupBoxBoLoc";
            this.groupBoxBoLoc.Size = new System.Drawing.Size(950, 110);
            this.groupBoxBoLoc.TabIndex = 0;
            this.groupBoxBoLoc.TabStop = false;
            this.groupBoxBoLoc.Text = "🔍 BỘ LỌC TRUY VẾT";

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 35);
            this.label1.Name = "label1";
            this.label1.Text = "Từ ngày:";

            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(90, 32);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(120, 22);

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(230, 35);
            this.label2.Name = "label2";
            this.label2.Text = "Đến ngày:";

            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(310, 32);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(120, 22);

            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 75);
            this.label3.Name = "label3";
            this.label3.Text = "Tài khoản:";

            this.txtUser.Location = new System.Drawing.Point(90, 72);
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(120, 22);

            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(230, 75);
            this.label4.Name = "label4";
            this.label4.Text = "Hành động:";

            this.cboHanhDong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHanhDong.FormattingEnabled = true;
            this.cboHanhDong.Items.AddRange(new object[] {
            "--- Tất cả ---",
            "Thêm Sinh Viên",
            "Sửa Sinh Viên",
            "Xóa Sinh Viên",
            "Cập nhật điểm",
            "Xóa điểm",
            "Đăng nhập"});
            this.cboHanhDong.Location = new System.Drawing.Point(310, 72);
            this.cboHanhDong.Name = "cboHanhDong";
            this.cboHanhDong.Size = new System.Drawing.Size(120, 24);

            this.btnTimKiem.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnTimKiem.Location = new System.Drawing.Point(470, 45);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(110, 35);
            this.btnTimKiem.Text = "🔍 Quét Log";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);

            this.btnXuatExcel.BackColor = System.Drawing.Color.ForestGreen;
            this.btnXuatExcel.ForeColor = System.Drawing.Color.White;
            this.btnXuatExcel.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnXuatExcel.Location = new System.Drawing.Point(590, 45);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(110, 35);
            this.btnXuatExcel.Text = "📗 Xuất File";
            this.btnXuatExcel.UseVisualStyleBackColor = false;
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);

            this.btnXoaLogCu.BackColor = System.Drawing.Color.Firebrick;
            this.btnXoaLogCu.ForeColor = System.Drawing.Color.White;
            this.btnXoaLogCu.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnXoaLogCu.Location = new System.Drawing.Point(710, 45);
            this.btnXoaLogCu.Name = "btnXoaLogCu";
            this.btnXoaLogCu.Size = new System.Drawing.Size(110, 35);
            this.btnXoaLogCu.Text = "🗑 Dọn Rác";
            this.btnXoaLogCu.UseVisualStyleBackColor = false;
            this.btnXoaLogCu.Click += new System.EventHandler(this.btnXoaLogCu_Click);

            this.chkLive.AutoSize = true;
            this.chkLive.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold);
            this.chkLive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.chkLive.Location = new System.Drawing.Point(830, 53);
            this.chkLive.Name = "chkLive";
            this.chkLive.Text = "Bật Live Monitor";
            this.chkLive.UseVisualStyleBackColor = true;
            this.chkLive.CheckedChanged += new System.EventHandler(this.chkLive_CheckedChanged);

            this.dgvLog.AllowUserToAddRows = false;
            this.dgvLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLog.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.dgvLog.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Consolas", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.LimeGreen;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            this.dgvLog.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvLog.EnableHeadersVisualStyles = false;
            this.dgvLog.Location = new System.Drawing.Point(12, 140);
            this.dgvLog.Name = "dgvLog";
            this.dgvLog.ReadOnly = true;
            this.dgvLog.RowHeadersVisible = false;
            this.dgvLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLog.Size = new System.Drawing.Size(950, 400);

            this.lblTongSo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTongSo.AutoSize = true;
            this.lblTongSo.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblTongSo.Location = new System.Drawing.Point(12, 550);
            this.lblTongSo.Name = "lblTongSo";
            this.lblTongSo.Text = "Tổng số bản ghi: 0";

            this.lblTrangThaiLive.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTrangThaiLive.AutoSize = true;
            this.lblTrangThaiLive.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblTrangThaiLive.ForeColor = System.Drawing.Color.Red;
            this.lblTrangThaiLive.Location = new System.Drawing.Point(720, 550);
            this.lblTrangThaiLive.Name = "lblTrangThaiLive";
            this.lblTrangThaiLive.Text = "🔴 Giám sát tạm dừng";

            this.ClientSize = new System.Drawing.Size(980, 580);
            this.Controls.Add(this.lblTrangThaiLive);
            this.Controls.Add(this.lblTongSo);
            this.Controls.Add(this.dgvLog);
            this.Controls.Add(this.groupBoxBoLoc);
            this.Name = "frmAuditLog";
            this.Text = "NHẬT KÝ HỆ THỐNG (SOC)";
            this.Load += new System.EventHandler(this.frmAuditLog_Load);
            this.groupBoxBoLoc.ResumeLayout(false);
            this.groupBoxBoLoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.GroupBox groupBoxBoLoc;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboHanhDong;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Button btnXoaLogCu;
        private System.Windows.Forms.CheckBox chkLive;
        private System.Windows.Forms.DataGridView dgvLog;
        private System.Windows.Forms.Label lblTongSo;
        private System.Windows.Forms.Label lblTrangThaiLive;
    }
}