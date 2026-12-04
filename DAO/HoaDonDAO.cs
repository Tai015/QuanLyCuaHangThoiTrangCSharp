using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections;
using DTO;
namespace DAO
{
    public class HoaDonDAO
    {
        public DataTable LayHoaDonGanDay(DateTime tuNgay,DateTime denNgay)
        {
            string sql = @"SELECT TOP 10 hd.MaHD,kh.HoTen AS TenKhachHang,hd.ThanhTien,nv.HoTen AS TenNhanVien,hd.NgayLap
                            FROM HoaDon hd LEFT JOIN KhachHang kh ON kh.MaKH = hd.MaKH LEFT JOIN NhanVien nv ON nv.MaNV = hd.MaNV
                            WHERE hd.NgayLap >= @TuNgay AND hd.NgayLap < @DenNgay ORDER BY hd.NgayLap DESC";
            DataTable dt = SqlHelper.ExecuteQuery(sql,new SqlParameter("@TuNgay", tuNgay),new SqlParameter("@DenNgay",denNgay));
            return dt;
        }
                public ArrayList LayDanhSach()
        {
            ArrayList ds = new ArrayList();
            string sql = @"SELECT MaHD, NgayLap, MaNV, MaKH, TongTien, PhanTramGiam, ThanhTien
                           FROM HoaDon ORDER BY NgayLap DESC, MaHD DESC";
            DataTable dt = SqlHelper.ExecuteQuery(sql);
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new HoaDonDTO
                {
                    MaHD = r["MaHD"].ToString()!,
                    NgayLap = Convert.ToDateTime(r["NgayLap"]),
                    MaNV = r["MaNV"].ToString()!,
                    MaKH = r["MaKH"].ToString()!,
                    TongTien = Convert.ToDecimal(r["TongTien"]),
                    PhanTramGiam = Convert.ToInt32(r["PhanTramGiam"]),
                    ThanhTien = Convert.ToDecimal(r["ThanhTien"])
                });
            }
            return ds;
        }

        public ArrayList LayChiTiet(string maHD)
        {
            ArrayList ds = new ArrayList();
            string sql = "SELECT MaHD, MaBT, SoLuong, DonGia, ThanhTien FROM CTHD WHERE MaHD = @MaHD";
            DataTable dt = SqlHelper.ExecuteQuery(sql, new SqlParameter("@MaHD", maHD));
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new CTHDDTO
                {
                    MaHD = r["MaHD"].ToString()!,
                    MaBT = r["MaBT"].ToString()!,
                    SoLuong = Convert.ToInt32(r["SoLuong"]),
                    DonGia = Convert.ToDecimal(r["DonGia"]),
                    ThanhTien = Convert.ToDecimal(r["ThanhTien"])
                });
            }
            return ds;
        }

        public bool ThemHoaDon(HoaDonDTO hd, ArrayList dsChiTiet)
        {
            using var conn = MyConnection.Instance.GetConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                // 1. Lưu đầu hóa đơn
                string sqlHD = @"INSERT INTO HoaDon (MaHD, NgayLap, MaNV, MaKH, TongTien, PhanTramGiam, ThanhTien)
                                 VALUES (@MaHD, @NgayLap, @MaNV, @MaKH, @TongTien, @PhanTramGiam, @ThanhTien)";
                using var cmdHD = new SqlCommand(sqlHD, conn, tran);
                cmdHD.Parameters.AddWithValue("@MaHD", hd.MaHD);
                cmdHD.Parameters.AddWithValue("@NgayLap", hd.NgayLap);
                cmdHD.Parameters.AddWithValue("@MaNV", hd.MaNV);
                cmdHD.Parameters.AddWithValue("@MaKH", hd.MaKH);
                cmdHD.Parameters.AddWithValue("@TongTien", hd.TongTien);
                cmdHD.Parameters.AddWithValue("@PhanTramGiam", hd.PhanTramGiam);
                cmdHD.Parameters.AddWithValue("@ThanhTien", hd.ThanhTien);
                cmdHD.ExecuteNonQuery();

                // 2. Lưu từng dòng chi tiết + 
                // 3. Trừ tồn kho (chỉ trừ khi đủ tồn)
                string sqlCT = @"INSERT INTO CTHD (MaHD, MaBT, SoLuong, DonGia, ThanhTien)
                                 VALUES (@MaHD, @MaBT, @SoLuong, @DonGia, @ThanhTien)";
                string sqlTruTon = @"UPDATE BienTheSanPham
                                     SET SoLuongTon = SoLuongTon - @SoLuong
                                     WHERE MaBT = @MaBT AND SoLuongTon >= @SoLuong";

                foreach (CTHDDTO ct in dsChiTiet)
                {
                    using var cmdCT = new SqlCommand(sqlCT, conn, tran);
                    cmdCT.Parameters.AddWithValue("@MaHD", hd.MaHD);
                    cmdCT.Parameters.AddWithValue("@MaBT", ct.MaBT);
                    cmdCT.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                    cmdCT.Parameters.AddWithValue("@DonGia", ct.DonGia);
                    cmdCT.Parameters.AddWithValue("@ThanhTien", ct.ThanhTien);
                    cmdCT.ExecuteNonQuery();

                    using var cmdTon = new SqlCommand(sqlTruTon, conn, tran);
                    cmdTon.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                    cmdTon.Parameters.AddWithValue("@MaBT", ct.MaBT);
                    if (cmdTon.ExecuteNonQuery() == 0)
                        throw new Exception($"Biến thể '{ct.MaBT}' không đủ số lượng tồn để bán.");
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