using System.Data;
using DTO;

namespace DAO;

public class SanPhamWebDAO
{
    public List<SanPhamWebDTO> LayDanhSach()
    {
        var dt = SqlHelper.ExecuteQuery(@"SELECT sp.MaSP,sp.TenSP,l.TenLoai,sp.ThuongHieu,sp.HinhAnh,
            bt.MaBT,bt.Size,bt.MauSac,bt.DonGiaBan,bt.SoLuongTon FROM SanPham sp
            JOIN LoaiSanPham l ON l.MaLoai=sp.MaLoai
            JOIN BienTheSanPham bt ON bt.MaSP=sp.MaSP ORDER BY sp.MaSP,bt.MaBT");
        var result = new Dictionary<string,SanPhamWebDTO>();
        foreach (DataRow r in dt.Rows)
        {
            string ma = (string)r["MaSP"];
            if (!result.TryGetValue(ma,out var sp))
            {
                sp = new SanPhamWebDTO { MaSP=ma,TenSP=(string)r["TenSP"],TenLoai=(string)r["TenLoai"],
                    ThuongHieu=r["ThuongHieu"] as string,HinhAnh=r["HinhAnh"] as string };
                result.Add(ma,sp);
            }
            sp.BienThe.Add(new BienTheSanPhamDTO { MaBT=(string)r["MaBT"],MaSP=ma,Size=(string)r["Size"],
                MauSac=(string)r["MauSac"],DonGiaBan=(decimal)r["DonGiaBan"],SoLuongTon=(int)r["SoLuongTon"] });
        }
        return result.Values.ToList();
    }
}
