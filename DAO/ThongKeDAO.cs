using System;
using System.ComponentModel.Design;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DAO
{
    public class ThongKeDAO
    {
        public decimal TinhDoanhThu(DateTime tuNgay,DateTime denNgay)
        {
            string sql = "SELECT ISNULL(SUM(ThanhTien), 0) FROM HoaDon WHERE NgayLap >= @TuNgay AND NgayLap < @DenNgay";
            DataTable dt = SqlHelper.ExecuteQuery(sql,new SqlParameter("@TuNgay", tuNgay),new SqlParameter("@DenNgay", denNgay));
            return Convert.ToDecimal(dt.Rows[0][0]);
        }
        public int DemSoHoaDon(DateTime tuNgay, DateTime denNgay)
        {
            string sql = "SELECT COUNT(*) FROM HoaDon WHERE NgayLap >= @TuNgay AND NgayLap < @DenNgay";
            DataTable dt = SqlHelper.ExecuteQuery(sql, new SqlParameter("@TuNgay", tuNgay), new SqlParameter("@DenNgay", denNgay));
            return Convert.ToInt32(dt.Rows[0][0]);
        }
        public int DemSoSanPham()
        {   
            String sql = "SELECT COUNT(*) FROM SanPham";
            DataTable dt = SqlHelper.ExecuteQuery(sql);
            return Convert.ToInt32(dt.Rows[0][0]);
        }
        public int TinhTongTonKho()
        {
            String sql = "SELECT ISNULL(SUM(SoLuongTon), 0) FROM BienTheSanPham";
            DataTable dt = SqlHelper.ExecuteQuery(sql);
            return Convert.ToInt32(dt.Rows[0][0]);
        }
        public decimal TinhTongChi(DateTime tuNgay, DateTime denNgay)
        {
            string sql = "SELECT ISNULL(SUM(TongTien), 0) FROM PhieuNhap WHERE NgayNhap >= @TuNgay AND NgayNhap < @DenNgay";
            DataTable dt = SqlHelper.ExecuteQuery(sql,
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay));
            return Convert.ToDecimal(dt.Rows[0][0]);
        }
        public DataTable ThongKeTheoNhanVien(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"SELECT nv.MaNV AS [Mã NV], nv.HoTen AS [Nhân viên], count (hd.MaHD) AS [Số hóa đơn], ISNULL(SUM(hd.ThanhTien),0) AS [Doanh thu]
                            FROM NhanVien nv
                            LEFT JOIN HoaDon hd ON hd.MaNV = nv.MaNV AND hd.NgayLap >= @TuNgay AND hd.NgayLap < @DenNgay
                            GROUP BY nv.MaNV, nv.HoTen ORDER BY [Doanh thu] DESC";
             return SqlHelper.ExecuteQuery(sql,
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay));
        }
        public DataTable ThongKeTheoKhachHang(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"SELECT kh.MaKH AS [Mã KH], kh.HoTen AS [Khách hàng], count(hd.MaHD) AS [Số hóa đơn], ISNULL(SUM(hd.ThanhTIen), 0) AS [Tổng mua]
                            FROM KhachHang kh LEFT JOIN HoaDon hd ON kh.MaKH = hd.MaKH AND hd.NgayLap >= @TuNgay AND hd.NgayLap < @DenNgay
                            GROUP BY kh.MaKH, kh.HoTen ORDER BY [Tổng mua] DESC";
            return SqlHelper.ExecuteQuery(sql,
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay));
        }
        public DataTable ThongKeTheoSanPham(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"
                SELECT sp.MaSP AS [Mã SP], sp.TenSP AS [Tên sản phẩm],
                       ISNULL(SUM(ct.SoLuong), 0) AS [Số lượng bán],
                       ISNULL(SUM(ct.ThanhTien), 0) AS [Doanh thu]
                FROM CTHD ct
                INNER JOIN HoaDon hd ON hd.MaHD = ct.MaHD
                INNER JOIN BienTheSanPham bt ON bt.MaBT = ct.MaBT
                INNER JOIN SanPham sp ON sp.MaSP = bt.MaSP
                WHERE hd.NgayLap >= @TuNgay AND hd.NgayLap < @DenNgay
                GROUP BY sp.MaSP, sp.TenSP
                ORDER BY [Doanh thu] DESC";
            return SqlHelper.ExecuteQuery(sql,
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay));
        }
                public DataTable ThongKeQuyTheoNhanVien(int nam)
        {
            string sql = @"
                SELECT nv.HoTen AS [Đối tượng],
                    ISNULL(SUM(CASE WHEN DATEPART(QUARTER, hd.NgayLap) = 1 THEN hd.ThanhTien ELSE 0 END), 0) AS Q1,
                    ISNULL(SUM(CASE WHEN DATEPART(QUARTER, hd.NgayLap) = 2 THEN hd.ThanhTien ELSE 0 END), 0) AS Q2,
                    ISNULL(SUM(CASE WHEN DATEPART(QUARTER, hd.NgayLap) = 3 THEN hd.ThanhTien ELSE 0 END), 0) AS Q3,
                    ISNULL(SUM(CASE WHEN DATEPART(QUARTER, hd.NgayLap) = 4 THEN hd.ThanhTien ELSE 0 END), 0) AS Q4,
                    ISNULL(SUM(hd.ThanhTien), 0) AS TC
                FROM NhanVien nv
                LEFT JOIN HoaDon hd ON hd.MaNV = nv.MaNV AND YEAR(hd.NgayLap) = @Nam
                GROUP BY nv.MaNV, nv.HoTen
                ORDER BY TC DESC";
            return SqlHelper.ExecuteQuery(sql, new SqlParameter("@Nam", nam));
        }

        public DataTable ThongKeQuyTheoKhachHang(int nam)
        {
            string sql = @"
                SELECT kh.HoTen AS [Đối tượng],
                    ISNULL(SUM(CASE WHEN DATEPART(QUARTER, hd.NgayLap) = 1 THEN hd.ThanhTien ELSE 0 END), 0) AS Q1,
                    ISNULL(SUM(CASE WHEN DATEPART(QUARTER, hd.NgayLap) = 2 THEN hd.ThanhTien ELSE 0 END), 0) AS Q2,
                    ISNULL(SUM(CASE WHEN DATEPART(QUARTER, hd.NgayLap) = 3 THEN hd.ThanhTien ELSE 0 END), 0) AS Q3,
                    ISNULL(SUM(CASE WHEN DATEPART(QUARTER, hd.NgayLap) = 4 THEN hd.ThanhTien ELSE 0 END), 0) AS Q4,
                    ISNULL(SUM(hd.ThanhTien), 0) AS TC
                FROM KhachHang kh
                LEFT JOIN HoaDon hd ON hd.MaKH = kh.MaKH AND YEAR(hd.NgayLap) = @Nam
                GROUP BY kh.MaKH, kh.HoTen
                ORDER BY TC DESC";
            return SqlHelper.ExecuteQuery(sql, new SqlParameter("@Nam", nam));
        }

        public DataTable ThongKeQuyTheoSanPham(int nam)
        {
            string sql = @"
                SELECT sp.TenSP AS [Đối tượng],
                    CAST(ROUND(ISNULL(SUM(CASE WHEN DATEPART(QUARTER, hd.NgayLap) = 1 THEN ct.ThanhTien * (100 - hd.PhanTramGiam) / 100.0 ELSE 0 END), 0), 0) AS decimal(18, 0)) AS Q1,
                    CAST(ROUND(ISNULL(SUM(CASE WHEN DATEPART(QUARTER, hd.NgayLap) = 2 THEN ct.ThanhTien * (100 - hd.PhanTramGiam) / 100.0 ELSE 0 END), 0), 0) AS decimal(18, 0)) AS Q2,
                    CAST(ROUND(ISNULL(SUM(CASE WHEN DATEPART(QUARTER, hd.NgayLap) = 3 THEN ct.ThanhTien * (100 - hd.PhanTramGiam) / 100.0 ELSE 0 END), 0), 0) AS decimal(18, 0)) AS Q3,
                    CAST(ROUND(ISNULL(SUM(CASE WHEN DATEPART(QUARTER, hd.NgayLap) = 4 THEN ct.ThanhTien * (100 - hd.PhanTramGiam) / 100.0 ELSE 0 END), 0), 0) AS decimal(18, 0)) AS Q4,
                    CAST(ROUND(ISNULL(SUM(CASE WHEN hd.MaHD IS NOT NULL THEN ct.ThanhTien * (100 - hd.PhanTramGiam) / 100.0 ELSE 0 END), 0), 0) AS decimal(18, 0)) AS TC
                FROM SanPham sp
                LEFT JOIN BienTheSanPham bt ON bt.MaSP = sp.MaSP
                LEFT JOIN CTHD ct ON ct.MaBT = bt.MaBT
                LEFT JOIN HoaDon hd ON hd.MaHD = ct.MaHD AND YEAR(hd.NgayLap) = @Nam
                GROUP BY sp.MaSP, sp.TenSP
                ORDER BY TC DESC";
            return SqlHelper.ExecuteQuery(sql, new SqlParameter("@Nam", nam));
        }
    }
}
