using System;
using System.Net;
using System.Net.Mail;

namespace BUS
{
    public static class OTPService
    {
        public static string GenerateOTP() => new Random().Next(100000, 999999).ToString();

        // Thêm ống dẫn "out string errorMsg" để đẩy lỗi lên GUI
        public static bool SendEmailOTP(string toEmail, string otpCode, out string errorMsg)
        {
            errorMsg = ""; // Mặc định không có lỗi
            try
            {
                string fromEmail = "nguyenthungxz@gmail.com";
                string appPassword = "iqnmakggqjknyrqd";

                MailMessage mail = new MailMessage
                {
                    From = new MailAddress(fromEmail),
                    Subject = "MÃ XÁC THỰC 2FA - HỆ THỐNG QUẢN LÝ SINH VIÊN",
                    Body = $"<h2>CẢNH BÁO BẢO MẬT</h2>" +
                           $"<p>Hệ thống phát hiện yêu cầu truy cập/thao tác nhạy cảm.</p>" +
                           $"<p>Mã xác thực OTP của sếp là: <b style='color:red; font-size:24px;'>{otpCode}</b></p>" +
                           $"<p><i>Mã này sẽ hết hạn sau 3 phút. Tuyệt đối không cung cấp cho người khác!</i></p>",
                    IsBodyHtml = true
                };
                mail.To.Add(toEmail);

                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential(fromEmail, appPassword);
                    smtp.EnableSsl = true;
                    smtp.Timeout = 10000;
                    smtp.Send(mail);
                }
                return true;
            }
            catch (Exception ex)
            {
                // Bắt lỗi và bơm vào ống dẫn, không dùng MessageBox ở đây
                errorMsg = ex.Message;
                return false;
            }
        }
    }
}