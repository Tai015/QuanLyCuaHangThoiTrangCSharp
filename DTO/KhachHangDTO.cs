using System;

namespace DTO
{
    public class KhachHangDTO
    {
        public string MaKH { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string? GioiTinh { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string SDT { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? DiaChi { get; set; }
    }
}