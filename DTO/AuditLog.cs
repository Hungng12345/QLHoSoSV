using System;

namespace DTO
{
    public class AuditLog
    {
        public int LogId { get; set; }
        public string Username { get; set; }
        public string HanhDong { get; set; }
        public string ChiTiet { get; set; }
        public DateTime ThoiGian { get; set; }
    }
}