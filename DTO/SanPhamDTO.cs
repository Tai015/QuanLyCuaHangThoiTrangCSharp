namespace DTO
{
    public class SanPhamDTO
    {
        public string MaSP { get; set; } = string.Empty;
        public string TenSP { get; set; } = string.Empty;
        public string MaLoai { get; set; } = string.Empty;
        public string? ThuongHieu { get; set; }
        public string? HinhAnh { get; set; }
    }
}