namespace DTO;

public class DonDatHangDTO
{
    public string MaDDH { get; set; } = "";
    public DateTime NgayDat { get; set; }
    public string MaKH { get; set; } = "";
    public string TenKhachHang { get; set; } = "";
    public string SDT { get; set; } = "";
    public string DiaChiGiao { get; set; } = "";
    public string? GhiChu { get; set; }
    public decimal TongTien { get; set; }
    public int PhanTramGiam { get; set; }
    public decimal ThanhTien { get; set; }
    public string TrangThai { get; set; } = "ChoXacNhan";
    public string? MaNVXuLy { get; set; }
    public DateTime? NgayXuLy { get; set; }
    public string? LyDoTuChoi { get; set; }
    public string? MaHD { get; set; }
    public List<CTDonDatDTO> ChiTiet { get; set; } = [];
}

public class CTDonDatDTO
{
    public string MaBT { get; set; } = "";
    public string TenSP { get; set; } = "";
    public string Size { get; set; } = "";
    public string MauSac { get; set; } = "";
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien { get; set; }
}

public class SanPhamWebDTO
{
    public string MaSP { get; set; } = "";
    public string TenSP { get; set; } = "";
    public string TenLoai { get; set; } = "";
    public string? ThuongHieu { get; set; }
    public string? HinhAnh { get; set; }
    public List<BienTheSanPhamDTO> BienThe { get; set; } = [];
    public decimal GiaTu => BienThe.Count == 0 ? 0 : BienThe.Min(x => x.DonGiaBan);
}

public class TaiKhoanKhachHangDTO
{
    public string MaKH { get; set; } = "";
    public string TenDangNhap { get; set; } = "";
    public string MatKhau { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string SDT { get; set; } = "";
    public string? Email { get; set; }
    public string? DiaChi { get; set; }
}
