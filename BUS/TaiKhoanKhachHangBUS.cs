using System.Net.Mail;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using DAO;
using DTO;

namespace BUS;

public class TaiKhoanKhachHangBUS
{
    private readonly TaiKhoanKhachHangDAO dao = new();

    public TaiKhoanKhachHangDTO DangKy(string ten, string matKhau, string xacNhan,
        string hoTen, string sdt, string? email, string? diaChi)
    {
        ten = ten.Trim(); hoTen = hoTen.Trim(); sdt = sdt.Trim();
        if (!Regex.IsMatch(ten, @"\A[a-zA-Z0-9_.-]{3,50}\z"))
            throw new ArgumentException("Tên đăng nhập dài 3–50 ký tự, chỉ gồm chữ không dấu, số, dấu chấm, gạch dưới hoặc gạch ngang.");
        if (matKhau.Length is < 8 or > 128) throw new ArgumentException("Mật khẩu cần từ 8 đến 128 ký tự.");
        if (matKhau != xacNhan) throw new ArgumentException("Mật khẩu xác nhận chưa khớp.");
        if (hoTen.Length is < 2 or > 100) throw new ArgumentException("Họ tên cần từ 2 đến 100 ký tự.");
        if (!Regex.IsMatch(sdt, @"\A[0-9]{9,15}\z")) throw new ArgumentException("Số điện thoại cần từ 9 đến 15 chữ số.");
        email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
        diaChi = string.IsNullOrWhiteSpace(diaChi) ? null : diaChi.Trim();
        if (email is not null && (email.Length > 100 || !MailAddress.TryCreate(email, out _)))
            throw new ArgumentException("Địa chỉ email không hợp lệ.");
        if (diaChi?.Length > 200) throw new ArgumentException("Địa chỉ tối đa 200 ký tự.");
        var tk = new TaiKhoanKhachHangDTO { MaKH="K"+Guid.NewGuid().ToString("N")[..9], TenDangNhap=ten,
            MatKhau=BamMatKhau(matKhau), HoTen=hoTen, SDT=sdt, Email=email, DiaChi=diaChi };
        dao.DangKy(tk);
        tk.MatKhau = "";
        return tk;
    }

    public TaiKhoanKhachHangDTO? DangNhap(string ten, string matKhau)
    {
        if (string.IsNullOrWhiteSpace(ten) || ten.Length > 50 || matKhau.Length is < 1 or > 128) return null;
        var tk = dao.LayTheoTenDangNhap(ten.Trim());
        if (tk is null || !KiemTraMatKhau(matKhau, tk.MatKhau)) return null;
        tk.MatKhau = "";
        return tk;
    }

    // 3-byte version marker + 60 base64 characters fits the existing varchar(64).
    public static string BamMatKhau(string matKhau)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(matKhau, salt, 210_000, HashAlgorithmName.SHA256, 28);
        return "P1$" + Convert.ToBase64String([..salt, ..hash]);
    }

    public static bool KiemTraMatKhau(string matKhau, string encoded)
    {
        if (!encoded.StartsWith("P1$", StringComparison.Ordinal)) return false;
        try
        {
            var bytes = Convert.FromBase64String(encoded[3..]);
            if (bytes.Length != 44) return false;
            var actual = Rfc2898DeriveBytes.Pbkdf2(matKhau, bytes.AsSpan(0,16), 210_000, HashAlgorithmName.SHA256, 28);
            return CryptographicOperations.FixedTimeEquals(actual, bytes.AsSpan(16));
        }
        catch (FormatException) { return false; }
    }
}
