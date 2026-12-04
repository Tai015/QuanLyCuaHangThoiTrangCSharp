using System;
using System.Collections;
using System.Data;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAO
{
    public class ThamSoDAO
    {
        public ArrayList LayDanhSach()
        {
            ArrayList ds = new ArrayList();
            string sql = "SELECT TenThamSo, GiaTri, MoTa FROM ThamSo ORDER BY TenThamSo";
            DataTable dt = SqlHelper.ExecuteQuery(sql);
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new ThamSoDTO
                {
                    TenThamSo = r["TenThamSo"].ToString()!,
                    GiaTri = r["GiaTri"].ToString()!,
                    MoTa = r["MoTa"] == DBNull.Value ? null : r["MoTa"].ToString()
                });
            }
            return ds;
        }

        public bool Them(ThamSoDTO ts)
        {
            string sql = "INSERT INTO ThamSo (TenThamSo, GiaTri, MoTa) VALUES (@TenThamSo, @GiaTri, @MoTa)";
            return SqlHelper.ExecuteNonQuery(sql,
                new SqlParameter("@TenThamSo", ts.TenThamSo),
                new SqlParameter("@GiaTri", ts.GiaTri),
                new SqlParameter("@MoTa", ts.MoTa == null ? (object)DBNull.Value : ts.MoTa)) > 0;
        }

        public bool Sua(ThamSoDTO ts)
        {
            string sql = "UPDATE ThamSo SET GiaTri = @GiaTri, MoTa = @MoTa WHERE TenThamSo = @TenThamSo";
            return SqlHelper.ExecuteNonQuery(sql,
                new SqlParameter("@GiaTri", ts.GiaTri),
                new SqlParameter("@MoTa", ts.MoTa == null ? (object)DBNull.Value : ts.MoTa),
                new SqlParameter("@TenThamSo", ts.TenThamSo)) > 0;
        }

        public bool Xoa(string tenThamSo)
        {
            string sql = "DELETE FROM ThamSo WHERE TenThamSo = @TenThamSo";
            return SqlHelper.ExecuteNonQuery(sql, new SqlParameter("@TenThamSo", tenThamSo)) > 0;
        }
    }
}