using System;
using System.Collections;
using System.Data;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAO
{
    public class BienTheSanPhamDAO
    {
        public ArrayList LayDanhSach()
        {
            ArrayList ds = new ArrayList();
            string sql = @"SELECT MaBT, MaSP, Size, MauSac, DonGiaNhap, DonGiaBan, SoLuongTon
                           FROM BienTheSanPham ORDER BY MaBT";
            DataTable dt = SqlHelper.ExecuteQuery(sql);
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new BienTheSanPhamDTO
                {
                    MaBT = r["MaBT"].ToString()!,
                    MaSP = r["MaSP"].ToString()!,
                    Size = r["Size"].ToString()!,
                    MauSac = r["MauSac"].ToString()!,
                    DonGiaNhap = Convert.ToDecimal(r["DonGiaNhap"]),
                    DonGiaBan = Convert.ToDecimal(r["DonGiaBan"]),
                    SoLuongTon = Convert.ToInt32(r["SoLuongTon"])
                });
            }
            return ds;
        }

        public bool Them(BienTheSanPhamDTO bt)
        {
            string sql = @"INSERT INTO BienTheSanPham (MaBT, MaSP, Size, MauSac, DonGiaNhap, DonGiaBan, SoLuongTon)
                           VALUES (@MaBT, @MaSP, @Size, @MauSac, @DonGiaNhap, @DonGiaBan, @SoLuongTon)";
            return SqlHelper.ExecuteNonQuery(sql,
                new SqlParameter("@MaBT", bt.MaBT),
                new SqlParameter("@MaSP", bt.MaSP),
                new SqlParameter("@Size", bt.Size),
                new SqlParameter("@MauSac", bt.MauSac),
                new SqlParameter("@DonGiaNhap", bt.DonGiaNhap),
                new SqlParameter("@DonGiaBan", bt.DonGiaBan),
                new SqlParameter("@SoLuongTon", bt.SoLuongTon)
            ) > 0;
        }

        public bool Sua(BienTheSanPhamDTO bt)
        {
            string sql = @"UPDATE BienTheSanPham
                           SET MaSP = @MaSP, Size = @Size, MauSac = @MauSac,
                               DonGiaNhap = @DonGiaNhap, DonGiaBan = @DonGiaBan, SoLuongTon = @SoLuongTon
                           WHERE MaBT = @MaBT";
            return SqlHelper.ExecuteNonQuery(sql,
                new SqlParameter("@MaSP", bt.MaSP),
                new SqlParameter("@Size", bt.Size),
                new SqlParameter("@MauSac", bt.MauSac),
                new SqlParameter("@DonGiaNhap", bt.DonGiaNhap),
                new SqlParameter("@DonGiaBan", bt.DonGiaBan),
                new SqlParameter("@SoLuongTon", bt.SoLuongTon),
                new SqlParameter("@MaBT", bt.MaBT)
            ) > 0;
        }

        public bool KiemTra(string maBT)
        {
            if (SqlHelper.ExecuteQuery("SELECT TOP 1 MaHD FROM CTHD WHERE MaBT = @MaBT",
                new SqlParameter("@MaBT", maBT)).Rows.Count > 0) return true;

            if (SqlHelper.ExecuteQuery("SELECT TOP 1 MaPN FROM CTPN WHERE MaBT = @MaBT",
                new SqlParameter("@MaBT", maBT)).Rows.Count > 0) return true;

            return SqlHelper.ExecuteQuery("SELECT TOP 1 MaDDH FROM CTDonDat WHERE MaBT = @MaBT",
                new SqlParameter("@MaBT", maBT)).Rows.Count > 0;
        }

        public bool Xoa(string maBT)
        {
            return SqlHelper.ExecuteNonQuery("DELETE FROM BienTheSanPham WHERE MaBT = @MaBT",
                new SqlParameter("@MaBT", maBT)) > 0;
        }
    }
}