using System;
using System.Collections;
using System.Data;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAO
{
    public class SanPhamDAO
    {
        public ArrayList LayDanhSach()
        {
            ArrayList ds = new ArrayList();
            string sql = "SELECT MaSP, TenSP, MaLoai, ThuongHieu, HinhAnh FROM SanPham ORDER BY MaSP";
            DataTable dt = SqlHelper.ExecuteQuery(sql);
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new SanPhamDTO
                {
                    MaSP = r["MaSP"].ToString()!,
                    TenSP = r["TenSP"].ToString()!,
                    MaLoai = r["MaLoai"].ToString()!,
                    ThuongHieu = r["ThuongHieu"] == DBNull.Value ? null : r["ThuongHieu"].ToString(),
                    HinhAnh = r["HinhAnh"] == DBNull.Value ? null : r["HinhAnh"].ToString()
                });
            }
            return ds;
        }

        public bool Them(SanPhamDTO sp)
        {
            string sql = @"INSERT INTO SanPham (MaSP, TenSP, MaLoai, ThuongHieu, HinhAnh)
                           VALUES (@MaSP, @TenSP, @MaLoai, @ThuongHieu, @HinhAnh)";
            return SqlHelper.ExecuteNonQuery(sql,
                new SqlParameter("@MaSP", sp.MaSP),
                new SqlParameter("@TenSP", sp.TenSP),
                new SqlParameter("@MaLoai", sp.MaLoai),
                new SqlParameter("@ThuongHieu", sp.ThuongHieu == null ? (object)DBNull.Value : sp.ThuongHieu),
                new SqlParameter("@HinhAnh", sp.HinhAnh == null ? (object)DBNull.Value : sp.HinhAnh)
            ) > 0;
        }

        public bool Sua(SanPhamDTO sp)
        {
            string sql = @"UPDATE SanPham
                           SET TenSP = @TenSP, MaLoai = @MaLoai, ThuongHieu = @ThuongHieu, HinhAnh = @HinhAnh
                           WHERE MaSP = @MaSP";
            return SqlHelper.ExecuteNonQuery(sql,
                new SqlParameter("@TenSP", sp.TenSP),
                new SqlParameter("@MaLoai", sp.MaLoai),
                new SqlParameter("@ThuongHieu", sp.ThuongHieu == null ? (object)DBNull.Value : sp.ThuongHieu),
                new SqlParameter("@HinhAnh", sp.HinhAnh == null ? (object)DBNull.Value : sp.HinhAnh),
                new SqlParameter("@MaSP", sp.MaSP)
            ) > 0;
        }

        public bool KiemTra(string maSP)
        {
            string sql1 = "SELECT TOP 1 MaBT FROM BienTheSanPham WHERE MaSP = @MaSP";
            if (SqlHelper.ExecuteQuery(sql1, new SqlParameter("@MaSP", maSP)).Rows.Count > 0)
                return true;

            string sql2 = "SELECT TOP 1 MaNCC FROM SanPhamNCC WHERE MaSP = @MaSP";
            return SqlHelper.ExecuteQuery(sql2, new SqlParameter("@MaSP", maSP)).Rows.Count > 0;
        }

        public bool Xoa(string maSP)
        {
            string sql = "DELETE FROM SanPham WHERE MaSP = @MaSP";
            return SqlHelper.ExecuteNonQuery(sql, new SqlParameter("@MaSP", maSP)) > 0;
        }
    }
}