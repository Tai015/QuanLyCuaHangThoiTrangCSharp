using System;

namespace DTO
{
    public class HoaDonDTO
    {
        public string MaHD { get; set; } = string.Empty;
        public DateTime NgayLap { get; set; }
        public string MaNV { get; set; } = string.Empty;
        public string MaKH { get; set; } = string.Empty;
        public decimal TongTien { get; set; }
        public int PhanTramGiam { get; set; }
        public decimal ThanhTien { get; set; }
    }
}