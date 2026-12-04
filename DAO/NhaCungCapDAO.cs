using System.Collections;
using System.Data;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAO
{
    public class NhaCungCapDAO
    {
        public ArrayList LayDanhSach()
        {
            ArrayList ds = new ArrayList();
            String sql = "SELECT MaNCC, TenNCC, SDT, Email, DiaChi FROM NhaCungCap ORDER BY MaNCC";
            DataTable dt = SqlHelper.ExecuteQuery(sql);
            foreach(DataRow r in dt.Rows)
            {
                NhaCungCapDTO ncc = new NhaCungCapDTO
                {
                  MaNCC = r["MaNCC"].ToString(),
                  TenNCC = r["TenNCC"].ToString(),
                  SDT = r["SDT"].ToString(),
                  Email = r["Email"].ToString(),
                  DiaChi = r["DiaChi"].ToString()  
                };
                ds.Add(ncc);
            }
            return ds;
        }
        public bool Them(NhaCungCapDTO ncc)
        {
            string sql = @"INSERT INTO NhaCungCap (MaNCC, TenNCC, SDT, Email, DiaChi) VALUES (@MaNCC, @TenNCC, @SDT, @Email, @DiaChi)";
            return SqlHelper.ExecuteNonQuery(
                sql,
                new SqlParameter("@MaNCC", ncc.MaNCC),
                new SqlParameter("@TenNCC", ncc.TenNCC),
                new SqlParameter("@SDT",
                    ncc.SDT == null ? (object)DBNull.Value : ncc.SDT),
                new SqlParameter("@Email",
                    ncc.Email == null ? (object)DBNull.Value : ncc.Email),
                new SqlParameter("@DiaChi",
                    ncc.DiaChi == null ? (object)DBNull.Value : ncc.DiaChi)
            ) > 0;
        }
        public bool Sua(NhaCungCapDTO ncc)
        {
            string sql = @"UPDATE NhaCungCap SET TenNCC = @TenNCC, SDT = @SDT, Email = @Email,DiaChi = @DiaChi WHERE MaNCC = @MaNCC";
            return SqlHelper.ExecuteNonQuery(sql,new SqlParameter("@MaNCC", ncc.MaNCC),new SqlParameter("@TenNCC",ncc.TenNCC),new SqlParameter("@SDT",ncc.SDT == null ? (Object)DBNull.Value : ncc.SDT),new SqlParameter("@Email",ncc.Email == null ? (Object)DBNull.Value : ncc.Email),new SqlParameter("DiaChi",ncc.DiaChi == null ? (Object)DBNull.Value : ncc.DiaChi))>0;
        }
        //KiemTra xem NCC đã có phiếu nhập và liên kết với sản phẩm nào chưa
        public bool KiemTraNCC(string maNCC)
        {
            string sql1 = "SELECT TOP 1 MaPN FROM PhieuNhap WHERE MaNCC = @MaNCC";
            if(SqlHelper.ExecuteQuery(sql1,new SqlParameter("@MaNCC", maNCC)).Rows.Count > 0)
                return true;
            string sql2 = "SELECT TOP 1 MaSP FROM SanPhamNCC WHERE MaNCC = @MaNCC";
            return SqlHelper.ExecuteQuery(sql2,new SqlParameter("@MaNCC", maNCC)).Rows.Count > 0;
        }
        public bool Xoa(string maNCC)
        {
            string sql = "DELETE FROM NhaCungCap WHERE MaNCC = @MaNCC";
            return SqlHelper.ExecuteNonQuery(sql,new SqlParameter("@MaNCC", maNCC))>0;
        }
    }
}