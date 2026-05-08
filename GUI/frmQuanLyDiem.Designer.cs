namespace GUI
{
    partial class frmQuanLyDiem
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMaSV = new System.Windows.Forms.TextBox();
            this.cbxMonHoc = new System.Windows.Forms.ComboBox();
            this.numCC = new System.Windows.Forms.NumericUpDown();
            this.numGK = new System.Windows.Forms.NumericUpDown();
            this.numCK = new System.Windows.Forms.NumericUpDown();
            this.lblDiemTongKet = new System.Windows.Forms.Label();
            this.lblXepLoai = new System.Windows.Forms.Label();
            this.btnLuuDiem = new System.Windows.Forms.Button();
            this.dgvDiem = new System.Windows.Forms.DataGridView();
            this.btnHienTatCa = new System.Windows.Forms.Button();
            this.groupBoxNhapLieu = new System.Windows.Forms.GroupBox();
            this.btnXoaDiem = new System.Windows.Forms.Button();
            this.lblCK = new System.Windows.Forms.Label();
            this.lblGK = new System.Windows.Forms.Label();
            this.lblCC = new System.Windows.Forms.Label();
            this.groupBoxBaoCao = new System.Windows.Forms.GroupBox();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.btnLocBaoCao = new System.Windows.Forms.Button();
            this.cboLocMon = new System.Windows.Forms.ComboBox();
            this.cboLocLop = new System.Windows.Forms.ComboBox();
            this.lblLocMon = new System.Windows.Forms.Label();
            this.lblLocLop = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numCC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGK)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCK)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiem)).BeginInit();
            this.groupBoxNhapLieu.SuspendLayout();
            this.groupBoxBaoCao.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 16);
            this.label1.TabIndex = 14;
            this.label1.Text = "Mã Sinh Viên:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 16);
            this.label2.TabIndex = 13;
            this.label2.Text = "Môn Học:";
            // 
            // txtMaSV
            // 
            this.txtMaSV.Location = new System.Drawing.Point(115, 32);
            this.txtMaSV.Name = "txtMaSV";
            this.txtMaSV.Size = new System.Drawing.Size(120, 22);
            this.txtMaSV.TabIndex = 12;
            // 
            // cbxMonHoc
            // 
            this.cbxMonHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxMonHoc.Location = new System.Drawing.Point(115, 72);
            this.cbxMonHoc.Name = "cbxMonHoc";
            this.cbxMonHoc.Size = new System.Drawing.Size(120, 24);
            this.cbxMonHoc.TabIndex = 11;
            // 
            // numCC
            // 
            this.numCC.DecimalPlaces = 2;
            this.numCC.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numCC.Location = new System.Drawing.Point(390, 32);
            this.numCC.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numCC.Name = "numCC";
            this.numCC.Size = new System.Drawing.Size(70, 22);
            this.numCC.TabIndex = 10;
            // 
            // numGK
            // 
            this.numGK.DecimalPlaces = 2;
            this.numGK.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numGK.Location = new System.Drawing.Point(390, 72);
            this.numGK.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numGK.Name = "numGK";
            this.numGK.Size = new System.Drawing.Size(70, 22);
            this.numGK.TabIndex = 9;
            // 
            // numCK
            // 
            this.numCK.DecimalPlaces = 2;
            this.numCK.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numCK.Location = new System.Drawing.Point(390, 112);
            this.numCK.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numCK.Name = "numCK";
            this.numCK.Size = new System.Drawing.Size(70, 22);
            this.numCK.TabIndex = 8;
            // 
            // lblDiemTongKet
            // 
            this.lblDiemTongKet.AutoSize = true;
            this.lblDiemTongKet.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblDiemTongKet.ForeColor = System.Drawing.Color.Navy;
            this.lblDiemTongKet.Location = new System.Drawing.Point(500, 25);
            this.lblDiemTongKet.Name = "lblDiemTongKet";
            this.lblDiemTongKet.Size = new System.Drawing.Size(80, 54);
            this.lblDiemTongKet.TabIndex = 4;
            this.lblDiemTongKet.Text = "0.0";
            // 
            // lblXepLoai
            // 
            this.lblXepLoai.AutoSize = true;
            this.lblXepLoai.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblXepLoai.Location = new System.Drawing.Point(500, 85);
            this.lblXepLoai.Name = "lblXepLoai";
            this.lblXepLoai.Size = new System.Drawing.Size(0, 28);
            this.lblXepLoai.TabIndex = 3;
            // 
            // btnLuuDiem
            // 
            this.btnLuuDiem.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnLuuDiem.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnLuuDiem.ForeColor = System.Drawing.Color.White;
            this.btnLuuDiem.Location = new System.Drawing.Point(20, 112);
            this.btnLuuDiem.Name = "btnLuuDiem";
            this.btnLuuDiem.Size = new System.Drawing.Size(100, 48);
            this.btnLuuDiem.TabIndex = 2;
            this.btnLuuDiem.Text = "💾 Lưu Điểm";
            this.btnLuuDiem.UseVisualStyleBackColor = false;
            this.btnLuuDiem.Click += new System.EventHandler(this.btnLuuDiem_Click);
            // 
            // dgvDiem
            // 
            this.dgvDiem.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDiem.BackgroundColor = System.Drawing.Color.White;
            this.dgvDiem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDiem.Location = new System.Drawing.Point(12, 210);
            this.dgvDiem.Name = "dgvDiem";
            this.dgvDiem.ReadOnly = true;
            this.dgvDiem.RowHeadersWidth = 51;
            this.dgvDiem.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDiem.Size = new System.Drawing.Size(1008, 420);
            this.dgvDiem.TabIndex = 2;
            this.dgvDiem.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDiem_CellClick);
            // 
            // btnHienTatCa
            // 
            this.btnHienTatCa.Location = new System.Drawing.Point(496, 115);
            this.btnHienTatCa.Name = "btnHienTatCa";
            this.btnHienTatCa.Size = new System.Drawing.Size(120, 30);
            this.btnHienTatCa.TabIndex = 1;
            this.btnHienTatCa.Text = "Hiện Tất Cả SV";
            this.btnHienTatCa.UseVisualStyleBackColor = true;
            this.btnHienTatCa.Click += new System.EventHandler(this.btnHienTatCa_Click);
            // 
            // groupBoxNhapLieu
            // 
            this.groupBoxNhapLieu.Controls.Add(this.btnXoaDiem);
            this.groupBoxNhapLieu.Controls.Add(this.btnHienTatCa);
            this.groupBoxNhapLieu.Controls.Add(this.btnLuuDiem);
            this.groupBoxNhapLieu.Controls.Add(this.lblXepLoai);
            this.groupBoxNhapLieu.Controls.Add(this.lblDiemTongKet);
            this.groupBoxNhapLieu.Controls.Add(this.lblCK);
            this.groupBoxNhapLieu.Controls.Add(this.lblGK);
            this.groupBoxNhapLieu.Controls.Add(this.lblCC);
            this.groupBoxNhapLieu.Controls.Add(this.numCK);
            this.groupBoxNhapLieu.Controls.Add(this.numGK);
            this.groupBoxNhapLieu.Controls.Add(this.numCC);
            this.groupBoxNhapLieu.Controls.Add(this.cbxMonHoc);
            this.groupBoxNhapLieu.Controls.Add(this.txtMaSV);
            this.groupBoxNhapLieu.Controls.Add(this.label2);
            this.groupBoxNhapLieu.Controls.Add(this.label1);
            this.groupBoxNhapLieu.Location = new System.Drawing.Point(12, 12);
            this.groupBoxNhapLieu.Name = "groupBoxNhapLieu";
            this.groupBoxNhapLieu.Size = new System.Drawing.Size(650, 180);
            this.groupBoxNhapLieu.TabIndex = 0;
            this.groupBoxNhapLieu.TabStop = false;
            this.groupBoxNhapLieu.Text = "📝 THÔNG TIN CHẤM ĐIỂM";
            // 
            // btnXoaDiem
            // 
            this.btnXoaDiem.BackColor = System.Drawing.Color.IndianRed;
            this.btnXoaDiem.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnXoaDiem.ForeColor = System.Drawing.Color.White;
            this.btnXoaDiem.Location = new System.Drawing.Point(135, 112);
            this.btnXoaDiem.Name = "btnXoaDiem";
            this.btnXoaDiem.Size = new System.Drawing.Size(100, 48);
            this.btnXoaDiem.TabIndex = 0;
            this.btnXoaDiem.Text = "🗑 Xóa Điểm";
            this.btnXoaDiem.UseVisualStyleBackColor = false;
            this.btnXoaDiem.Click += new System.EventHandler(this.btnXoaDiem_Click);
            // 
            // lblCK
            // 
            this.lblCK.AutoSize = true;
            this.lblCK.Location = new System.Drawing.Point(260, 115);
            this.lblCK.Name = "lblCK";
            this.lblCK.Size = new System.Drawing.Size(92, 16);
            this.lblCK.TabIndex = 5;
            this.lblCK.Text = "Cuối Kỳ (60%):";
            // 
            // lblGK
            // 
            this.lblGK.AutoSize = true;
            this.lblGK.Location = new System.Drawing.Point(260, 75);
            this.lblGK.Name = "lblGK";
            this.lblGK.Size = new System.Drawing.Size(93, 16);
            this.lblGK.TabIndex = 6;
            this.lblGK.Text = "Giữa Kỳ (30%):";
            // 
            // lblCC
            // 
            this.lblCC.AutoSize = true;
            this.lblCC.Location = new System.Drawing.Point(260, 35);
            this.lblCC.Name = "lblCC";
            this.lblCC.Size = new System.Drawing.Size(119, 16);
            this.lblCC.TabIndex = 7;
            this.lblCC.Text = "Chuyên Cần (10%):";
            // 
            // groupBoxBaoCao
            // 
            this.groupBoxBaoCao.Controls.Add(this.btnXuatExcel);
            this.groupBoxBaoCao.Controls.Add(this.btnLocBaoCao);
            this.groupBoxBaoCao.Controls.Add(this.cboLocMon);
            this.groupBoxBaoCao.Controls.Add(this.cboLocLop);
            this.groupBoxBaoCao.Controls.Add(this.lblLocMon);
            this.groupBoxBaoCao.Controls.Add(this.lblLocLop);
            this.groupBoxBaoCao.Location = new System.Drawing.Point(680, 12);
            this.groupBoxBaoCao.Name = "groupBoxBaoCao";
            this.groupBoxBaoCao.Size = new System.Drawing.Size(340, 180);
            this.groupBoxBaoCao.TabIndex = 1;
            this.groupBoxBaoCao.TabStop = false;
            this.groupBoxBaoCao.Text = "📊 LỌC VÀ XUẤT BÁO CÁO";
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.BackColor = System.Drawing.Color.ForestGreen;
            this.btnXuatExcel.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnXuatExcel.ForeColor = System.Drawing.Color.White;
            this.btnXuatExcel.Location = new System.Drawing.Point(210, 120);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(100, 54);
            this.btnXuatExcel.TabIndex = 0;
            this.btnXuatExcel.Text = "📗 Xuất Excel";
            this.btnXuatExcel.UseVisualStyleBackColor = false;
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);
            // 
            // btnLocBaoCao
            // 
            this.btnLocBaoCao.BackColor = System.Drawing.Color.DarkOrange;
            this.btnLocBaoCao.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnLocBaoCao.Location = new System.Drawing.Point(100, 120);
            this.btnLocBaoCao.Name = "btnLocBaoCao";
            this.btnLocBaoCao.Size = new System.Drawing.Size(100, 40);
            this.btnLocBaoCao.TabIndex = 1;
            this.btnLocBaoCao.Text = "🔍 Lọc Data";
            this.btnLocBaoCao.UseVisualStyleBackColor = false;
            this.btnLocBaoCao.Click += new System.EventHandler(this.btnLocBaoCao_Click);
            // 
            // cboLocMon
            // 
            this.cboLocMon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocMon.Location = new System.Drawing.Point(100, 72);
            this.cboLocMon.Name = "cboLocMon";
            this.cboLocMon.Size = new System.Drawing.Size(210, 24);
            this.cboLocMon.TabIndex = 2;
            // 
            // cboLocLop
            // 
            this.cboLocLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocLop.Location = new System.Drawing.Point(100, 32);
            this.cboLocLop.Name = "cboLocLop";
            this.cboLocLop.Size = new System.Drawing.Size(210, 24);
            this.cboLocLop.TabIndex = 3;
            // 
            // lblLocMon
            // 
            this.lblLocMon.AutoSize = true;
            this.lblLocMon.Location = new System.Drawing.Point(20, 75);
            this.lblLocMon.Name = "lblLocMon";
            this.lblLocMon.Size = new System.Drawing.Size(70, 16);
            this.lblLocMon.TabIndex = 4;
            this.lblLocMon.Text = "Chọn Môn:";
            // 
            // lblLocLop
            // 
            this.lblLocLop.AutoSize = true;
            this.lblLocLop.Location = new System.Drawing.Point(20, 35);
            this.lblLocLop.Name = "lblLocLop";
            this.lblLocLop.Size = new System.Drawing.Size(67, 16);
            this.lblLocLop.TabIndex = 5;
            this.lblLocLop.Text = "Chọn Lớp:";
            // 
            // frmQuanLyDiem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1032, 644);
            this.Controls.Add(this.groupBoxNhapLieu);
            this.Controls.Add(this.groupBoxBaoCao);
            this.Controls.Add(this.dgvDiem);
            this.Name = "frmQuanLyDiem";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý & Báo Cáo Điểm Sinh Viên";
            this.Load += new System.EventHandler(this.frmQuanLyDiem_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numCC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGK)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCK)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiem)).EndInit();
            this.groupBoxNhapLieu.ResumeLayout(false);
            this.groupBoxNhapLieu.PerformLayout();
            this.groupBoxBaoCao.ResumeLayout(false);
            this.groupBoxBaoCao.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxNhapLieu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblCC;
        private System.Windows.Forms.Label lblGK;
        private System.Windows.Forms.Label lblCK;
        private System.Windows.Forms.TextBox txtMaSV;
        private System.Windows.Forms.ComboBox cbxMonHoc;
        private System.Windows.Forms.NumericUpDown numCC;
        private System.Windows.Forms.NumericUpDown numGK;
        private System.Windows.Forms.NumericUpDown numCK;
        private System.Windows.Forms.Label lblDiemTongKet;
        private System.Windows.Forms.Label lblXepLoai;
        private System.Windows.Forms.Button btnLuuDiem;
        private System.Windows.Forms.Button btnXoaDiem;
        private System.Windows.Forms.Button btnHienTatCa;
        private System.Windows.Forms.GroupBox groupBoxBaoCao;
        private System.Windows.Forms.Label lblLocLop;
        private System.Windows.Forms.Label lblLocMon;
        private System.Windows.Forms.ComboBox cboLocLop;
        private System.Windows.Forms.ComboBox cboLocMon;
        private System.Windows.Forms.Button btnLocBaoCao;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.DataGridView dgvDiem;
    }
}