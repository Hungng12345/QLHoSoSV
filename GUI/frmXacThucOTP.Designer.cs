namespace GUI
{
    partial class frmXacThucOTP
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.txtOTP = new System.Windows.Forms.TextBox();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.lblThongBao = new System.Windows.Forms.Label();
            this.timerOTP = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();

            // lblTieuDe
            this.lblTieuDe.AutoSize = true; this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold); this.lblTieuDe.ForeColor = System.Drawing.Color.MidnightBlue; this.lblTieuDe.Location = new System.Drawing.Point(50, 20); this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(280, 28); this.lblTieuDe.TabIndex = 0; this.lblTieuDe.Text = "🔒 NHẬP MÃ XÁC THỰC OTP";

            // txtOTP
            this.txtOTP.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold); this.txtOTP.Location = new System.Drawing.Point(90, 70); this.txtOTP.MaxLength = 6; this.txtOTP.Name = "txtOTP";
            this.txtOTP.Size = new System.Drawing.Size(200, 52); this.txtOTP.TabIndex = 1; this.txtOTP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // btnXacNhan
            this.btnXacNhan.BackColor = System.Drawing.Color.DodgerBlue; this.btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold); this.btnXacNhan.ForeColor = System.Drawing.Color.White; this.btnXacNhan.Location = new System.Drawing.Point(120, 140); this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Size = new System.Drawing.Size(140, 45); this.btnXacNhan.TabIndex = 2; this.btnXacNhan.Text = "XÁC NHẬN"; this.btnXacNhan.UseVisualStyleBackColor = false; this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);

            // lblThongBao
            this.lblThongBao.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic); this.lblThongBao.ForeColor = System.Drawing.Color.IndianRed; this.lblThongBao.Location = new System.Drawing.Point(50, 195); this.lblThongBao.Name = "lblThongBao";
            this.lblThongBao.Size = new System.Drawing.Size(280, 25); this.lblThongBao.TabIndex = 3; this.lblThongBao.Text = "Mã hết hạn trong: 03:00"; this.lblThongBao.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // timerOTP
            this.timerOTP.Interval = 1000; this.timerOTP.Tick += new System.EventHandler(this.timerOTP_Tick);

            // frmXacThucOTP
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font; this.BackColor = System.Drawing.Color.WhiteSmoke; this.ClientSize = new System.Drawing.Size(380, 240);
            this.Controls.Add(this.lblThongBao); this.Controls.Add(this.btnXacNhan); this.Controls.Add(this.txtOTP); this.Controls.Add(this.lblTieuDe);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog; this.MaximizeBox = false; this.MinimizeBox = false; this.Name = "frmXacThucOTP"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent; this.Text = "Hệ thống bảo mật 2FA";

            this.ResumeLayout(false); this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.TextBox txtOTP;
        private System.Windows.Forms.Button btnXacNhan;
        private System.Windows.Forms.Label lblThongBao;
        private System.Windows.Forms.Timer timerOTP;
    }
}