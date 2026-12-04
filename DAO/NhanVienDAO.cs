using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections;
using DTO;

namespace DAO
{
    public class NhanVienDAO
    {
        public NhanVienDTO? DangNhap(string TenDangNhap,String MatKhau)
        {
            string sql = @"Select MaNV, HoTen, GioiTinh, NgaySinh, SDT, DiaChi, ChucVu,TenDangNhap,VaiTro
            FROM NhanVien Where TenDangNhap = @u AND MatKhau = @p";
            DataTable dt = SqlHelper.ExecuteQuery(sql, new SqlParameter("@u", TenDangNhap), new SqlParameter("@p", MatKhau));
            if(dt.Rows.Count == 0)
            {
                return null;
            }
            DataRow rd = dt.Rows[0];
            {
                return new NhanVienDTO
                {
                    MaNV = rd["MaNV"].ToString(),
                    HoTen = rd["HoTen"].ToString(),
                    GioiTinh = rd["GioiTinh"].ToString(),
                    NgaySinh = rd["NgaySinh"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(rd["NgaySinh"]),
                    SDT = rd["SDT"] == DBNull.Value ? null : rd["SDT"].ToString(),
                    DiaChi = rd["DiaChi"] == DBNull.Value ? null : rd["DiaChi"].ToString(),
                    ChucVu = rd["ChucVu"] == DBNull.Value ? null : rd["ChucVu"].ToString(),
                    TenDangNhap = rd["TenDangNhap"].ToString(),
                    VaiTro = rd["VaiTro"].ToString()
                };
            }
        }   
        public ArrayList LayDanhSach()
        {
            ArrayList ds = new ArrayList();
            string sql = @"SELECT MaNV, HoTen, GioiTinh, NgaySinh, SDT, DiaChi, ChucVu, TenDangNhap, MatKhau, VaiTro
                           FROM NhanVien ORDER BY MaNV";
            DataTable dt = SqlHelper.ExecuteQuery(sql);
            foreach (DataRow rd in dt.Rows)
            {
                ds.Add(new NhanVienDTO
                {
                    MaNV = rd["MaNV"].ToString()!,
                    HoTen = rd["HoTen"].ToString()!,
                    GioiTinh = rd["GioiTinh"].ToString()!,
                    NgaySinh = rd["NgaySinh"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(rd["NgaySinh"]),
                    SDT = rd["SDT"] == DBNull.Value ? null : rd["SDT"].ToString(),
                    DiaChi = rd["DiaChi"] == DBNull.Value ? null : rd["DiaChi"].ToString(),
                    ChucVu = rd["ChucVu"] == DBNull.Value ? null : rd["ChucVu"].ToString(),
                    TenDangNhap = rd["TenDangNhap"].ToString()!,
                    MatKhau = rd["MatKhau"].ToString()!,
                    VaiTro = rd["VaiTro"].ToString()!
                });
            }
            return ds;
        }

        public bool Them(NhanVienDTO nv)
        {
            string sql = @"INSERT INTO NhanVien (MaNV, HoTen, GioiTinh, NgaySinh, SDT, DiaChi, ChucVu, TenDangNhap, MatKhau, VaiTro)
                           VALUES (@MaNV, @HoTen, @GioiTinh, @NgaySinh, @SDT, @DiaChi, @ChucVu, @TenDangNhap, @MatKhau, @VaiTro)";
            return SqlHelper.ExecuteNonQuery(sql,
                new SqlParameter("@MaNV", nv.MaNV),
                new SqlParameter("@HoTen", nv.HoTen),
                new SqlParameter("@GioiTinh", nv.GioiTinh),
                new SqlParameter("@NgaySinh", nv.NgaySinh == null ? (object)DBNull.Value : nv.NgaySinh),
                new SqlParameter("@SDT", nv.SDT == null ? (object)DBNull.Value : nv.SDT),
                new SqlParameter("@DiaChi", nv.DiaChi == null ? (object)DBNull.Value : nv.DiaChi),
                new SqlParameter("@ChucVu", nv.ChucVu == null ? (object)DBNull.Value : nv.ChucVu),
                new SqlParameter("@TenDangNhap", nv.TenDangNhap),
                new SqlParameter("@MatKhau", nv.MatKhau),
                new SqlParameter("@VaiTro", nv.VaiTro)
            ) > 0;
        }

        public bool Sua(NhanVienDTO nv)
        {
            string sql = @"UPDATE NhanVien
                           SET HoTen = @HoTen, GioiTinh = @GioiTinh, NgaySinh = @NgaySinh,
                               SDT = @SDT, DiaChi = @DiaChi, ChucVu = @ChucVu,
                               TenDangNhap = @TenDangNhap, MatKhau = @MatKhau, VaiTro = @VaiTro
                           WHERE MaNV = @MaNV";
            return SqlHelper.ExecuteNonQuery(sql,
                new SqlParameter("@HoTen", nv.HoTen),
                new SqlParameter("@GioiTinh", nv.GioiTinh),
                new SqlParameter("@NgaySinh", nv.NgaySinh == null ? (object)DBNull.Value : nv.NgaySinh),
                new SqlParameter("@SDT", nv.SDT == null ? (object)DBNull.Value : nv.SDT),
                new SqlParameter("@DiaChi", nv.DiaChi == null ? (object)DBNull.Value : nv.DiaChi),
                new SqlParameter("@ChucVu", nv.ChucVu == null ? (object)DBNull.Value : nv.ChucVu),
                new SqlParameter("@TenDangNhap", nv.TenDangNhap),
                new SqlParameter("@MatKhau", nv.MatKhau),
                new SqlParameter("@VaiTro", nv.VaiTro),
                new SqlParameter("@MaNV", nv.MaNV)
            ) > 0;
        }

        public bool KiemTra(string maNV)
        {
            if (SqlHelper.ExecuteQuery("SELECT TOP 1 MaHD FROM HoaDon WHERE MaNV = @MaNV",
                new SqlParameter("@MaNV", maNV)).Rows.Count > 0) return true;

            if (SqlHelper.ExecuteQuery("SELECT TOP 1 MaPN FROM PhieuNhap WHERE MaNV = @MaNV",
                new SqlParameter("@MaNV", maNV)).Rows.Count > 0) return true;

            return SqlHelper.ExecuteQuery("SELECT TOP 1 MaDDH FROM DonDatHang WHERE MaNVXuLy = @MaNV",
                new SqlParameter("@MaNV", maNV)).Rows.Count > 0;
        }

        public bool Xoa(string maNV)
        {
            return SqlHelper.ExecuteNonQuery("DELETE FROM NhanVien WHERE MaNV = @MaNV",
                new SqlParameter("@MaNV", maNV)) > 0;
        }
    }
}
