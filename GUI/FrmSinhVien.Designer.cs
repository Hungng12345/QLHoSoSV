namespace GUI
{
    partial class FrmSinhVien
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
            this.dgvSinhVien = new System.Windows.Forms.DataGridView();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.lblMaSV = new System.Windows.Forms.Label();
            this.txtMaSV = new System.Windows.Forms.TextBox();
            this.lblTenSV = new System.Windows.Forms.Label();
            this.txtTenSV = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dtNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.rbNam = new System.Windows.Forms.RadioButton();
            this.rbNu = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCCCD = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dtNgayCap = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.txtNoiCap = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtDanToc = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTonGiao = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtQueQuan = new System.Windows.Forms.TextBox();
            this.picAnh = new System.Windows.Forms.PictureBox();
            this.btnChonAnh = new System.Windows.Forms.Button();
            this.txtAnh = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.lblHoKhau = new System.Windows.Forms.Label();
            this.txtHoKhau = new System.Windows.Forms.TextBox();
            this.lblTamTru = new System.Windows.Forms.Label();
            this.txtTamTru = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblNguoiThan = new System.Windows.Forms.Label();
            this.txtTenNguoiThan = new System.Windows.Forms.TextBox();
            this.lblSDTNT = new System.Windows.Forms.Label();
            this.txtSDTNT = new System.Windows.Forms.TextBox();
            this.lblNgheNghiepNT = new System.Windows.Forms.Label();
            this.txtNgheNghiepNT = new System.Windows.Forms.TextBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.lblKhoa = new System.Windows.Forms.Label();
            this.cboKhoa = new System.Windows.Forms.ComboBox();
            this.lblLopHT = new System.Windows.Forms.Label();
            this.cboLop = new System.Windows.Forms.ComboBox();
            this.lblChuyenNganh = new System.Windows.Forms.Label();
            this.txtChuyenNganh = new System.Windows.Forms.TextBox();
            this.lblNienKhoaHT = new System.Windows.Forms.Label();
            this.txtNienKhoa = new System.Windows.Forms.TextBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.txtTrangThai = new System.Windows.Forms.TextBox();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.lblHocBong = new System.Windows.Forms.Label();
            this.txtHocBong = new System.Windows.Forms.TextBox();
            this.lblCongNo = new System.Windows.Forms.Label();
            this.txtCongNo = new System.Windows.Forms.TextBox();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.lblBHYT = new System.Windows.Forms.Label();
            this.txtBHYT = new System.Windows.Forms.TextBox();
            this.lblSucKhoe = new System.Windows.Forms.Label();
            this.txtSucKhoe = new System.Windows.Forms.TextBox();
            this.lblNgoaiKhoa = new System.Windows.Forms.Label();
            this.txtNgoaiKhoa = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvSinhVien
            // 
            this.dgvSinhVien.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSinhVien.BackgroundColor = System.Drawing.Color.White;
            this.dgvSinhVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSinhVien.Location = new System.Drawing.Point(12, 382);
            this.dgvSinhVien.Name = "dgvSinhVien";
            this.dgvSinhVien.RowHeadersWidth = 51;
            this.dgvSinhVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSinhVien.Size = new System.Drawing.Size(1176, 250);
            this.dgvSinhVien.TabIndex = 0;
            this.dgvSinhVien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSinhVien_CellClick);
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(910, 42);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(120, 40);
            this.btnThem.TabIndex = 6;
            this.btnThem.Text = "➕ Thêm Mới";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(1050, 42);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(120, 40);
            this.btnSua.TabIndex = 5;
            this.btnSua.Text = "📝 Cập Nhật";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.IndianRed;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(910, 102);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(120, 40);
            this.btnXoa.TabIndex = 4;
            this.btnXoa.Text = "🗑 Xóa Hồ Sơ";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.DarkGray;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(1050, 102);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(120, 40);
            this.btnLamMoi.TabIndex = 3;
            this.btnLamMoi.Text = "🔄 Làm Mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(910, 197);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(180, 30);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.BackColor = System.Drawing.Color.Orange;
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTimKiem.Location = new System.Drawing.Point(1100, 196);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(70, 32);
            this.btnTimKiem.TabIndex = 1;
            this.btnTimKiem.Text = "Tìm";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTimKiem.ForeColor = System.Drawing.Color.Navy;
            this.lblTimKiem.Location = new System.Drawing.Point(907, 172);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(281, 20);
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "🔍 TÌM KIẾM THEO MÃ HOẶC TÊN SV:";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(873, 350);
            this.tabControl1.TabIndex = 7;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.lblMaSV);
            this.tabPage1.Controls.Add(this.txtMaSV);
            this.tabPage1.Controls.Add(this.lblTenSV);
            this.tabPage1.Controls.Add(this.txtTenSV);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.dtNgaySinh);
            this.tabPage1.Controls.Add(this.rbNam);
            this.tabPage1.Controls.Add(this.rbNu);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.txtCCCD);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.dtNgayCap);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.txtNoiCap);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.txtDanToc);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.txtTonGiao);
            this.tabPage1.Controls.Add(this.label7);
            this.tabPage1.Controls.Add(this.txtQueQuan);
            this.tabPage1.Controls.Add(this.picAnh);
            this.tabPage1.Controls.Add(this.btnChonAnh);
            this.tabPage1.Controls.Add(this.txtAnh);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(865, 317);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Cá Nhân";
            // 
            // lblMaSV
            // 
            this.lblMaSV.Location = new System.Drawing.Point(20, 30);
            this.lblMaSV.Name = "lblMaSV";
            this.lblMaSV.Size = new System.Drawing.Size(80, 23);
            this.lblMaSV.TabIndex = 0;
            this.lblMaSV.Text = "Mã SV:";
            // 
            // txtMaSV
            // 
            this.txtMaSV.Location = new System.Drawing.Point(100, 27);
            this.txtMaSV.Name = "txtMaSV";
            this.txtMaSV.Size = new System.Drawing.Size(200, 27);
            this.txtMaSV.TabIndex = 1;
            // 
            // lblTenSV
            // 
            this.lblTenSV.Location = new System.Drawing.Point(20, 75);
            this.lblTenSV.Name = "lblTenSV";
            this.lblTenSV.Size = new System.Drawing.Size(80, 23);
            this.lblTenSV.TabIndex = 2;
            this.lblTenSV.Text = "Họ Tên:";
            // 
            // txtTenSV
            // 
            this.txtTenSV.Location = new System.Drawing.Point(100, 72);
            this.txtTenSV.Name = "txtTenSV";
            this.txtTenSV.Size = new System.Drawing.Size(200, 27);
            this.txtTenSV.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(20, 155);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 4;
            this.label1.Text = "Ngày Sinh:";
            // 
            // dtNgaySinh
            // 
            this.dtNgaySinh.Location = new System.Drawing.Point(126, 151);
            this.dtNgaySinh.Name = "dtNgaySinh";
            this.dtNgaySinh.Size = new System.Drawing.Size(272, 27);
            this.dtNgaySinh.TabIndex = 5;
            // 
            // rbNam
            // 
            this.rbNam.Location = new System.Drawing.Point(100, 115);
            this.rbNam.Name = "rbNam";
            this.rbNam.Size = new System.Drawing.Size(104, 24);
            this.rbNam.TabIndex = 6;
            this.rbNam.Text = "Nam";
            // 
            // rbNu
            // 
            this.rbNu.Location = new System.Drawing.Point(210, 115);
            this.rbNu.Name = "rbNu";
            this.rbNu.Size = new System.Drawing.Size(104, 24);
            this.rbNu.TabIndex = 7;
            this.rbNu.Text = "Nữ";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(20, 205);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 8;
            this.label2.Text = "Số CCCD:";
            // 
            // txtCCCD
            // 
            this.txtCCCD.Location = new System.Drawing.Point(126, 203);
            this.txtCCCD.Name = "txtCCCD";
            this.txtCCCD.Size = new System.Drawing.Size(272, 27);
            this.txtCCCD.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(456, 201);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 10;
            this.label3.Text = "Ngày Cấp:";
            // 
            // dtNgayCap
            // 
            this.dtNgayCap.Location = new System.Drawing.Point(562, 201);
            this.dtNgayCap.Name = "dtNgayCap";
            this.dtNgayCap.Size = new System.Drawing.Size(261, 27);
            this.dtNgayCap.TabIndex = 11;
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(526, 255);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 23);
            this.label5.TabIndex = 12;
            this.label5.Text = "Nơi Cấp:";
            // 
            // txtNoiCap
            // 
            this.txtNoiCap.Location = new System.Drawing.Point(632, 251);
            this.txtNoiCap.Name = "txtNoiCap";
            this.txtNoiCap.Size = new System.Drawing.Size(191, 27);
            this.txtNoiCap.TabIndex = 13;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(20, 255);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 23);
            this.label4.TabIndex = 14;
            this.label4.Text = "Dân Tộc:";
            // 
            // txtDanToc
            // 
            this.txtDanToc.Location = new System.Drawing.Point(120, 252);
            this.txtDanToc.Name = "txtDanToc";
            this.txtDanToc.Size = new System.Drawing.Size(100, 27);
            this.txtDanToc.TabIndex = 15;
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(269, 255);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(100, 23);
            this.label6.TabIndex = 16;
            this.label6.Text = "Tôn Giáo:";
            // 
            // txtTonGiao
            // 
            this.txtTonGiao.Location = new System.Drawing.Point(375, 252);
            this.txtTonGiao.Name = "txtTonGiao";
            this.txtTonGiao.Size = new System.Drawing.Size(100, 27);
            this.txtTonGiao.TabIndex = 17;
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(456, 151);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(100, 23);
            this.label7.TabIndex = 18;
            this.label7.Text = "Quê Quán:";
            // 
            // txtQueQuan
            // 
            this.txtQueQuan.Location = new System.Drawing.Point(562, 151);
            this.txtQueQuan.Name = "txtQueQuan";
            this.txtQueQuan.Size = new System.Drawing.Size(261, 27);
            this.txtQueQuan.TabIndex = 19;
            // 
            // picAnh
            // 
            this.picAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnh.Location = new System.Drawing.Point(692, 14);
            this.picAnh.Name = "picAnh";
            this.picAnh.Size = new System.Drawing.Size(100, 120);
            this.picAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAnh.TabIndex = 20;
            this.picAnh.TabStop = false;
            // 
            // btnChonAnh
            // 
            this.btnChonAnh.Location = new System.Drawing.Point(562, 30);
            this.btnChonAnh.Name = "btnChonAnh";
            this.btnChonAnh.Size = new System.Drawing.Size(91, 52);
            this.btnChonAnh.TabIndex = 21;
            this.btnChonAnh.Text = "Chọn Ảnh";
            this.btnChonAnh.Click += new System.EventHandler(this.btnChonAnh_Click);
            // 
            // txtAnh
            // 
            this.txtAnh.Location = new System.Drawing.Point(0, 0);
            this.txtAnh.Name = "txtAnh";
            this.txtAnh.Size = new System.Drawing.Size(100, 27);
            this.txtAnh.TabIndex = 22;
            this.txtAnh.Visible = false;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.lblHoKhau);
            this.tabPage2.Controls.Add(this.txtHoKhau);
            this.tabPage2.Controls.Add(this.lblTamTru);
            this.tabPage2.Controls.Add(this.txtTamTru);
            this.tabPage2.Controls.Add(this.lblEmail);
            this.tabPage2.Controls.Add(this.txtEmail);
            this.tabPage2.Controls.Add(this.lblSDT);
            this.tabPage2.Controls.Add(this.txtSDT);
            this.tabPage2.Controls.Add(this.lblNguoiThan);
            this.tabPage2.Controls.Add(this.txtTenNguoiThan);
            this.tabPage2.Controls.Add(this.lblSDTNT);
            this.tabPage2.Controls.Add(this.txtSDTNT);
            this.tabPage2.Controls.Add(this.lblNgheNghiepNT);
            this.tabPage2.Controls.Add(this.txtNgheNghiepNT);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(865, 317);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Liên Hệ";
            // 
            // lblHoKhau
            // 
            this.lblHoKhau.Location = new System.Drawing.Point(20, 30);
            this.lblHoKhau.Name = "lblHoKhau";
            this.lblHoKhau.Size = new System.Drawing.Size(175, 23);
            this.lblHoKhau.TabIndex = 0;
            this.lblHoKhau.Text = "Hộ Khẩu Thường Trú:";
            // 
            // txtHoKhau
            // 
            this.txtHoKhau.Location = new System.Drawing.Point(201, 27);
            this.txtHoKhau.Name = "txtHoKhau";
            this.txtHoKhau.Size = new System.Drawing.Size(561, 27);
            this.txtHoKhau.TabIndex = 1;
            // 
            // lblTamTru
            // 
            this.lblTamTru.Location = new System.Drawing.Point(20, 80);
            this.lblTamTru.Name = "lblTamTru";
            this.lblTamTru.Size = new System.Drawing.Size(159, 23);
            this.lblTamTru.TabIndex = 2;
            this.lblTamTru.Text = "Chỗ Ở Hiện Tại:";
            // 
            // txtTamTru
            // 
            this.txtTamTru.Location = new System.Drawing.Point(201, 77);
            this.txtTamTru.Name = "txtTamTru";
            this.txtTamTru.Size = new System.Drawing.Size(561, 27);
            this.txtTamTru.TabIndex = 3;
            // 
            // lblEmail
            // 
            this.lblEmail.Location = new System.Drawing.Point(20, 130);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(154, 23);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "Email Cá Nhân:";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(201, 127);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(197, 27);
            this.txtEmail.TabIndex = 5;
            // 
            // lblSDT
            // 
            this.lblSDT.Location = new System.Drawing.Point(428, 130);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(116, 23);
            this.lblSDT.TabIndex = 6;
            this.lblSDT.Text = "SĐT Sinh Viên:";
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(582, 127);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(180, 27);
            this.txtSDT.TabIndex = 7;
            // 
            // lblNguoiThan
            // 
            this.lblNguoiThan.Location = new System.Drawing.Point(20, 180);
            this.lblNguoiThan.Name = "lblNguoiThan";
            this.lblNguoiThan.Size = new System.Drawing.Size(159, 23);
            this.lblNguoiThan.TabIndex = 8;
            this.lblNguoiThan.Text = "Họ Tên Người Thân:";
            // 
            // txtTenNguoiThan
            // 
            this.txtTenNguoiThan.Location = new System.Drawing.Point(201, 177);
            this.txtTenNguoiThan.Name = "txtTenNguoiThan";
            this.txtTenNguoiThan.Size = new System.Drawing.Size(197, 27);
            this.txtTenNguoiThan.TabIndex = 9;
            // 
            // lblSDTNT
            // 
            this.lblSDTNT.Location = new System.Drawing.Point(20, 230);
            this.lblSDTNT.Name = "lblSDTNT";
            this.lblSDTNT.Size = new System.Drawing.Size(159, 23);
            this.lblSDTNT.TabIndex = 10;
            this.lblSDTNT.Text = "SĐT Người Thân:";
            // 
            // txtSDTNT
            // 
            this.txtSDTNT.Location = new System.Drawing.Point(201, 227);
            this.txtSDTNT.Name = "txtSDTNT";
            this.txtSDTNT.Size = new System.Drawing.Size(197, 27);
            this.txtSDTNT.TabIndex = 11;
            // 
            // lblNgheNghiepNT
            // 
            this.lblNgheNghiepNT.Location = new System.Drawing.Point(428, 180);
            this.lblNgheNghiepNT.Name = "lblNgheNghiepNT";
            this.lblNgheNghiepNT.Size = new System.Drawing.Size(151, 23);
            this.lblNgheNghiepNT.TabIndex = 12;
            this.lblNgheNghiepNT.Text = "Nghề Nghiệp NT:";
            // 
            // txtNgheNghiepNT
            // 
            this.txtNgheNghiepNT.Location = new System.Drawing.Point(582, 176);
            this.txtNgheNghiepNT.Name = "txtNgheNghiepNT";
            this.txtNgheNghiepNT.Size = new System.Drawing.Size(180, 27);
            this.txtNgheNghiepNT.TabIndex = 13;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.lblKhoa);
            this.tabPage3.Controls.Add(this.cboKhoa);
            this.tabPage3.Controls.Add(this.lblLopHT);
            this.tabPage3.Controls.Add(this.cboLop);
            this.tabPage3.Controls.Add(this.lblChuyenNganh);
            this.tabPage3.Controls.Add(this.txtChuyenNganh);
            this.tabPage3.Controls.Add(this.lblNienKhoaHT);
            this.tabPage3.Controls.Add(this.txtNienKhoa);
            this.tabPage3.Controls.Add(this.lblTrangThai);
            this.tabPage3.Controls.Add(this.txtTrangThai);
            this.tabPage3.Location = new System.Drawing.Point(4, 29);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(865, 317);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Học Tập";
            // 
            // lblKhoa
            // 
            this.lblKhoa.Location = new System.Drawing.Point(30, 40);
            this.lblKhoa.Name = "lblKhoa";
            this.lblKhoa.Size = new System.Drawing.Size(137, 23);
            this.lblKhoa.TabIndex = 0;
            this.lblKhoa.Text = "Trực Thuộc Khoa:";
            // 
            // cboKhoa
            // 
            this.cboKhoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhoa.Location = new System.Drawing.Point(174, 37);
            this.cboKhoa.Name = "cboKhoa";
            this.cboKhoa.Size = new System.Drawing.Size(200, 28);
            this.cboKhoa.TabIndex = 1;
            this.cboKhoa.SelectedIndexChanged += new System.EventHandler(this.cboKhoa_SelectedIndexChanged);
            // 
            // lblLopHT
            // 
            this.lblLopHT.Location = new System.Drawing.Point(407, 40);
            this.lblLopHT.Name = "lblLopHT";
            this.lblLopHT.Size = new System.Drawing.Size(111, 23);
            this.lblLopHT.TabIndex = 2;
            this.lblLopHT.Text = "Lớp Sinh Hoạt:";
            // 
            // cboLop
            // 
            this.cboLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLop.Location = new System.Drawing.Point(531, 37);
            this.cboLop.Name = "cboLop";
            this.cboLop.Size = new System.Drawing.Size(180, 28);
            this.cboLop.TabIndex = 3;
            // 
            // lblChuyenNganh
            // 
            this.lblChuyenNganh.Location = new System.Drawing.Point(30, 100);
            this.lblChuyenNganh.Name = "lblChuyenNganh";
            this.lblChuyenNganh.Size = new System.Drawing.Size(137, 23);
            this.lblChuyenNganh.TabIndex = 4;
            this.lblChuyenNganh.Text = "Chuyên Ngành:";
            // 
            // txtChuyenNganh
            // 
            this.txtChuyenNganh.Location = new System.Drawing.Point(174, 97);
            this.txtChuyenNganh.Name = "txtChuyenNganh";
            this.txtChuyenNganh.Size = new System.Drawing.Size(200, 27);
            this.txtChuyenNganh.TabIndex = 5;
            // 
            // lblNienKhoaHT
            // 
            this.lblNienKhoaHT.Location = new System.Drawing.Point(407, 100);
            this.lblNienKhoaHT.Name = "lblNienKhoaHT";
            this.lblNienKhoaHT.Size = new System.Drawing.Size(100, 23);
            this.lblNienKhoaHT.TabIndex = 6;
            this.lblNienKhoaHT.Text = "Niên Khóa:";
            // 
            // txtNienKhoa
            // 
            this.txtNienKhoa.Location = new System.Drawing.Point(531, 96);
            this.txtNienKhoa.Name = "txtNienKhoa";
            this.txtNienKhoa.Size = new System.Drawing.Size(180, 27);
            this.txtNienKhoa.TabIndex = 7;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Location = new System.Drawing.Point(30, 160);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(137, 23);
            this.lblTrangThai.TabIndex = 8;
            this.lblTrangThai.Text = "Trạng Thái Học:";
            // 
            // txtTrangThai
            // 
            this.txtTrangThai.Location = new System.Drawing.Point(174, 157);
            this.txtTrangThai.Name = "txtTrangThai";
            this.txtTrangThai.Size = new System.Drawing.Size(200, 27);
            this.txtTrangThai.TabIndex = 9;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.lblHocBong);
            this.tabPage4.Controls.Add(this.txtHocBong);
            this.tabPage4.Controls.Add(this.lblCongNo);
            this.tabPage4.Controls.Add(this.txtCongNo);
            this.tabPage4.Location = new System.Drawing.Point(4, 29);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(865, 317);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Tài Chính";
            // 
            // lblHocBong
            // 
            this.lblHocBong.Location = new System.Drawing.Point(40, 60);
            this.lblHocBong.Name = "lblHocBong";
            this.lblHocBong.Size = new System.Drawing.Size(148, 23);
            this.lblHocBong.TabIndex = 0;
            this.lblHocBong.Text = "Mức Học Bổng (VNĐ):";
            // 
            // txtHocBong
            // 
            this.txtHocBong.Location = new System.Drawing.Point(210, 57);
            this.txtHocBong.Name = "txtHocBong";
            this.txtHocBong.Size = new System.Drawing.Size(200, 27);
            this.txtHocBong.TabIndex = 1;
            // 
            // lblCongNo
            // 
            this.lblCongNo.Location = new System.Drawing.Point(40, 120);
            this.lblCongNo.Name = "lblCongNo";
            this.lblCongNo.Size = new System.Drawing.Size(164, 23);
            this.lblCongNo.TabIndex = 2;
            this.lblCongNo.Text = "Công Nợ Học Phí (VNĐ):";
            // 
            // txtCongNo
            // 
            this.txtCongNo.Location = new System.Drawing.Point(210, 116);
            this.txtCongNo.Name = "txtCongNo";
            this.txtCongNo.Size = new System.Drawing.Size(200, 27);
            this.txtCongNo.TabIndex = 3;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.lblBHYT);
            this.tabPage5.Controls.Add(this.txtBHYT);
            this.tabPage5.Controls.Add(this.lblSucKhoe);
            this.tabPage5.Controls.Add(this.txtSucKhoe);
            this.tabPage5.Controls.Add(this.lblNgoaiKhoa);
            this.tabPage5.Controls.Add(this.txtNgoaiKhoa);
            this.tabPage5.Location = new System.Drawing.Point(4, 29);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Size = new System.Drawing.Size(865, 317);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "Y Tế Khám Sức Khỏe";
            // 
            // lblBHYT
            // 
            this.lblBHYT.Location = new System.Drawing.Point(40, 50);
            this.lblBHYT.Name = "lblBHYT";
            this.lblBHYT.Size = new System.Drawing.Size(134, 23);
            this.lblBHYT.TabIndex = 0;
            this.lblBHYT.Text = "Mã Thẻ BHYT:";
            // 
            // txtBHYT
            // 
            this.txtBHYT.Location = new System.Drawing.Point(180, 47);
            this.txtBHYT.Name = "txtBHYT";
            this.txtBHYT.Size = new System.Drawing.Size(200, 27);
            this.txtBHYT.TabIndex = 1;
            // 
            // lblSucKhoe
            // 
            this.lblSucKhoe.Location = new System.Drawing.Point(420, 50);
            this.lblSucKhoe.Name = "lblSucKhoe";
            this.lblSucKhoe.Size = new System.Drawing.Size(172, 23);
            this.lblSucKhoe.TabIndex = 2;
            this.lblSucKhoe.Text = "Phân Loại Sức Khỏe:";
            // 
            // txtSucKhoe
            // 
            this.txtSucKhoe.Location = new System.Drawing.Point(598, 46);
            this.txtSucKhoe.Name = "txtSucKhoe";
            this.txtSucKhoe.Size = new System.Drawing.Size(120, 27);
            this.txtSucKhoe.TabIndex = 3;
            // 
            // lblNgoaiKhoa
            // 
            this.lblNgoaiKhoa.Location = new System.Drawing.Point(40, 110);
            this.lblNgoaiKhoa.Name = "lblNgoaiKhoa";
            this.lblNgoaiKhoa.Size = new System.Drawing.Size(134, 23);
            this.lblNgoaiKhoa.TabIndex = 4;
            this.lblNgoaiKhoa.Text = "Ghi Chú Bệnh Lý:";
            // 
            // txtNgoaiKhoa
            // 
            this.txtNgoaiKhoa.Location = new System.Drawing.Point(180, 107);
            this.txtNgoaiKhoa.Name = "txtNgoaiKhoa";
            this.txtNgoaiKhoa.Size = new System.Drawing.Size(538, 27);
            this.txtNgoaiKhoa.TabIndex = 5;
            // 
            // FrmSinhVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1258, 644);
            this.Controls.Add(this.lblTimKiem);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.dgvSinhVien);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmSinhVien";
            this.Text = "Hồ Sơ Sinh Viên";
            this.Load += new System.EventHandler(this.FrmSinhVien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.tabPage5.ResumeLayout(false);
            this.tabPage5.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSinhVien;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.TabControl tabControl1;

        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label lblMaSV; private System.Windows.Forms.TextBox txtMaSV;
        private System.Windows.Forms.Label lblTenSV; private System.Windows.Forms.TextBox txtTenSV;
        private System.Windows.Forms.Label label1; private System.Windows.Forms.DateTimePicker dtNgaySinh;
        private System.Windows.Forms.RadioButton rbNam; private System.Windows.Forms.RadioButton rbNu;
        private System.Windows.Forms.Label label2; private System.Windows.Forms.TextBox txtCCCD;
        private System.Windows.Forms.Label label3; private System.Windows.Forms.DateTimePicker dtNgayCap;
        private System.Windows.Forms.Label label5; private System.Windows.Forms.TextBox txtNoiCap;
        private System.Windows.Forms.Label label4; private System.Windows.Forms.TextBox txtDanToc;
        private System.Windows.Forms.Label label6; private System.Windows.Forms.TextBox txtTonGiao;
        private System.Windows.Forms.Label label7; private System.Windows.Forms.TextBox txtQueQuan;
        private System.Windows.Forms.PictureBox picAnh; private System.Windows.Forms.Button btnChonAnh; private System.Windows.Forms.TextBox txtAnh;

        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label lblHoKhau; private System.Windows.Forms.TextBox txtHoKhau;
        private System.Windows.Forms.Label lblTamTru; private System.Windows.Forms.TextBox txtTamTru;
        private System.Windows.Forms.Label lblEmail; private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblSDT; private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblNguoiThan; private System.Windows.Forms.TextBox txtTenNguoiThan;
        private System.Windows.Forms.Label lblNgheNghiepNT; private System.Windows.Forms.TextBox txtNgheNghiepNT;
        private System.Windows.Forms.Label lblSDTNT; private System.Windows.Forms.TextBox txtSDTNT;

        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label lblKhoa; private System.Windows.Forms.ComboBox cboKhoa;
        private System.Windows.Forms.Label lblLopHT; private System.Windows.Forms.ComboBox cboLop;
        private System.Windows.Forms.Label lblChuyenNganh; private System.Windows.Forms.TextBox txtChuyenNganh;
        private System.Windows.Forms.Label lblNienKhoaHT; private System.Windows.Forms.TextBox txtNienKhoa;
        private System.Windows.Forms.Label lblTrangThai; private System.Windows.Forms.TextBox txtTrangThai;

        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.Label lblHocBong; private System.Windows.Forms.TextBox txtHocBong;
        private System.Windows.Forms.Label lblCongNo; private System.Windows.Forms.TextBox txtCongNo;

        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.Label lblBHYT; private System.Windows.Forms.TextBox txtBHYT;
        private System.Windows.Forms.Label lblSucKhoe; private System.Windows.Forms.TextBox txtSucKhoe;
        private System.Windows.Forms.Label lblNgoaiKhoa; private System.Windows.Forms.TextBox txtNgoaiKhoa;
    }
}