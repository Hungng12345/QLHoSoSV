using System;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmXacThucOTP : Form
    {
        private readonly string expectedOTP;
        private int timeLeft = 180; // 3 phút đếm ngược
        public bool IsAuthenticated { get; private set; } = false;

        public frmXacThucOTP(string currentOTP)
        {
            InitializeComponent(); // Khởi tạo UI từ file Designer
            expectedOTP = currentOTP;
            timerOTP.Start();
        }

        private void timerOTP_Tick(object sender, EventArgs e)
        {
            if (timeLeft > 0)
            {
                timeLeft--;
                lblThongBao.Text = $"Mã hết hạn trong: {timeLeft / 60:00}:{timeLeft % 60:00}";
            }
            else
            {
                timerOTP.Stop();
                MessageBox.Show("Mã OTP đã hết hạn! Vui lòng gửi lại.", "Hết giờ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close(); // Đá văng ra ngoài
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (txtOTP.Text.Trim() == expectedOTP)
            {
                IsAuthenticated = true;
                timerOTP.Stop();
                this.Close(); // Xác thực thành công, trả về Form chính
            }
            else
            {
                MessageBox.Show("Mã OTP không hợp lệ hoặc sai!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtOTP.Clear();
                txtOTP.Focus();
            }
        }
    }
}