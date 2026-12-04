
namespace DTO
{
    public class NhanVienDTO
    {
        public String MaNV { get; set; } = string.Empty;
        public String HoTen { get; set; } = string.Empty;
        public String GioiTinh { get; set; } = string.Empty;
        public DateTime? NgaySinh { get; set; }
        public String? SDT { get; set; }
        public String? DiaChi { get; set; } 
        public String? ChucVu { get; set; } 
        public String TenDangNhap { get; set; } = string.Empty;
        public String MatKhau { get; set; } = string.Empty;
        public String VaiTro { get; set; } = string.Empty;
    }
}
