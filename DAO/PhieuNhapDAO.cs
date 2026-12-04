using System.Collections;
using System.Data;
using System.Xml;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAO
{
    public class PhieuNhapDAO
    {
        public ArrayList LayDanhSach()
        {
            ArrayList ds = new ArrayList();
            string sql = "SELECT MaPN, NgayNhap, MaNV, MaNCC, TongTien FROM PhieuNhap ORDER BY NgayNhap DESC, MaPN DESC";
            DataTable dt = SqlHelper.ExecuteQuery(sql);
            foreach(DataRow r in dt.Rows)
            {
                ds.Add(new PhieuNhapDTO
                {
                    MaPN = r["MaPN"].ToString()!,
                    NgayNhap = Convert.ToDateTime(r["NgayNhap"]),
                    MaNV = r["MaNV"].ToString()!,
                    MaNCC = r["MaNCC"].ToString()!,
                    TongTien = Convert.ToDecimal(r["TongTien"])
                });
            }
            return ds;
        }
        public ArrayList LayChiTiet(string maPN)
        {
            ArrayList ds = new ArrayList();
            string sql = "SELECT MaPN, MaBT, SoLuong,DonGiaNhap, ThanhTien FROM CTPN WHERE MaPN = @MaPN";
            DataTable dt = SqlHelper.ExecuteQuery(sql,new Microsoft.Data.SqlClient.SqlParameter("MaPN",maPN));
            foreach(DataRow r in dt.Rows)
            {
                ds.Add(new CTPNDTO
                {
                   MaPN = r["MaPN"].ToString()!,
                   MaBT = r["MaBT"].ToString()!,
                   SoLuong = Convert.ToInt32(r["SoLuong"]),
                   DonGiaNhap = Convert.ToDecimal(r["DonGiaNHap"]),
                   ThanhTien = Convert.ToDecimal(r["ThanhTien"]), 
                });
            }
            return ds;
        }
        public bool ThemPhieuNhap(PhieuNhapDTO pn, ArrayList dsChiTiet)
        {
            using var conn = MyConnection.Instance.GetConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                string sqlPN = "INSERT INTO PhieuNhap (MaPN, NgayNhap, MaNV, MaNCC, TongTien) VALUES (@MaPN, @NgayNhap, @MaNV, @MaNCC, @TongTien)";
                using var cmdPN = new SqlCommand(sqlPN,conn,tran);
                cmdPN.Parameters.AddWithValue("@MaPN", pn.MaPN);
                cmdPN.Parameters.AddWithValue("@NgayNhap", pn.NgayNhap);
                cmdPN.Parameters.AddWithValue("@MaNV", pn.MaNV);
                cmdPN.Parameters.AddWithValue("@MaNCC", pn.MaNCC);
                cmdPN.Parameters.AddWithValue("@TongTien", pn.TongTien);
                cmdPN.ExecuteNonQuery();
                string sqlCT = @"INSERT INTO CTPN (MaPN, MaBT, SoLuong, DonGiaNhap, ThanhTien)
                                 VALUES (@MaPN, @MaBT, @SoLuong, @DonGiaNhap, @ThanhTien)";
                string sqlCongTon = @"UPDATE BienTheSanPham SET SoLuongTon = SoLuongTon + @SoLuong,DonGiaNhap = @DonGiaNhap WHERE MaBT = @MaBT";
                foreach(CTPNDTO ct in dsChiTiet)
                {
                    using var cmdCT = new SqlCommand(sqlCT, conn, tran);
                    cmdCT.Parameters.AddWithValue("@MaPN", pn.MaPN);
                    cmdCT.Parameters.AddWithValue("@MaBT", ct.MaBT);
                    cmdCT.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                    cmdCT.Parameters.AddWithValue("@DonGiaNhap", ct.DonGiaNhap);
                    cmdCT.Parameters.AddWithValue("@ThanhTien", ct.ThanhTien);
                    cmdCT.ExecuteNonQuery();
                    using var cmdTon = new SqlCommand(sqlCongTon, conn,tran);
                    cmdTon.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                    cmdTon.Parameters.AddWithValue("@DonGiaNhap", ct.DonGiaNhap);
                    cmdTon.Parameters.AddWithValue("@MaBT", ct.MaBT);
                    if (cmdTon.ExecuteNonQuery() == 0)
                        throw new Exception($"Không tìm thấy biến thể '{ct.MaBT}' để cộng tồn.");
                }
                tran.Commit();
                return true;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
    }
}