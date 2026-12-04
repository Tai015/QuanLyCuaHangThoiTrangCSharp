using System.Data;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAO;

public class TaiKhoanKhachHangDAO
{
    public TaiKhoanKhachHangDTO? LayTheoTenDangNhap(string ten)
    {
        var dt = SqlHelper.ExecuteQuery(@"SELECT tk.MaKH, tk.TenDangNhap, tk.MatKhau,
            kh.HoTen, kh.SDT, kh.Email, kh.DiaChi FROM TaiKhoanKhachHang tk
            JOIN KhachHang kh ON kh.MaKH=tk.MaKH WHERE tk.TenDangNhap=@Ten",
            new SqlParameter("@Ten", ten));
        if (dt.Rows.Count == 0) return null;
        var r = dt.Rows[0];
        return new TaiKhoanKhachHangDTO { MaKH=(string)r["MaKH"], TenDangNhap=(string)r["TenDangNhap"],
            MatKhau=(string)r["MatKhau"], HoTen=(string)r["HoTen"], SDT=(string)r["SDT"],
            Email=r["Email"] as string, DiaChi=r["DiaChi"] as string };
    }

    public void DangKy(TaiKhoanKhachHangDTO tk)
    {
        using var conn = MyConnection.Instance.GetConnection();
        conn.Open();
        using var tran = conn.BeginTransaction();
        try
        {
            using var kh = new SqlCommand(@"INSERT INTO KhachHang(MaKH,HoTen,SDT,Email,DiaChi)
                VALUES(@Ma,@Ten,@SDT,@Email,@DiaChi)", conn, tran);
            kh.Parameters.AddWithValue("@Ma", tk.MaKH);
            kh.Parameters.AddWithValue("@Ten", tk.HoTen);
            kh.Parameters.AddWithValue("@SDT", tk.SDT);
            kh.Parameters.AddWithValue("@Email", (object?)tk.Email ?? DBNull.Value);
            kh.Parameters.AddWithValue("@DiaChi", (object?)tk.DiaChi ?? DBNull.Value);
            kh.ExecuteNonQuery();
            using var cmd = new SqlCommand(@"INSERT INTO TaiKhoanKhachHang(MaKH,TenDangNhap,MatKhau)
                VALUES(@Ma,@Ten,@MatKhau)", conn, tran);
            cmd.Parameters.AddWithValue("@Ma", tk.MaKH);
            cmd.Parameters.AddWithValue("@Ten", tk.TenDangNhap);
            cmd.Parameters.AddWithValue("@MatKhau", tk.MatKhau);
            cmd.ExecuteNonQuery();
            tran.Commit();
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            tran.Rollback();
            throw new ArgumentException("Tên đăng nhập hoặc số điện thoại đã được sử dụng. Vui lòng chọn thông tin khác.");
        }
    }
}
