namespace GUI
{
    partial class frmKhoaLop
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dgvKhoa = new System.Windows.Forms.DataGridView();
            this.groupBoxKhoa = new System.Windows.Forms.GroupBox();
            this.btnLamMoiKhoa = new System.Windows.Forms.Button();
            this.btnXoaKhoa = new System.Windows.Forms.Button();
            this.btnLuuKhoa = new System.Windows.Forms.Button();
            this.txtTenKhoa = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMaKhoa = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtVanPhongKhoa = new System.Windows.Forms.TextBox();
            this.lblVanPhong = new System.Windows.Forms.Label();
            this.txtSDTKhoa = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtTimKiemKhoa = new System.Windows.Forms.TextBox();
            this.lblTimKiemKhoa = new System.Windows.Forms.Label();
            this.dgvLop = new System.Windows.Forms.DataGridView();
            this.lblLopCuaKhoa = new System.Windows.Forms.Label();
            this.groupBoxLop = new System.Windows.Forms.GroupBox();
            this.btnLamMoiLop = new System.Windows.Forms.Button();
            this.btnXoaLop = new System.Windows.Forms.Button();
            this.btnLuuLop = new System.Windows.Forms.Button();
            this.txtTenLop = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtMaLop = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhoa)).BeginInit();
            this.groupBoxKhoa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLop)).BeginInit();
            this.groupBoxLop.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.dgvKhoa);
            this.splitContainer1.Panel1.Controls.Add(this.groupBoxKhoa);
            this.splitContainer1.Panel1.Padding = new System.Windows.Forms.Padding(10);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.dgvLop);
            this.splitContainer1.Panel2.Controls.Add(this.lblLopCuaKhoa);
            this.splitContainer1.Panel2.Controls.Add(this.groupBoxLop);
            this.splitContainer1.Panel2.Padding = new System.Windows.Forms.Padding(10);
            this.splitContainer1.Size = new System.Drawing.Size(1100, 600);
            this.splitContainer1.SplitterDistance = 499;
            this.splitContainer1.TabIndex = 0;
            // 
            // dgvKhoa
            // 
            this.dgvKhoa.BackgroundColor = System.Drawing.Color.White;
            this.dgvKhoa.ColumnHeadersHeight = 29;
            this.dgvKhoa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKhoa.Location = new System.Drawing.Point(10, 250);
            this.dgvKhoa.Name = "dgvKhoa";
            this.dgvKhoa.ReadOnly = true;
            this.dgvKhoa.RowHeadersWidth = 51;
            this.dgvKhoa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKhoa.Size = new System.Drawing.Size(479, 340);
            this.dgvKhoa.TabIndex = 0;
            this.dgvKhoa.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKhoa_CellClick);
            // 
            // groupBoxKhoa
            // 
            this.groupBoxKhoa.Controls.Add(this.btnLamMoiKhoa);
            this.groupBoxKhoa.Controls.Add(this.btnXoaKhoa);
            this.groupBoxKhoa.Controls.Add(this.btnLuuKhoa);
            this.groupBoxKhoa.Controls.Add(this.txtTenKhoa);
            this.groupBoxKhoa.Controls.Add(this.label2);
            this.groupBoxKhoa.Controls.Add(this.txtMaKhoa);
            this.groupBoxKhoa.Controls.Add(this.label1);
            this.groupBoxKhoa.Controls.Add(this.txtVanPhongKhoa);
            this.groupBoxKhoa.Controls.Add(this.lblVanPhong);
            this.groupBoxKhoa.Controls.Add(this.txtSDTKhoa);
            this.groupBoxKhoa.Controls.Add(this.lblSDT);
            this.groupBoxKhoa.Controls.Add(this.txtTimKiemKhoa);
            this.groupBoxKhoa.Controls.Add(this.lblTimKiemKhoa);
            this.groupBoxKhoa.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxKhoa.Location = new System.Drawing.Point(10, 10);
            this.groupBoxKhoa.Name = "groupBoxKhoa";
            this.groupBoxKhoa.Size = new System.Drawing.Size(479, 240);
            this.groupBoxKhoa.TabIndex = 1;
            this.groupBoxKhoa.TabStop = false;
            this.groupBoxKhoa.Text = "🏢 DANH MỤC KHOA";
            // 
            // btnLamMoiKhoa
            // 
            this.btnLamMoiKhoa.Location = new System.Drawing.Point(320, 160);
            this.btnLamMoiKhoa.Name = "btnLamMoiKhoa";
            this.btnLamMoiKhoa.Size = new System.Drawing.Size(100, 35);
            this.btnLamMoiKhoa.TabIndex = 0;
            this.btnLamMoiKhoa.Text = "🔄 Làm mới";
            this.btnLamMoiKhoa.Click += new System.EventHandler(this.btnLamMoiKhoa_Click);
            // 
            // btnXoaKhoa
            // 
            this.btnXoaKhoa.BackColor = System.Drawing.Color.IndianRed;
            this.btnXoaKhoa.ForeColor = System.Drawing.Color.White;
            this.btnXoaKhoa.Location = new System.Drawing.Point(220, 160);
            this.btnXoaKhoa.Name = "btnXoaKhoa";
            this.btnXoaKhoa.Size = new System.Drawing.Size(90, 35);
            this.btnXoaKhoa.TabIndex = 1;
            this.btnXoaKhoa.Text = "🗑 Xóa";
            this.btnXoaKhoa.UseVisualStyleBackColor = false;
            this.btnXoaKhoa.Click += new System.EventHandler(this.btnXoaKhoa_Click);
            // 
            // btnLuuKhoa
            // 
            this.btnLuuKhoa.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnLuuKhoa.ForeColor = System.Drawing.Color.White;
            this.btnLuuKhoa.Location = new System.Drawing.Point(120, 160);
            this.btnLuuKhoa.Name = "btnLuuKhoa";
            this.btnLuuKhoa.Size = new System.Drawing.Size(94, 35);
            this.btnLuuKhoa.TabIndex = 2;
            this.btnLuuKhoa.Text = "💾 Lưu";
            this.btnLuuKhoa.UseVisualStyleBackColor = false;
            this.btnLuuKhoa.Click += new System.EventHandler(this.btnLuuKhoa_Click);
            // 
            // txtTenKhoa
            // 
            this.txtTenKhoa.Location = new System.Drawing.Point(120, 62);
            this.txtTenKhoa.Name = "txtTenKhoa";
            this.txtTenKhoa.Size = new System.Drawing.Size(300, 22);
            this.txtTenKhoa.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Tên Khoa:";
            // 
            // txtMaKhoa
            // 
            this.txtMaKhoa.Location = new System.Drawing.Point(120, 32);
            this.txtMaKhoa.Name = "txtMaKhoa";
            this.txtMaKhoa.Size = new System.Drawing.Size(300, 22);
            this.txtMaKhoa.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Mã Khoa:";
            // 
            // txtVanPhongKhoa
            // 
            this.txtVanPhongKhoa.Location = new System.Drawing.Point(120, 92);
            this.txtVanPhongKhoa.Name = "txtVanPhongKhoa";
            this.txtVanPhongKhoa.Size = new System.Drawing.Size(300, 22);
            this.txtVanPhongKhoa.TabIndex = 7;
            // 
            // lblVanPhong
            // 
            this.lblVanPhong.AutoSize = true;
            this.lblVanPhong.Location = new System.Drawing.Point(15, 95);
            this.lblVanPhong.Name = "lblVanPhong";
            this.lblVanPhong.Size = new System.Drawing.Size(75, 16);
            this.lblVanPhong.TabIndex = 8;
            this.lblVanPhong.Text = "Văn phòng:";
            // 
            // txtSDTKhoa
            // 
            this.txtSDTKhoa.Location = new System.Drawing.Point(120, 122);
            this.txtSDTKhoa.Name = "txtSDTKhoa";
            this.txtSDTKhoa.Size = new System.Drawing.Size(300, 22);
            this.txtSDTKhoa.TabIndex = 9;
            // 
            // lblSDT
            // 
            this.lblSDT.AutoSize = true;
            this.lblSDT.Location = new System.Drawing.Point(15, 125);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(71, 16);
            this.lblSDT.TabIndex = 10;
            this.lblSDT.Text = "SĐT Khoa:";
            // 
            // txtTimKiemKhoa
            // 
            this.txtTimKiemKhoa.Location = new System.Drawing.Point(120, 207);
            this.txtTimKiemKhoa.Name = "txtTimKiemKhoa";
            this.txtTimKiemKhoa.Size = new System.Drawing.Size(300, 22);
            this.txtTimKiemKhoa.TabIndex = 11;
            this.txtTimKiemKhoa.TextChanged += new System.EventHandler(this.txtTimKiemKhoa_TextChanged);
            // 
            // lblTimKiemKhoa
            // 
            this.lblTimKiemKhoa.AutoSize = true;
            this.lblTimKiemKhoa.Location = new System.Drawing.Point(15, 210);
            this.lblTimKiemKhoa.Name = "lblTimKiemKhoa";
            this.lblTimKiemKhoa.Size = new System.Drawing.Size(80, 16);
            this.lblTimKiemKhoa.TabIndex = 12;
            this.lblTimKiemKhoa.Text = "🔍 Tìm kiếm:";
            // 
            // dgvLop
            // 
            this.dgvLop.BackgroundColor = System.Drawing.Color.White;
            this.dgvLop.ColumnHeadersHeight = 29;
            this.dgvLop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLop.Location = new System.Drawing.Point(10, 190);
            this.dgvLop.Name = "dgvLop";
            this.dgvLop.ReadOnly = true;
            this.dgvLop.RowHeadersWidth = 51;
            this.dgvLop.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLop.Size = new System.Drawing.Size(577, 400);
            this.dgvLop.TabIndex = 0;
            this.dgvLop.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLop_CellClick);
            // 
            // lblLopCuaKhoa
            // 
            this.lblLopCuaKhoa.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLopCuaKhoa.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblLopCuaKhoa.ForeColor = System.Drawing.Color.Navy;
            this.lblLopCuaKhoa.Location = new System.Drawing.Point(10, 160);
            this.lblLopCuaKhoa.Name = "lblLopCuaKhoa";
            this.lblLopCuaKhoa.Size = new System.Drawing.Size(577, 30);
            this.lblLopCuaKhoa.TabIndex = 1;
            this.lblLopCuaKhoa.Text = "Danh sách Lớp (Vui lòng chọn Khoa)";
            this.lblLopCuaKhoa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBoxLop
            // 
            this.groupBoxLop.Controls.Add(this.btnLamMoiLop);
            this.groupBoxLop.Controls.Add(this.btnXoaLop);
            this.groupBoxLop.Controls.Add(this.btnLuuLop);
            this.groupBoxLop.Controls.Add(this.txtTenLop);
            this.groupBoxLop.Controls.Add(this.label3);
            this.groupBoxLop.Controls.Add(this.txtMaLop);
            this.groupBoxLop.Controls.Add(this.label4);
            this.groupBoxLop.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxLop.Location = new System.Drawing.Point(10, 10);
            this.groupBoxLop.Name = "groupBoxLop";
            this.groupBoxLop.Size = new System.Drawing.Size(577, 150);
            this.groupBoxLop.TabIndex = 2;
            this.groupBoxLop.TabStop = false;
            this.groupBoxLop.Text = "🎓 DANH MỤC LỚP HỌC";
            // 
            // btnLamMoiLop
            // 
            this.btnLamMoiLop.Location = new System.Drawing.Point(300, 100);
            this.btnLamMoiLop.Name = "btnLamMoiLop";
            this.btnLamMoiLop.Size = new System.Drawing.Size(100, 35);
            this.btnLamMoiLop.TabIndex = 0;
            this.btnLamMoiLop.Text = "🔄 Làm mới";
            this.btnLamMoiLop.Click += new System.EventHandler(this.btnLamMoiLop_Click);
            // 
            // btnXoaLop
            // 
            this.btnXoaLop.BackColor = System.Drawing.Color.IndianRed;
            this.btnXoaLop.ForeColor = System.Drawing.Color.White;
            this.btnXoaLop.Location = new System.Drawing.Point(200, 100);
            this.btnXoaLop.Name = "btnXoaLop";
            this.btnXoaLop.Size = new System.Drawing.Size(90, 35);
            this.btnXoaLop.TabIndex = 1;
            this.btnXoaLop.Text = "🗑 Xóa Lớp";
            this.btnXoaLop.UseVisualStyleBackColor = false;
            this.btnXoaLop.Click += new System.EventHandler(this.btnXoaLop_Click);
            // 
            // btnLuuLop
            // 
            this.btnLuuLop.BackColor = System.Drawing.Color.SeaGreen;
            this.btnLuuLop.ForeColor = System.Drawing.Color.White;
            this.btnLuuLop.Location = new System.Drawing.Point(100, 100);
            this.btnLuuLop.Name = "btnLuuLop";
            this.btnLuuLop.Size = new System.Drawing.Size(90, 35);
            this.btnLuuLop.TabIndex = 2;
            this.btnLuuLop.Text = "💾 Lưu Lớp";
            this.btnLuuLop.UseVisualStyleBackColor = false;
            this.btnLuuLop.Click += new System.EventHandler(this.btnLuuLop_Click);
            // 
            // txtTenLop
            // 
            this.txtTenLop.Location = new System.Drawing.Point(100, 62);
            this.txtTenLop.Name = "txtTenLop";
            this.txtTenLop.Size = new System.Drawing.Size(350, 22);
            this.txtTenLop.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 65);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Tên Lớp:";
            // 
            // txtMaLop
            // 
            this.txtMaLop.Location = new System.Drawing.Point(100, 32);
            this.txtMaLop.Name = "txtMaLop";
            this.txtMaLop.Size = new System.Drawing.Size(350, 22);
            this.txtMaLop.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 35);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "Mã Lớp:";
            // 
            // frmKhoaLop
            // 
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.splitContainer1);
            this.Name = "frmKhoaLop";
            this.Text = "QUẢN LÝ TỔNG HỢP KHOA & LỚP";
            this.Load += new System.EventHandler(this.frmKhoaLop_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhoa)).EndInit();
            this.groupBoxKhoa.ResumeLayout(false);
            this.groupBoxKhoa.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLop)).EndInit();
            this.groupBoxLop.ResumeLayout(false);
            this.groupBoxLop.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBoxKhoa;
        private System.Windows.Forms.DataGridView dgvKhoa;
        private System.Windows.Forms.TextBox txtTenKhoa;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMaKhoa;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtVanPhongKhoa;
        private System.Windows.Forms.Label lblVanPhong;
        private System.Windows.Forms.TextBox txtSDTKhoa;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txtTimKiemKhoa;
        private System.Windows.Forms.Label lblTimKiemKhoa;
        private System.Windows.Forms.Button btnLamMoiKhoa;
        private System.Windows.Forms.Button btnXoaKhoa;
        private System.Windows.Forms.Button btnLuuKhoa;
        private System.Windows.Forms.GroupBox groupBoxLop;
        private System.Windows.Forms.Label lblLopCuaKhoa;
        private System.Windows.Forms.DataGridView dgvLop;
        private System.Windows.Forms.TextBox txtTenLop;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtMaLop;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnLamMoiLop;
        private System.Windows.Forms.Button btnXoaLop;
        private System.Windows.Forms.Button btnLuuLop;
    }
}