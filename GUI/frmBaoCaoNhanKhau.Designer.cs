namespace GUI
{
    partial class frmBaoCaoNhanKhau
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabVungMien = new System.Windows.Forms.TabPage();
            this.chartVungMien = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvVungMien = new System.Windows.Forms.DataGridView();
            this.tabYTe = new System.Windows.Forms.TabPage();
            this.dgvYTe = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtTimKiemYTe = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTongYTe = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabVungMien.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartVungMien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVungMien)).BeginInit();
            this.tabYTe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYTe)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabVungMien);
            this.tabControl1.Controls.Add(this.tabYTe);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Arial", 10F);
            this.tabControl1.Location = new System.Drawing.Point(0, 60);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(980, 520);
            this.tabControl1.TabIndex = 0;
            // 
            // tabVungMien
            // 
            this.tabVungMien.Controls.Add(this.chartVungMien);
            this.tabVungMien.Controls.Add(this.dgvVungMien);
            this.tabVungMien.Location = new System.Drawing.Point(4, 28);
            this.tabVungMien.Name = "tabVungMien";
            this.tabVungMien.Padding = new System.Windows.Forms.Padding(3);
            this.tabVungMien.Size = new System.Drawing.Size(972, 488);
            this.tabVungMien.TabIndex = 0;
            this.tabVungMien.Text = "🗺️ Thống kê Vùng Miền";
            this.tabVungMien.UseVisualStyleBackColor = true;
            // 
            // chartVungMien
            // 
            chartArea1.Name = "ChartArea1";
            this.chartVungMien.ChartAreas.Add(chartArea1);
            this.chartVungMien.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chartVungMien.Legends.Add(legend1);
            this.chartVungMien.Location = new System.Drawing.Point(403, 3);
            this.chartVungMien.Name = "chartVungMien";
            this.chartVungMien.Size = new System.Drawing.Size(566, 482);
            this.chartVungMien.TabIndex = 0;
            this.chartVungMien.Click += new System.EventHandler(this.chartVungMien_Click);
            // 
            // dgvVungMien
            // 
            this.dgvVungMien.AllowUserToAddRows = false;
            this.dgvVungMien.BackgroundColor = System.Drawing.Color.White;
            this.dgvVungMien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVungMien.Dock = System.Windows.Forms.DockStyle.Left;
            this.dgvVungMien.Location = new System.Drawing.Point(3, 3);
            this.dgvVungMien.Name = "dgvVungMien";
            this.dgvVungMien.ReadOnly = true;
            this.dgvVungMien.RowHeadersWidth = 51;
            this.dgvVungMien.Size = new System.Drawing.Size(400, 482);
            this.dgvVungMien.TabIndex = 1;
            // 
            // tabYTe
            // 
            this.tabYTe.Controls.Add(this.dgvYTe);
            this.tabYTe.Controls.Add(this.groupBox1);
            this.tabYTe.Controls.Add(this.lblTongYTe);
            this.tabYTe.Location = new System.Drawing.Point(4, 28);
            this.tabYTe.Name = "tabYTe";
            this.tabYTe.Padding = new System.Windows.Forms.Padding(3);
            this.tabYTe.Size = new System.Drawing.Size(972, 488);
            this.tabYTe.TabIndex = 1;
            this.tabYTe.Text = "🏥 Danh sách Cảnh báo Y Tế";
            this.tabYTe.UseVisualStyleBackColor = true;
            // 
            // dgvYTe
            // 
            this.dgvYTe.AllowUserToAddRows = false;
            this.dgvYTe.BackgroundColor = System.Drawing.Color.White;
            this.dgvYTe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvYTe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvYTe.Location = new System.Drawing.Point(3, 73);
            this.dgvYTe.Name = "dgvYTe";
            this.dgvYTe.ReadOnly = true;
            this.dgvYTe.RowHeadersWidth = 51;
            this.dgvYTe.Size = new System.Drawing.Size(966, 382);
            this.dgvYTe.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtTimKiemYTe);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(966, 70);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tìm kiếm nhanh";
            // 
            // txtTimKiemYTe
            // 
            this.txtTimKiemYTe.Location = new System.Drawing.Point(200, 27);
            this.txtTimKiemYTe.Name = "txtTimKiemYTe";
            this.txtTimKiemYTe.Size = new System.Drawing.Size(250, 27);
            this.txtTimKiemYTe.TabIndex = 0;
            this.txtTimKiemYTe.TextChanged += new System.EventHandler(this.txtTimKiemYTe_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(178, 19);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nhập Tên hoặc Mã SV:";
            // 
            // lblTongYTe
            // 
            this.lblTongYTe.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTongYTe.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblTongYTe.ForeColor = System.Drawing.Color.Red;
            this.lblTongYTe.Location = new System.Drawing.Point(3, 455);
            this.lblTongYTe.Name = "lblTongYTe";
            this.lblTongYTe.Size = new System.Drawing.Size(966, 30);
            this.lblTongYTe.TabIndex = 2;
            this.lblTongYTe.Text = "Có 0 sinh viên cần lưu ý";
            this.lblTongYTe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.label2);
            this.panelTop.Controls.Add(this.btnXuatExcel);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(980, 60);
            this.panelTop.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Navy;
            this.label2.Location = new System.Drawing.Point(12, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(565, 37);
            this.label2.TabIndex = 0;
            this.label2.Text = "BÁO CÁO NHÂN KHẨU & Y TẾ TRƯỜNG HỌC";
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXuatExcel.BackColor = System.Drawing.Color.ForestGreen;
            this.btnXuatExcel.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnXuatExcel.ForeColor = System.Drawing.Color.White;
            this.btnXuatExcel.Location = new System.Drawing.Point(820, 12);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(140, 40);
            this.btnXuatExcel.TabIndex = 1;
            this.btnXuatExcel.Text = "📗 Xuất Excel Tổng";
            this.btnXuatExcel.UseVisualStyleBackColor = false;
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);
            // 
            // frmBaoCaoNhanKhau
            // 
            this.ClientSize = new System.Drawing.Size(980, 580);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panelTop);
            this.Name = "frmBaoCaoNhanKhau";
            this.Text = "BÁO CÁO NHÂN KHẨU & Y TẾ";
            this.Load += new System.EventHandler(this.frmBaoCaoNhanKhau_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabVungMien.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartVungMien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVungMien)).EndInit();
            this.tabYTe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvYTe)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabVungMien;
        private System.Windows.Forms.TabPage tabYTe;
        private System.Windows.Forms.DataGridView dgvVungMien;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartVungMien;
        private System.Windows.Forms.DataGridView dgvYTe;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtTimKiemYTe;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTongYTe;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Label label2;
    }
}