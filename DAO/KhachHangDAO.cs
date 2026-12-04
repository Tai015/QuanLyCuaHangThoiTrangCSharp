using System.Collections;
using System.Data;
using System.Security.Cryptography;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAO
{
    public class KhachHangDAO
    {
        public ArrayList LayDanhSach()
        {
            ArrayList ds = new ArrayList();
            String sql = "SELECT MaKH,HoTen,GioiTinh,NgaySinh,SDT,Email,DiaChi FROM KhachHang ORDER BY MaKH";
            DataTable dt = SqlHelper.ExecuteQuery(sql);
            foreach(DataRow row in dt.Rows)
            {
                KhachHangDTO khachhang = new KhachHangDTO
                {
                  MaKH = row["MaKH"].ToString(),
                  HoTen = row["HoTen"].ToString(),
                  GioiTinh = row["GioiTinh"] == DBNull.Value ? null : row["GioiTinh"].ToString(),
                  NgaySinh = row["NgaySinh"] == DBNull.Value ? null : Convert.ToDateTime(row["NgaySinh"]),
                  SDT = row["SDT"].ToString(),
                  Email = row["Email"] == DBNull.Value ? null : row["Email"].ToString(),
                  DiaChi = row["DiaChi"] == DBNull.Value ? null : row["DiaChi"].ToString()
                };
                ds.Add(khachhang);
            }
            return ds;
        }
        public bool Them(KhachHangDTO kh)
        {
            string sql = @"INSERT INTO KhachHang(MaKH, HoTen, GioiTinh, NgaySinh, SDT, Email, DiaChi) VALUES
            (@MaKH, @HoTen, @GioiTinh, @NgaySinh, @SDT, @Email, @DiaChi)";
            return SqlHelper.ExecuteNonQuery(sql, new SqlParameter("@MaKH",kh.MaKH), new SqlParameter("@HoTen",kh.HoTen), new SqlParameter("@GioiTinh",kh.GioiTinh == null ? (object)DBNull.Value : kh.GioiTinh), new SqlParameter("@NgaySinh",kh.NgaySinh == null ? (object)DBNull.Value : kh.NgaySinh),new SqlParameter("@SDT", kh.SDT), new SqlParameter("Email",kh.Email == null ? (object)DBNull.Value : kh.Email), new SqlParameter("@DiaChi",kh.DiaChi == null ? (object)DBNull.Value : kh.DiaChi))>0;
        }
        public bool Sua(KhachHangDTO kh)
        {
           string sql = @"UPDATE KhachHang SET HoTen = @HoTen, GioiTinh = @GioiTinh, NgaySinh = @NgaySinh, SDT = @SDT, Email = @Email, DiaChi = @DiaChi WHERE MaKH = @MaKH";
           return SqlHelper.ExecuteNonQuery(sql,new SqlParameter("@MaKH",kh.MaKH),new SqlParameter("@HoTen",kh.HoTen), new SqlParameter("@GioiTinh",kh.GioiTinh == null ? (object)DBNull.Value : kh.GioiTinh), new SqlParameter("@NgaySinh",kh.NgaySinh == null ? (object)DBNull.Value : kh.NgaySinh),new SqlParameter("@SDT", kh.SDT), new SqlParameter("Email",kh.Email == null ? (object)DBNull.Value : kh.Email), new SqlParameter("@DiaChi",kh.DiaChi == null ? (object)DBNull.Value : kh.DiaChi))>0;
        }
        public bool KiemTra(string maKH)
        {
            String sql1 = "SELECT TOP 1 MaHD FROM HoaDon WHERE MaKH = @MaKH";
            if(SqlHelper.ExecuteQuery(sql1,new SqlParameter("@MaKH",maKH)).Rows.Count>0)
            {
                return true;
            }
            String sql2 = "SELECT TOP 1 MaDDH FROM DonDatHang  WHERE MaKH = @MaKH";
            if(SqlHelper.ExecuteQuery(sql2,new SqlParameter("@MaKH", maKH)).Rows.Count>0)
            {
                return true;
            }
            string sql3 = "SELECT TOP 1 MaKH FROM TaiKhoanKhachHang WHERE MaKH = @MaKH";
            return SqlHelper.ExecuteQuery(sql3, new SqlParameter("@MaKH",maKH)).Rows.Count>0;
        }
        public bool Xoa(string maKH)
        {
            string sql = @"DELETE FROM KhachHang WHERE MaKH = @MaKH";
            return SqlHelper.ExecuteNonQuery(sql,new SqlParameter("@MaKH",maKH))>0;
        }
    }
}