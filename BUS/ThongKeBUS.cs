using System;
using System.Data;
using DAO;
namespace BUS
{
    public class ThongKeBUS
    {
        private readonly ThongKeDAO dao = new ThongKeDAO();
        private void KiemTraNgay(DateTime tuNgay,DateTime denNgay)
        {
            if(tuNgay.Date > denNgay.Date)
            {
                throw new ArgumentException("Từ ngày phải nhỏ hơn hoặc bằng đến ngày.");
            }
        }
        public decimal TinhDoanhThu(DateTime tuNgay,DateTime denNgay)
        {
            KiemTraNgay(tuNgay, denNgay);
            return dao.TinhDoanhThu(tuNgay.Date,denNgay.Date.AddDays(1));
        }
        public int DemSoHoaDon(DateTime tuNgay, DateTime denNgay)
        {
            KiemTraNgay(tuNgay, denNgay);
            return dao.DemSoHoaDon(tuNgay.Date,denNgay.Date.AddDays(1));
        }
        public int DemSoSanPham()
        {
            return dao.DemSoSanPham();
        }
        public int TinhTongTonKho()
        {
            return dao.TinhTongTonKho();
        }
        public decimal TinhTongChi(DateTime tuNgay, DateTime denNgay)
        {
            KiemTraNgay(tuNgay, denNgay);
            return dao.TinhTongChi(tuNgay.Date, denNgay.Date.AddDays(1));
        }

        public decimal TinhLoiNhuan(DateTime tuNgay, DateTime denNgay)
        {
            return TinhDoanhThu(tuNgay, denNgay) - TinhTongChi(tuNgay, denNgay);
        }

        public DataTable ThongKeTheoNhanVien(DateTime tuNgay, DateTime denNgay)
        {
            KiemTraNgay(tuNgay, denNgay);
            return dao.ThongKeTheoNhanVien(tuNgay.Date, denNgay.Date.AddDays(1));
        }

        public DataTable ThongKeTheoKhachHang(DateTime tuNgay, DateTime denNgay)
        {
            KiemTraNgay(tuNgay, denNgay);
            return dao.ThongKeTheoKhachHang(tuNgay.Date, denNgay.Date.AddDays(1));
        }

        public DataTable ThongKeTheoSanPham(DateTime tuNgay, DateTime denNgay)
        {
            KiemTraNgay(tuNgay, denNgay);
            return dao.ThongKeTheoSanPham(tuNgay.Date, denNgay.Date.AddDays(1));
        }
        private DataTable ThemDongTongCong(DataTable dt)
        {
            decimal q1 = 0, q2 = 0, q3 = 0, q4 = 0, tc = 0;
            foreach (DataRow r in dt.Rows)
            {
                q1 += Convert.ToDecimal(r["Q1"]);
                q2 += Convert.ToDecimal(r["Q2"]);
                q3 += Convert.ToDecimal(r["Q3"]);
                q4 += Convert.ToDecimal(r["Q4"]);
                tc += Convert.ToDecimal(r["TC"]);
            }
            dt.Rows.Add("TC", q1, q2, q3, q4, tc);
            return dt;
        }

        public DataTable ThongKeQuyTheoNhanVien(int nam) => ThemDongTongCong(dao.ThongKeQuyTheoNhanVien(nam));
        public DataTable ThongKeQuyTheoKhachHang(int nam) => ThemDongTongCong(dao.ThongKeQuyTheoKhachHang(nam));
        public DataTable ThongKeQuyTheoSanPham(int nam) => ThemDongTongCong(dao.ThongKeQuyTheoSanPham(nam));
    }
}