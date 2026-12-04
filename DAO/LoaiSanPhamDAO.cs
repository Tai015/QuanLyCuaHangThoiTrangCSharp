using System.Collections;
using Microsoft.Data.SqlClient;
using System.Data;
using DTO;

namespace DAO
{
    public class LoaiSanPhamDAO
    {
        public ArrayList LayDanhSach()
        {
            ArrayList danhSach = new ArrayList();
            string sql = @"Select MaLoai, TenLoai From LoaiSanPham ORDER BY MaLoai";
            DataTable dt = SqlHelper.ExecuteQuery(sql);
            foreach(DataRow rd in dt.Rows)
            {
                LoaiSanPhamDTO Loai = new LoaiSanPhamDTO
                {
                    MaLoai = rd["MaLoai"].ToString(),
                    TenLoai = rd["TenLoai"].ToString()
                };
                danhSach.Add(Loai);
            }
            return danhSach;
        }
        public bool Them(LoaiSanPhamDTO loai)
        {
            String sql = @"INSERT INTO LoaiSanPham(MaLoai, TenLoai) VALUES (@MaLoai, @TenLoai)";
            return SqlHelper.ExecuteNonQuery(sql, new SqlParameter("@MaLoai",loai.MaLoai), new SqlParameter("@TenLoai",loai.TenLoai)) > 0;
        }
        public bool Sua(LoaiSanPhamDTO loai)
        {
            string sql = @"UPDATE LoaiSanPham SET TenLoai = @TenLoai WHERE MaLoai = @MaLoai";
            return SqlHelper.ExecuteNonQuery(sql,new SqlParameter("@TenLoai", loai.TenLoai),new SqlParameter("@MaLoai", loai.MaLoai)) > 0;
        }
        public bool DaCoSanPham(string maLoai)
        {
            String sql = @"SELECT TOP 1 MaSP FROM SanPham WHERE MaLoai = @MaLoai";
            DataTable dt = SqlHelper.ExecuteQuery(sql, new SqlParameter("@MaLoai", maLoai));
            return dt.Rows.Count > 0;
        }
        public bool Xoa(string maLoai)
        {
            String sql = @"DELETE FROM LoaiSanPham WHERE MaLoai = @MaLoai";
            return SqlHelper.ExecuteNonQuery(sql,new SqlParameter("@MaLoai", maLoai))>0;
        }
    }
}