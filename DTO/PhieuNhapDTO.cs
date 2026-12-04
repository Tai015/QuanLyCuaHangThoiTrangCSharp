using System;

namespace DTO
{
    public class PhieuNhapDTO
    {
        public string MaPN { get; set; } = string.Empty;
        public DateTime NgayNhap { get; set; }
        public string MaNV { get; set; } = string.Empty;
        public string MaNCC { get; set; } = string.Empty;
        public decimal TongTien { get; set; }
    }
}