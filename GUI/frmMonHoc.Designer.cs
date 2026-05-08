namespace GUI
{
    partial class frmMonHoc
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.numTinChi = new System.Windows.Forms.NumericUpDown();
            this.cboKhoa = new System.Windows.Forms.ComboBox();
            this.txtTenMon = new System.Windows.Forms.TextBox();
            this.txtMaMon = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvMonHoc = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTinChi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonHoc)).BeginInit();
            this.SuspendLayout();

            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.btnHuy);
            this.groupBox1.Controls.Add(this.btnLuu);
            this.groupBox1.Controls.Add(this.btnXoa);
            this.groupBox1.Controls.Add(this.btnSua);
            this.groupBox1.Controls.Add(this.btnThem);
            this.groupBox1.Controls.Add(this.numTinChi);
            this.groupBox1.Controls.Add(this.cboKhoa);
            this.groupBox1.Controls.Add(this.txtTenMon);
            this.groupBox1.Controls.Add(this.txtMaMon);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(20, 20);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(960, 200);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "QUẢN LÝ THÔNG TIN MÔN HỌC";

            this.btnHuy.BackColor = System.Drawing.Color.Silver; this.btnHuy.Location = new System.Drawing.Point(620, 140); this.btnHuy.Name = "btnHuy"; this.btnHuy.Size = new System.Drawing.Size(100, 40); this.btnHuy.TabIndex = 10; this.btnHuy.Text = "Hủy Bỏ"; this.btnHuy.UseVisualStyleBackColor = false; this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            this.btnLuu.BackColor = System.Drawing.Color.MediumSeaGreen; this.btnLuu.ForeColor = System.Drawing.Color.White; this.btnLuu.Location = new System.Drawing.Point(500, 140); this.btnLuu.Name = "btnLuu"; this.btnLuu.Size = new System.Drawing.Size(100, 40); this.btnLuu.TabIndex = 9; this.btnLuu.Text = "Lưu Lại"; this.btnLuu.UseVisualStyleBackColor = false; this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            this.btnXoa.BackColor = System.Drawing.Color.IndianRed; this.btnXoa.ForeColor = System.Drawing.Color.White; this.btnXoa.Location = new System.Drawing.Point(380, 140); this.btnXoa.Name = "btnXoa"; this.btnXoa.Size = new System.Drawing.Size(100, 40); this.btnXoa.TabIndex = 8; this.btnXoa.Text = "Xóa"; this.btnXoa.UseVisualStyleBackColor = false; this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.btnSua.BackColor = System.Drawing.Color.DodgerBlue; this.btnSua.ForeColor = System.Drawing.Color.White; this.btnSua.Location = new System.Drawing.Point(260, 140); this.btnSua.Name = "btnSua"; this.btnSua.Size = new System.Drawing.Size(100, 40); this.btnSua.TabIndex = 7; this.btnSua.Text = "Sửa Môn"; this.btnSua.UseVisualStyleBackColor = false; this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            this.btnThem.BackColor = System.Drawing.Color.Orange; this.btnThem.Location = new System.Drawing.Point(140, 140); this.btnThem.Name = "btnThem"; this.btnThem.Size = new System.Drawing.Size(100, 40); this.btnThem.TabIndex = 6; this.btnThem.Text = "Thêm Mới"; this.btnThem.UseVisualStyleBackColor = false; this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.numTinChi.Location = new System.Drawing.Point(740, 45); this.numTinChi.Maximum = new decimal(new int[] { 10, 0, 0, 0 }); this.numTinChi.Minimum = new decimal(new int[] { 1, 0, 0, 0 }); this.numTinChi.Name = "numTinChi"; this.numTinChi.Size = new System.Drawing.Size(100, 30); this.numTinChi.TabIndex = 5; this.numTinChi.Value = new decimal(new int[] { 3, 0, 0, 0 });
            this.cboKhoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboKhoa.FormattingEnabled = true; this.cboKhoa.Location = new System.Drawing.Point(140, 90); this.cboKhoa.Name = "cboKhoa"; this.cboKhoa.Size = new System.Drawing.Size(220, 31); this.cboKhoa.TabIndex = 11;
            this.txtTenMon.Location = new System.Drawing.Point(400, 45); this.txtTenMon.Name = "txtTenMon"; this.txtTenMon.Size = new System.Drawing.Size(220, 30); this.txtTenMon.TabIndex = 4;
            this.txtMaMon.Location = new System.Drawing.Point(140, 45); this.txtMaMon.Name = "txtMaMon"; this.txtMaMon.Size = new System.Drawing.Size(140, 30); this.txtMaMon.TabIndex = 3;

            this.label4.AutoSize = true; this.label4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))); this.label4.Location = new System.Drawing.Point(40, 93); this.label4.Name = "label4"; this.label4.Size = new System.Drawing.Size(105, 23); this.label4.TabIndex = 12; this.label4.Text = "Thuộc Khoa:";
            this.label3.AutoSize = true; this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))); this.label3.Location = new System.Drawing.Point(650, 48); this.label3.Name = "label3"; this.label3.Size = new System.Drawing.Size(86, 23); this.label3.TabIndex = 2; this.label3.Text = "Số tín chỉ:";
            this.label2.AutoSize = true; this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))); this.label2.Location = new System.Drawing.Point(310, 48); this.label2.Name = "label2"; this.label2.Size = new System.Drawing.Size(80, 23); this.label2.TabIndex = 1; this.label2.Text = "Tên môn:";
            this.label1.AutoSize = true; this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))); this.label1.Location = new System.Drawing.Point(40, 48); this.label1.Name = "label1"; this.label1.Size = new System.Drawing.Size(78, 23); this.label1.TabIndex = 0; this.label1.Text = "Mã môn:";

            this.dgvMonHoc.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMonHoc.BackgroundColor = System.Drawing.Color.White;
            this.dgvMonHoc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMonHoc.Location = new System.Drawing.Point(20, 240);
            this.dgvMonHoc.Name = "dgvMonHoc";
            this.dgvMonHoc.ReadOnly = true;
            this.dgvMonHoc.RowHeadersWidth = 51;
            this.dgvMonHoc.RowTemplate.Height = 24;
            this.dgvMonHoc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMonHoc.Size = new System.Drawing.Size(960, 340);
            this.dgvMonHoc.TabIndex = 1;
            this.dgvMonHoc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMonHoc_CellClick);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.dgvMonHoc);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmMonHoc";
            this.Text = "Quản Lý Môn Học";
            this.WindowState = System.Windows.Forms.FormWindowState.Normal;
            this.Load += new System.EventHandler(this.frmMonHoc_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTinChi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonHoc)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.NumericUpDown numTinChi;
        private System.Windows.Forms.ComboBox cboKhoa;
        private System.Windows.Forms.TextBox txtTenMon;
        private System.Windows.Forms.TextBox txtMaMon;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvMonHoc;
    }
}