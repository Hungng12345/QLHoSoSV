using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace DAL
{
    public class DataProvider
    {
        private string connectionSTR = @"Data Source=localhost;Initial Catalog=QLHoSoSV;Integrated Security=True;TrustServerCertificate=True";

        private static DataProvider instance;
        public static DataProvider Instance
        {
            get { if (instance == null) instance = new DataProvider(); return instance; }
            private set { instance = value; }
        }

        private DataProvider() { }

        // 🚀 HÀM DÙNG CHUNG: Xử lý truyền tham số thông minh (Tối ưu từ code của sếp)
        private void AddParameters(SqlCommand command, string query, object[] parameter)
        {
            if (parameter != null)
            {
                // Tách từ theo nhiều ký tự phân cách (Kể cả dấu '=' cho trường hợp Id=@Id)
                string[] words = query.Split(new char[] { ' ', ',', '(', ')', '\r', '\n', '\t', '=' }, StringSplitOptions.RemoveEmptyEntries);
                int i = 0;

                foreach (string item in words)
                {
                    if (item.StartsWith("@"))
                    {
                        // 1 biến @p1 có thể dùng nhiều vị trí mà không bị lỗi đếm mảng
                        if (!command.Parameters.Contains(item))
                        {
                            // Rào thêm an toàn: Tránh lỗi thiếu tham số đầu vào
                            if (i < parameter.Length)
                            {
                                command.Parameters.AddWithValue(item, parameter[i]);
                                i++;
                            }
                        }
                    }
                }
            }
        }

        // 1. Hàm thực thi lấy dữ liệu (SELECT) 
        public DataTable ExecuteQuery(string query, object[] parameter = null)
        {
            DataTable data = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    AddParameters(command, query, parameter); 

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(data);
                    }
                }
            }
            return data;
        }

        // 2. Hàm thực thi thay đổi dữ liệu (INSERT, UPDATE, DELETE)
        public int ExecuteNonQuery(string query, object[] parameter = null)
        {
            int data = 0;
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    AddParameters(command, query, parameter); 
                    data = command.ExecuteNonQuery();
                }
            }
            return data;
        }

        // 3. Hàm thực thi đếm số lượng (SELECT COUNT) - TẶNG THÊM CHO SẾP LÀM DASHBOARD
        public object ExecuteScalar(string query, object[] parameter = null)
        {
            object data = 0;
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    AddParameters(command, query, parameter); 
                    data = command.ExecuteScalar();
                }
            }
            return data;
        }

        // 4. Hàm Ghi Nhật ký hệ thống (Audit Log)
        public void WriteLog(string action, string detail)
        {
            try
            {
                // Mẹo của sếp: Kiểm tra xem ai đang đăng nhập để ghi log
                string user = "System";
                if (DTO.LuuTrangThai.TenHienThi != null)
                    user = DTO.LuuTrangThai.TenHienThi;

                string query = "INSERT INTO AuditLog (Username, HanhDong, ChiTiet) VALUES ( @user , @action , @detail )";

                ExecuteNonQuery(query, new object[] { user, action, detail });
            }
            catch
            {
            }
        }
    }
}