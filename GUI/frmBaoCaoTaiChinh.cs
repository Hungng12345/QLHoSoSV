using System;
using System.Data;
using System.Windows.Forms;
using BUS;
using DTO;
using ClosedXML.Excel;

namespace GUI
{
    public partial class frmBaoCaoTaiChinh : Form
    {
        private readonly TaiChinhBUS tcBus = new TaiChinhBUS();
        private readonly KhoaBUS khoaBus = new KhoaBUS();
        private readonly LopHocBUS lopBus = new LopHocBUS();

        public frmBaoCaoTaiChinh()
        {
            InitializeComponent();
        }

        private void frmBaoCaoTaiChinh_Load(object sender, EventArgs e)
        {
            LoadComboboxBoLoc();
            rbTatCa.Checked = true;

            // RBAC ép xung trên 1 dòng
            string quyen = LuuTrangThai.QuyenHan?.Trim().ToLower() ?? "";
            this.Text += quyen == "user" ? " - [Dành cho Giáo vụ]" : (quyen == "admin" ? " - [Quyền Quản trị]" : "");
        }

        private void LoadComboboxBoLoc()
        {
            DataTable dtKhoa = khoaBus.GetAllKhoa();
            if (dtKhoa != null)
            {
                DataRow rKhoa = dtKhoa.NewRow();
                rKhoa["MaKhoa"] = ""; rKhoa["TenKhoa"] = "--- Tất cả Khoa ---";
                dtKhoa.Rows.InsertAt(rKhoa, 0);
                cboKhoa.DataSource = dtKhoa;
                cboKhoa.DisplayMember = "TenKhoa";
                cboKhoa.ValueMember = "MaKhoa";
            }

            DataTable dtLop = lopBus.GetAllLop();
            if (dtLop != null)
            {
                DataRow rLop = dtLop.NewRow();
                rLop["MaLop"] = ""; rLop["TenLop"] = "--- Tất cả Lớp ---";
                dtLop.Rows.InsertAt(rLop, 0);
                cboLop.DataSource = dtLop;
                cboLop.DisplayMember = "TenLop";
                cboLop.ValueMember = "MaLop";
            }
        }

        private void btnLocData_Click(object sender, EventArgs e)
        {
            // Ép điều kiện RadioButton siêu gọn
            int loai = rbNoHocPhi.Checked ? 1 : (rbHocBong.Checked ? 2 : 0);

            DataTable dt = tcBus.GetBaoCaoTaiChinh(
                cboKhoa.SelectedValue?.ToString() ?? "",
                cboLop.SelectedValue?.ToString() ?? "",
                loai
            );

            dgvTaiChinh.DataSource = dt;
            dgvTaiChinh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvTaiChinh.Columns.Contains("Học Bổng (VNĐ)"))
                dgvTaiChinh.Columns["Học Bổng (VNĐ)"].DefaultCellStyle.Format = "N0";
            if (dgvTaiChinh.Columns.Contains("Công Nợ (VNĐ)"))
                dgvTaiChinh.Columns["Công Nợ (VNĐ)"].DefaultCellStyle.Format = "N0";

            lblTongSo.Text = $"Tổng số dòng: {dt.Rows.Count}";
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            var dt = (DataTable)dgvTaiChinh.DataSource;
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu để xuất!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Cảnh báo thép trước khi xả dữ liệu
            if (MessageBox.Show("Dữ liệu Tài chính (Công nợ, Học bổng) là dữ liệu TUYỆT MẬT. Bạn có chắc chắn muốn trích xuất dữ liệu này ra file?", "Cảnh báo Bảo mật DLP", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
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
                    FileName = $"BaoCaoTaiChinh_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var ws = workbook.Worksheets.Add("Tài Chính SV");

                        // Tự động chốt tiêu đề
                        string tieuDe = rbNoHocPhi.Checked ? "DANH SÁCH SINH VIÊN CÒN NỢ HỌC PHÍ" :
                                       (rbHocBong.Checked ? "DANH SÁCH SINH VIÊN NHẬN HỌC BỔNG" : "BÁO CÁO TÀI CHÍNH SINH VIÊN");

                        ws.Cell("A1").Value = tieuDe;
                        ws.Range("A1:G1").Merge().Style.Font.SetBold().Font.FontSize = 16;
                        ws.Range("A1:G1").Style.Font.FontColor = XLColor.DarkRed;
                        ws.Range("A1:G1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell("A2").Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
                        ws.Range("A2:G2").Merge().Style.Font.SetItalic();
                        ws.Range("A2:G2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        var table = ws.Cell(4, 1).InsertTable(dt);
                        table.Theme = XLTableTheme.TableStyleLight8;
                        ws.Columns().AdjustToContents();

                        workbook.SaveAs(sfd.FileName);
                    }
                    MessageBox.Show("Trích xuất dữ liệu tài chính an toàn thành công!", "Hệ thống SOC", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}