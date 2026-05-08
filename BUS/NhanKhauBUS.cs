using System.Data;
using DAL;

namespace BUS
{
    public class NhanKhauBUS
    {
        private readonly NhanKhauDAL nkDal = new NhanKhauDAL();

        public DataTable GetThongKeVungMien()
        {
            return nkDal.GetThongKeVungMien();
        }

        public DataTable GetDanhSachYTe(string tuKhoa)
        {
            return nkDal.GetDanhSachYTe(string.IsNullOrWhiteSpace(tuKhoa) ? "" : tuKhoa.Trim());
        }
    }
}