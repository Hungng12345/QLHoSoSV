using System.Data;

namespace DAL
{
    public class TaiKhoanDAL
    {
        public string GetRole(string user, string pass)
        {
            string query = "SELECT Role FROM TaiKhoan WITH(NOLOCK) WHERE Username = @user AND Password = @pass";
            DataTable dt = DataProvider.Instance.ExecuteQuery(query, new object[] { user, pass });

            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0]["Role"].ToString();
            }
            return string.Empty;
        }

        public bool DoiMatKhau(string username, string mkCu, string mkMoi)
        {
            string query = "UPDATE TaiKhoan SET Password = @newPass WHERE Username = @user AND Password = @oldPass";

            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { mkMoi, username, mkCu });
            return result > 0;
        }
    }
}