namespace GUI
{
    partial class frmBaoCaoTaiChinh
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
            this.groupBoxBoLoc = new System.Windows.Forms.GroupBox();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.rbHocBong = new System.Windows.Forms.RadioButton();
            this.btnLocData = new System.Windows.Forms.Button();
            this.rbNoHocPhi = new System.Windows.Forms.RadioButton();
            this.rbTatCa = new System.Windows.Forms.RadioButton();
            this.cboLop = new System.Windows.Forms.ComboBox();
            this.cboKhoa = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvTaiChinh = new System.Windows.Forms.DataGridView();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.groupBoxBoLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiChinh)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxBoLoc
            // 
            this.groupBoxBoLoc.Controls.Add(this.btnXuatExcel);
            this.groupBoxBoLoc.Controls.Add(this.rbHocBong);
            this.groupBoxBoLoc.Controls.Add(this.btnLocData);
            this.groupBoxBoLoc.Controls.Add(this.rbNoHocPhi);
            this.groupBoxBoLoc.Controls.Add(this.rbTatCa);
            this.groupBoxBoLoc.Controls.Add(this.cboLop);
            this.groupBoxBoLoc.Controls.Add(this.cboKhoa);
            this.groupBoxBoLoc.Controls.Add(this.label2);
            this.groupBoxBoLoc.Controls.Add(this.label1);
            this.groupBoxBoLoc.Location = new System.Drawing.Point(12, 12);
            this.groupBoxBoLoc.Name = "groupBoxBoLoc";
            this.groupBoxBoLoc.Size = new System.Drawing.Size(950, 100);
            this.groupBoxBoLoc.TabIndex = 0;
            this.groupBoxBoLoc.TabStop = false;
            this.groupBoxBoLoc.Text = "🔍 BỘ LỌC TÌM KIẾM";
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.BackColor = System.Drawing.Color.ForestGreen;
            this.btnXuatExcel.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnXuatExcel.ForeColor = System.Drawing.Color.White;
            this.btnXuatExcel.Location = new System.Drawing.Point(800, 60);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(144, 35);
            this.btnXuatExcel.TabIndex = 0;
            this.btnXuatExcel.Text = "📗 Xuất Excel";
            this.btnXuatExcel.UseVisualStyleBackColor = false;
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);
            // 
            // rbHocBong
            // 
            this.rbHocBong.AutoSize = true;
            this.rbHocBong.ForeColor = System.Drawing.Color.Green;
            this.rbHocBong.Location = new System.Drawing.Point(620, 40);
            this.rbHocBong.Name = "rbHocBong";
            this.rbHocBong.Size = new System.Drawing.Size(152, 20);
            this.rbHocBong.TabIndex = 1;
            this.rbHocBong.Text = "Chỉ DS Có Học Bổng";
            // 
            // btnLocData
            // 
            this.btnLocData.BackColor = System.Drawing.Color.SteelBlue;
            this.btnLocData.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnLocData.ForeColor = System.Drawing.Color.White;
            this.btnLocData.Location = new System.Drawing.Point(800, 20);
            this.btnLocData.Name = "btnLocData";
            this.btnLocData.Size = new System.Drawing.Size(144, 35);
            this.btnLocData.TabIndex = 2;
            this.btnLocData.Text = "⚡ Lọc Dữ Liệu";
            this.btnLocData.UseVisualStyleBackColor = false;
            this.btnLocData.Click += new System.EventHandler(this.btnLocData_Click);
            // 
            // rbNoHocPhi
            // 
            this.rbNoHocPhi.AutoSize = true;
            this.rbNoHocPhi.ForeColor = System.Drawing.Color.Red;
            this.rbNoHocPhi.Location = new System.Drawing.Point(460, 40);
            this.rbNoHocPhi.Name = "rbNoHocPhi";
            this.rbNoHocPhi.Size = new System.Drawing.Size(140, 20);
            this.rbNoHocPhi.TabIndex = 3;
            this.rbNoHocPhi.Text = "Chỉ DS Nợ Học Phí";
            // 
            // rbTatCa
            // 
            this.rbTatCa.AutoSize = true;
            this.rbTatCa.Location = new System.Drawing.Point(320, 40);
            this.rbTatCa.Name = "rbTatCa";
            this.rbTatCa.Size = new System.Drawing.Size(123, 20);
            this.rbTatCa.TabIndex = 4;
            this.rbTatCa.Text = "Tất cả Sinh viên";
            // 
            // cboLop
            // 
            this.cboLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLop.Location = new System.Drawing.Point(100, 62);
            this.cboLop.Name = "cboLop";
            this.cboLop.Size = new System.Drawing.Size(180, 24);
            this.cboLop.TabIndex = 5;
            // 
            // cboKhoa
            // 
            this.cboKhoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhoa.Location = new System.Drawing.Point(100, 32);
            this.cboKhoa.Name = "cboKhoa";
            this.cboKhoa.Size = new System.Drawing.Size(180, 24);
            this.cboKhoa.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "Chọn Lớp:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 16);
            this.label1.TabIndex = 8;
            this.label1.Text = "Chọn Khoa:";
            // 
            // dgvTaiChinh
            // 
            this.dgvTaiChinh.AllowUserToAddRows = false;
            this.dgvTaiChinh.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTaiChinh.BackgroundColor = System.Drawing.Color.White;
            this.dgvTaiChinh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTaiChinh.Location = new System.Drawing.Point(12, 130);
            this.dgvTaiChinh.Name = "dgvTaiChinh";
            this.dgvTaiChinh.ReadOnly = true;
            this.dgvTaiChinh.RowHeadersWidth = 51;
            this.dgvTaiChinh.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTaiChinh.Size = new System.Drawing.Size(950, 400);
            this.dgvTaiChinh.TabIndex = 1;
            // 
            // lblTongSo
            // 
            this.lblTongSo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTongSo.AutoSize = true;
            this.lblTongSo.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblTongSo.ForeColor = System.Drawing.Color.Navy;
            this.lblTongSo.Location = new System.Drawing.Point(12, 540);
            this.lblTongSo.Name = "lblTongSo";
            this.lblTongSo.Size = new System.Drawing.Size(138, 19);
            this.lblTongSo.TabIndex = 0;
            this.lblTongSo.Text = "Tổng số dòng: 0";
            // 
            // frmBaoCaoTaiChinh
            // 
            this.ClientSize = new System.Drawing.Size(980, 580);
            this.Controls.Add(this.lblTongSo);
            this.Controls.Add(this.dgvTaiChinh);
            this.Controls.Add(this.groupBoxBoLoc);
            this.Name = "frmBaoCaoTaiChinh";
            this.Text = "BÁO CÁO TÀI CHÍNH";
            this.Load += new System.EventHandler(this.frmBaoCaoTaiChinh_Load);
            this.groupBoxBoLoc.ResumeLayout(false);
            this.groupBoxBoLoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiChinh)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.GroupBox groupBoxBoLoc;
        private System.Windows.Forms.RadioButton rbHocBong;
        private System.Windows.Forms.RadioButton rbNoHocPhi;
        private System.Windows.Forms.RadioButton rbTatCa;
        private System.Windows.Forms.ComboBox cboLop;
        private System.Windows.Forms.ComboBox cboKhoa;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Button btnLocData;
        private System.Windows.Forms.DataGridView dgvTaiChinh;
        private System.Windows.Forms.Label lblTongSo;
    }
}