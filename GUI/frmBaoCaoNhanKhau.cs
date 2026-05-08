using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using BUS;
using ClosedXML.Excel;

namespace GUI
{
    public partial class frmBaoCaoNhanKhau : Form
    {
        private readonly NhanKhauBUS nkBus = new NhanKhauBUS();

        public frmBaoCaoNhanKhau()
        {
            InitializeComponent();
        }

        private void frmBaoCaoNhanKhau_Load(object sender, EventArgs e)
        {
            LoadDataVungMien();
            LoadDataYTe("");
        }

        private void LoadDataVungMien()
        {
            DataTable dt = nkBus.GetThongKeVungMien();
            dgvVungMien.DataSource = dt;
            dgvVungMien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            chartVungMien.Series.Clear();
            chartVungMien.Titles.Clear();

            chartVungMien.Titles.Add("Phân bổ Sinh viên theo Tỉnh/Thành").Font = new Font("Arial", 12, FontStyle.Bold);

            Series series = new Series("Vùng Miền")
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            foreach (DataRow row in dt.Rows)
            {
                series.Points.AddXY(row["Tỉnh/Thành Phố"].ToString(), Convert.ToInt32(row["Số Lượng"]));
            }

            chartVungMien.Series.Add(series);
        }

        private void LoadDataYTe(string tuKhoa)
        {
            DataTable dt = nkBus.GetDanhSachYTe(tuKhoa);
            dgvYTe.DataSource = dt;
            dgvYTe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvYTe.Columns.Contains("Lưu Ý Y Tế (QUAN TRỌNG)"))
            {
                dgvYTe.Columns["Lưu Ý Y Tế (QUAN TRỌNG)"].DefaultCellStyle.ForeColor = Color.Red;
                dgvYTe.Columns["Lưu Ý Y Tế (QUAN TRỌNG)"].DefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            }

            lblTongYTe.Text = $"Cảnh báo: {dt.Rows.Count} sinh viên cần lưu ý sức khỏe.";
        }

        private void txtTimKiemYTe_TextChanged(object sender, EventArgs e)
        {
            LoadDataYTe(txtTimKiemYTe.Text.Trim());
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Thao tác trích xuất dữ liệu Y tế và Nhân khẩu học ra file là thao tác nhạy cảm. Bạn có chắc chắn muốn xuất dữ liệu?", "Cảnh báo Bảo mật (DLP)", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                // ==========================================
                // 🛡️ BẬT KHIÊN 2FA TẠI ĐÂY (Thay thế hàm gộp bị lỗi)
                // ==========================================
                string otpCode = BUS.OTPService.GenerateOTP();
                string emailNhan = "nguyenthungxz@gmail.com";

                if (BUS.OTPService.SendEmailOTP(emailNhan, otpCode, out string errorMsg))
                {
                    using (frmXacThucOTP fOTP = new frmXacThucOTP(otpCode))
                    {
                        fOTP.ShowDialog();

                        if (!fOTP.IsAuthenticated)
                        {
                            MessageBox.Show("Xác thực 2FA thất bại. Đã chặn lệnh xuất dữ liệu!", "SOC Alert", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return; // Dừng, không cho xuất Excel
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Không thể bắn Email OTP!\nChi tiết lỗi: " + errorMsg, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; // Dừng, không cho xuất Excel
                }
                // ==========================================

                var sfd = new SaveFileDialog
                {
                    Filter = "Excel Workbook|*.xlsx",
                    FileName = $"BaoCaoNhanKhau_YTe_{DateTime.Now:yyyyMMdd}.xlsx"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var dtVungMien = (DataTable)dgvVungMien.DataSource;
                        if (dtVungMien != null && dtVungMien.Rows.Count > 0)
                        {
                            var ws1 = workbook.Worksheets.Add("Thống kê Vùng Miền");
                            ws1.Cell("A1").Value = "THỐNG KÊ SINH VIÊN THEO TỈNH THÀNH";
                            ws1.Range("A1:B1").Merge().Style.Font.SetBold().Font.FontSize = 14;
                            ws1.Cell(3, 1).InsertTable(dtVungMien).Theme = XLTableTheme.TableStyleMedium2;
                            ws1.Columns().AdjustToContents();
                        }

                        var dtYTe = (DataTable)dgvYTe.DataSource;
                        if (dtYTe != null && dtYTe.Rows.Count > 0)
                        {
                            var ws2 = workbook.Worksheets.Add("Danh sách Y Tế");
                            ws2.Cell("A1").Value = "DANH SÁCH SINH VIÊN CẦN LƯU Ý SỨC KHỎE";
                            ws2.Range("A1:E1").Merge().Style.Font.SetBold().Font.FontSize = 14;
                            ws2.Range("A1:E1").Style.Font.FontColor = XLColor.Red;
                            ws2.Cell(3, 1).InsertTable(dtYTe).Theme = XLTableTheme.TableStyleLight3;
                            ws2.Columns().AdjustToContents();
                        }

                        workbook.SaveAs(sfd.FileName);
                    }
                    MessageBox.Show("Trích xuất dữ liệu an toàn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void chartVungMien_Click(object sender, EventArgs e)
        {

        }
    }
}