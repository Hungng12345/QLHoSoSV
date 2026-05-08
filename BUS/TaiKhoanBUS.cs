using DAL;
using DTO;

namespace BUS
{
    public class TaiKhoanBUS
    {
        private readonly TaiKhoanDAL dal = new TaiKhoanDAL();

        public string GetRole(string user, string pass)
        {
            string role = dal.GetRole(user, pass);

            if (!string.IsNullOrEmpty(role))
            {
                LuuTrangThai.QuyenHan = role;
                LuuTrangThai.TenHienThi = user;

                DataProvider.Instance.WriteLog("Đăng nhập", $"Tài khoản {user} truy cập với quyền {role}");
            }

            return role;
        }

        public bool DoiMatKhau(string tenDN, string mkCu, string mkMoi, out string msg)
        {
            if (string.IsNullOrWhiteSpace(mkCu) || string.IsNullOrWhiteSpace(mkMoi))
            {
                msg = "Thiếu thông tin mật khẩu.";
                return false;
            }

            if (string.IsNullOrEmpty(dal.GetRole(tenDN, mkCu)))
            {
                msg = "Mật khẩu cũ không chính xác.";
                return false;
            }

            if (dal.DoiMatKhau(tenDN, mkCu, mkMoi))
            {
                DataProvider.Instance.WriteLog("Bảo mật", $"Tài khoản {tenDN} đã đổi mật khẩu.");
                msg = "Đổi mật khẩu thành công!";
                return true;
            }

            msg = "Đổi mật khẩu thất bại (Lỗi CSDL).";
            return false;
        }
    }
}