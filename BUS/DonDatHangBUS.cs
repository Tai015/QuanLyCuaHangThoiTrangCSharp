using DAO;
using DTO;

namespace BUS;

public class DonDatHangBUS
{
    private readonly DonDatHangDAO dao=new();
    public List<DonDatHangDTO> LayCuaKhach(string maKH)
    {
        KiemTraMa(maKH); return dao.LayDanhSach(maKH);
    }
    public DonDatHangDTO? ChiTietCuaKhach(string maDon,string maKH)
    {
        KiemTraMa(maKH); KiemTraMa(maDon); return dao.LayChiTiet(maDon,maKH);
    }
    public List<DonDatHangDTO> LayChoQuanLy(string maNV)
    {
        KiemTraQuanLy(maNV); return dao.LayDanhSach();
    }
    public DonDatHangDTO? ChiTietChoQuanLy(string maDon,string maNV)
    {
        KiemTraQuanLy(maNV); KiemTraMa(maDon); return dao.LayChiTiet(maDon);
    }
    public string DatHang(string maKH,string diaChi,string? ghiChu,IReadOnlyList<CTDonDatDTO> gio,string maDon)
    {
        KiemTraMa(maKH); KiemTraMa(maDon);
        diaChi=diaChi.Trim(); ghiChu=string.IsNullOrWhiteSpace(ghiChu)?null:ghiChu.Trim();
        if(diaChi.Length is < 10 or > 200) throw new ArgumentException("Địa chỉ giao hàng cần từ 10 đến 200 ký tự.");
        if(ghiChu?.Length>200) throw new ArgumentException("Ghi chú tối đa 200 ký tự.");
        if(gio.Count is < 1 or > 30) throw new ArgumentException("Giỏ hàng cần từ 1 đến 30 biến thể.");
        var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach(var line in gio)
        {
            KiemTraMa(line.MaBT);
            if(line.SoLuong is < 1 or > 99) throw new ArgumentException("Số lượng mỗi biến thể cần từ 1 đến 99.");
            if(!seen.Add(line.MaBT)) throw new ArgumentException("Giỏ hàng có biến thể trùng.");
        }
        return dao.Them(maKH,diaChi,ghiChu,gio,maDon);
    }
    public void Huy(string maDon,string maKH) { KiemTraMa(maDon); KiemTraMa(maKH); dao.Huy(maDon,maKH); }
    public string XuLy(string maDon,string maNV,bool duyet,string? lyDo)
    {
        KiemTraMa(maDon); KiemTraQuanLy(maNV);
        lyDo=lyDo?.Trim();
        if(!duyet && (string.IsNullOrWhiteSpace(lyDo) || lyDo.Length>200)) throw new ArgumentException("Vui lòng nhập lý do từ chối, tối đa 200 ký tự.");
        return dao.XuLy(maDon,maNV,duyet,lyDo);
    }
    private void KiemTraQuanLy(string maNV)
    {
        KiemTraMa(maNV);
        if(!dao.LaQuanLy(maNV)) throw new UnauthorizedAccessException("Chỉ quản lý được truy cập đơn đặt hàng.");
    }
    private static void KiemTraMa(string ma)
    {
        if(string.IsNullOrWhiteSpace(ma) || ma.Length>10) throw new ArgumentException("Mã dữ liệu không hợp lệ.");
    }
}
