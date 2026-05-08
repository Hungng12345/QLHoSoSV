using BUS;
using ClosedXML.Excel;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmAuditLog : Form
    {
        private readonly AuditLogBUS logBus = new AuditLogBUS();
        private readonly Timer liveMonitorTimer;

        public frmAuditLog()
        {
            InitializeComponent();
            liveMonitorTimer = new Timer { Interval = 5000 };
            liveMonitorTimer.Tick += (s, e) => LoadData();
        }

        private void frmAuditLog_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Now.AddDays(-7);
            dtpDenNgay.Value = DateTime.Now;

            // Kiểm tra nhanh, có Data thì nhảy về Index 0 (Tất cả)
            if (cboHanhDong.Items.Count > 0) cboHanhDong.SelectedIndex = 0;

            LoadData();
        }

        private void LoadData()
        {
            string username = txtUser.Text.Trim();
            // Xử lý gọn nhẹ: Nếu chọn "Tất cả" (Index 0) thì truyền rỗng
            string hanhDong = cboHanhDong.SelectedIndex > 0 ? cboHanhDong.Text : "";

            DataTable dt = logBus.GetLogs(dtpTuNgay.Value, dtpDenNgay.Value, username, hanhDong);
            dgvLog.DataSource = dt;

            dgvLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvLog.Columns.Contains("Thời Gian"))
                dgvLog.Columns["Thời Gian"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";

            lblTongSo.Text = $"Tổng số: {dt.Rows.Count} truy vết";
        }

        private void btnTimKiem_Click(object sender, EventArgs e) => LoadData();

        private void chkLive_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLive.Checked)
            {
                liveMonitorTimer.Start();
                lblTrangThaiLive.Text = "🟢 LIVE: Giám sát chủ động (5s)";
                lblTrangThaiLive.ForeColor = Color.LimeGreen;
            }
            else
            {
                liveMonitorTimer.Stop();
                lblTrangThaiLive.Text = "🔴 LIVE: Tạm dừng";
                lblTrangThaiLive.ForeColor = Color.Crimson;
            }
        }

        private void btnXoaLogCu_Click(object sender, EventArgs e)
        {
            int soNgayGiuLai = 30; // Chốt cứng dọn rác trước 30 ngày

            if (MessageBox.Show($"Xóa sạch vết tích cũ hơn {soNgayGiuLai} ngày?", "SOC Alert", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                logBus.ClearOldLogs(soNgayGiuLai, out string msg);
                MessageBox.Show(msg, "System Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            var dt = (DataTable)dgvLog.DataSource;
            if (dt == null || dt.Rows.Count == 0) return; // Không có data thì lướt qua luôn

            var sfd = new SaveFileDialog
            {
                Filter = "Excel Workbook|*.xlsx",
                FileName = $"SOC_AuditLog_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("Audit");
                    ws.Cell("A1").Value = "SOC AUDIT REPORT";
                    ws.Range("A1:E1").Merge().Style.Font.SetBold().Font.FontSize = 14;
                    ws.Cell("A2").Value = $"Timeframe: {dtpTuNgay.Value:dd/MM/yyyy} - {dtpDenNgay.Value:dd/MM/yyyy}";

                    var table = ws.Cell(4, 1).InsertTable(dt);
                    table.Theme = XLTableTheme.TableStyleDark10; // Theme tối ngầu đét chuẩn Hacker/SOC
                    ws.Columns().AdjustToContents();

                    workbook.SaveAs(sfd.FileName);
                }
                MessageBox.Show("Trích xuất Log thành công!", "SOC Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}