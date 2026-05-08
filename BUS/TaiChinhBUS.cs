using System.Data;
using DAL;

namespace BUS
{
    public class TaiChinhBUS
    {
        private readonly TaiChinhDAL tcDal = new TaiChinhDAL();

        public DataTable GetBaoCaoTaiChinh(string maKhoa, string maLop, int loaiBaoCao)
        {
            // Bắt cạn kiệt các thể loại null hoặc chuỗi chứa toàn dấu cách
            return tcDal.GetBaoCaoTaiChinh(maKhoa?.Trim() ?? "", maLop?.Trim() ?? "", loaiBaoCao);
        }
    }
}