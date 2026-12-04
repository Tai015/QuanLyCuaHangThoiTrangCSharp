using DAO;
using DTO;

namespace BUS;

public class SanPhamWebBUS
{
    public List<SanPhamWebDTO> LayDanhSach(string? tuKhoa = null, string? loai = null)
    {
        var ds = new SanPhamWebDAO().LayDanhSach();
        return ds.Where(x => (string.IsNullOrWhiteSpace(tuKhoa) ||
            x.TenSP.Contains(tuKhoa.Trim(),StringComparison.OrdinalIgnoreCase) ||
            (x.ThuongHieu?.Contains(tuKhoa.Trim(),StringComparison.OrdinalIgnoreCase) ?? false)) &&
            (string.IsNullOrWhiteSpace(loai) || x.TenLoai==loai)).ToList();
    }
}
