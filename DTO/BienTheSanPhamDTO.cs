namespace DTO
{
    public class BienTheSanPhamDTO
    {
        public string MaBT { get; set; } = string.Empty;
        public string MaSP { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public string MauSac { get; set; } = string.Empty;
        public decimal DonGiaNhap { get; set; }
        public decimal DonGiaBan { get; set; }
        public int SoLuongTon { get; set; }
    }
}