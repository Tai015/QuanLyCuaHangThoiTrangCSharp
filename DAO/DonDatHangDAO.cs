using System.Data;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAO;

public class DonDatHangDAO
{
    private const string SelectDon = @"SELECT d.*,kh.HoTen,kh.SDT FROM DonDatHang d
        JOIN KhachHang kh ON kh.MaKH=d.MaKH ";

    public bool LaQuanLy(string maNV) => SqlHelper.ExecuteQuery(
        "SELECT MaNV FROM NhanVien WHERE MaNV=@Ma AND VaiTro='QuanLy'",new SqlParameter("@Ma",maNV)).Rows.Count==1;

    public List<DonDatHangDTO> LayDanhSach(string? maKH = null)
    {
        var dt = maKH is null
            ? SqlHelper.ExecuteQuery(SelectDon+"ORDER BY d.NgayDat DESC,d.MaDDH DESC")
            : SqlHelper.ExecuteQuery(SelectDon+"WHERE d.MaKH=@Ma ORDER BY d.NgayDat DESC,d.MaDDH DESC",new SqlParameter("@Ma",maKH));
        return dt.AsEnumerable().Select(Map).ToList();
    }

    public DonDatHangDTO? LayChiTiet(string maDDH, string? maKH = null)
    {
        var dt = SqlHelper.ExecuteQuery(SelectDon+"WHERE d.MaDDH=@Ma AND (@KH IS NULL OR d.MaKH=@KH)",
            new SqlParameter("@Ma",maDDH),new SqlParameter("@KH",SqlDbType.VarChar,10){Value=(object?)maKH ?? DBNull.Value});
        if (dt.Rows.Count==0) return null;
        var don = Map(dt.Rows[0]);
        var ct = SqlHelper.ExecuteQuery(@"SELECT c.MaBT,c.SoLuong,c.DonGia,c.ThanhTien,sp.TenSP,bt.Size,bt.MauSac
            FROM CTDonDat c JOIN BienTheSanPham bt ON bt.MaBT=c.MaBT JOIN SanPham sp ON sp.MaSP=bt.MaSP
            WHERE c.MaDDH=@Ma ORDER BY c.MaBT",new SqlParameter("@Ma",maDDH));
        don.ChiTiet=ct.AsEnumerable().Select(r=>new CTDonDatDTO { MaBT=(string)r["MaBT"],TenSP=(string)r["TenSP"],
            Size=(string)r["Size"],MauSac=(string)r["MauSac"],SoLuong=(int)r["SoLuong"],DonGia=(decimal)r["DonGia"],ThanhTien=(decimal)r["ThanhTien"] }).ToList();
        return don;
    }

    public string Them(string maKH,string diaChi,string? ghiChu,IReadOnlyList<CTDonDatDTO> gio,string maDon)
    {
        using var conn=MyConnection.Instance.GetConnection(); conn.Open();
        using var tran=conn.BeginTransaction();
        // The checkout token supplies a stable order ID: repeated submit cannot create another order.
        using (var existing=Cmd("SELECT MaKH FROM DonDatHang WITH (UPDLOCK,HOLDLOCK) WHERE MaDDH=@Ma",conn,tran,("@Ma",maDon)))
        {
            var owner=existing.ExecuteScalar() as string;
            if (owner is not null)
            {
                if (owner!=maKH) throw new ArgumentException("Không thể tạo mã đơn. Vui lòng tải lại giỏ hàng.");
                tran.Commit(); return maDon;
            }
        }
        decimal tong=0;
        var chiTiet=new List<CTDonDatDTO>();
        foreach (var line in gio.OrderBy(x=>x.MaBT,StringComparer.Ordinal))
        {
            using var price=Cmd("SELECT DonGiaBan,SoLuongTon FROM BienTheSanPham WHERE MaBT=@Ma",conn,tran,("@Ma",line.MaBT));
            using var reader=price.ExecuteReader();
            if (!reader.Read() || reader.GetInt32(1)<line.SoLuong)
                throw new ArgumentException($"Biến thể {line.MaBT} không còn đủ hàng. Vui lòng cập nhật giỏ hàng.");
            decimal gia=reader.GetDecimal(0);
            var ct=new CTDonDatDTO { MaBT=line.MaBT,SoLuong=line.SoLuong,DonGia=gia,ThanhTien=gia*line.SoLuong };
            chiTiet.Add(ct); tong+=ct.ThanhTien;
        }
        using(var head=Cmd(@"INSERT INTO DonDatHang(MaDDH,NgayDat,MaKH,DiaChiGiao,GhiChu,PhanTramGiam,TongTien,ThanhTien,TrangThai)
            VALUES(@Ma,GETDATE(),@KH,@DiaChi,@GhiChu,0,@Tong,@Tong,'ChoXacNhan')",conn,tran,
            ("@Ma",maDon),("@KH",maKH),("@DiaChi",diaChi),("@GhiChu",ghiChu),("@Tong",tong))) head.ExecuteNonQuery();
        foreach(var ct in chiTiet)
            using(var cmd=Cmd(@"INSERT INTO CTDonDat(MaDDH,MaBT,SoLuong,DonGia,ThanhTien) VALUES(@Ma,@BT,@SL,@Gia,@Tien)",
                conn,tran,("@Ma",maDon),("@BT",ct.MaBT),("@SL",ct.SoLuong),("@Gia",ct.DonGia),("@Tien",ct.ThanhTien))) cmd.ExecuteNonQuery();
        tran.Commit(); return maDon;
    }

    public void Huy(string maDon,string maKH)
    {
        int rows=SqlHelper.ExecuteNonQuery(@"UPDATE DonDatHang SET TrangThai='DaHuy',NgayXuLy=GETDATE()
            WHERE MaDDH=@Ma AND MaKH=@KH AND TrangThai='ChoXacNhan'",new SqlParameter("@Ma",maDon),new SqlParameter("@KH",maKH));
        if(rows!=1) throw new ArgumentException("Chỉ có thể hủy đơn của bạn khi đơn đang chờ xác nhận.");
    }

    public string XuLy(string maDon,string maNV,bool duyet,string? lyDo)
    {
        using var conn=MyConnection.Instance.GetConnection(); conn.Open();
        using var tran=conn.BeginTransaction();
        using(var role=Cmd("SELECT MaNV FROM NhanVien WHERE MaNV=@Ma AND VaiTro='QuanLy'",conn,tran,("@Ma",maNV)))
            if(role.ExecuteScalar() is null) throw new UnauthorizedAccessException("Chỉ quản lý được xử lý đơn đặt hàng.");
        string maKH; decimal tong,thanhTien; int giam;
        using(var head=Cmd("SELECT MaKH,TongTien,ThanhTien,PhanTramGiam,TrangThai FROM DonDatHang WITH(UPDLOCK,HOLDLOCK) WHERE MaDDH=@Ma",conn,tran,("@Ma",maDon)))
        using(var reader=head.ExecuteReader())
        {
            if(!reader.Read()) throw new ArgumentException("Đơn đặt hàng không tồn tại.");
            if(reader.GetString(4)!="ChoXacNhan") throw new ArgumentException("Đơn này đã được xử lý. Vui lòng tải lại danh sách.");
            maKH=reader.GetString(0); tong=reader.GetDecimal(1); thanhTien=reader.GetDecimal(2); giam=reader.GetInt32(3);
        }
        string? maHD=null;
        if(duyet)
        {
            var ct=new List<CTDonDatDTO>();
            using(var cmd=Cmd("SELECT MaBT,SoLuong,DonGia,ThanhTien FROM CTDonDat WHERE MaDDH=@Ma ORDER BY MaBT",conn,tran,("@Ma",maDon)))
            using(var reader=cmd.ExecuteReader())
                while(reader.Read()) ct.Add(new CTDonDatDTO { MaBT=reader.GetString(0),SoLuong=reader.GetInt32(1),DonGia=reader.GetDecimal(2),ThanhTien=reader.GetDecimal(3) });
            if(ct.Count==0) throw new ArgumentException("Đơn hàng không có chi tiết.");
            maHD="W"+Guid.NewGuid().ToString("N")[..9];
            using(var hd=Cmd(@"INSERT INTO HoaDon(MaHD,NgayLap,MaNV,MaKH,TongTien,PhanTramGiam,ThanhTien)
                VALUES(@HD,GETDATE(),@NV,@KH,@Tong,@Giam,@Tien)",conn,tran,("@HD",maHD),("@NV",maNV),("@KH",maKH),("@Tong",tong),("@Giam",giam),("@Tien",thanhTien))) hd.ExecuteNonQuery();
            foreach(var line in ct)
            {
                using var stock=Cmd(@"UPDATE BienTheSanPham SET SoLuongTon=SoLuongTon-@SL
                    WHERE MaBT=@BT AND SoLuongTon>=@SL",conn,tran,("@SL",line.SoLuong),("@BT",line.MaBT));
                if(stock.ExecuteNonQuery()!=1) throw new ArgumentException($"Biến thể {line.MaBT} không đủ tồn kho. Đơn vẫn ở trạng thái chờ xác nhận.");
                using var detail=Cmd("INSERT INTO CTHD(MaHD,MaBT,SoLuong,DonGia,ThanhTien) VALUES(@HD,@BT,@SL,@Gia,@Tien)",conn,tran,
                    ("@HD",maHD),("@BT",line.MaBT),("@SL",line.SoLuong),("@Gia",line.DonGia),("@Tien",line.ThanhTien));
                detail.ExecuteNonQuery();
            }
        }
        using(var update=Cmd(@"UPDATE DonDatHang SET TrangThai=@TT,MaNVXuLy=@NV,NgayXuLy=GETDATE(),LyDoTuChoi=@LyDo,MaHD=@HD
            WHERE MaDDH=@Ma",conn,tran,("@TT",duyet?"DaXacNhan":"TuChoi"),("@NV",maNV),("@LyDo",duyet?null:lyDo),("@HD",maHD),("@Ma",maDon))) update.ExecuteNonQuery();
        tran.Commit(); return maHD ?? "";
        // Disposing an uncommitted transaction rolls back header, details and stock together.
    }

    private static SqlCommand Cmd(string sql,SqlConnection conn,SqlTransaction tran,params (string Name,object? Value)[] args)
    {
        var cmd=new SqlCommand(sql,conn,tran);
        foreach(var (name,value) in args) cmd.Parameters.AddWithValue(name,value ?? DBNull.Value);
        return cmd;
    }

    private static DonDatHangDTO Map(DataRow r)=>new() { MaDDH=(string)r["MaDDH"],NgayDat=(DateTime)r["NgayDat"],
        MaKH=(string)r["MaKH"],TenKhachHang=(string)r["HoTen"],SDT=(string)r["SDT"],DiaChiGiao=(string)r["DiaChiGiao"],
        GhiChu=r["GhiChu"] as string,TongTien=(decimal)r["TongTien"],PhanTramGiam=(int)r["PhanTramGiam"],ThanhTien=(decimal)r["ThanhTien"],
        TrangThai=(string)r["TrangThai"],MaNVXuLy=r["MaNVXuLy"] as string,NgayXuLy=r["NgayXuLy"] as DateTime?,
        LyDoTuChoi=r["LyDoTuChoi"] as string,MaHD=r["MaHD"] as string };
}
