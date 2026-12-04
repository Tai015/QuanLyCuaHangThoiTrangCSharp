using System;
using System.Data;
using System.Collections;
using DTO;
using DAO;
namespace BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAO dao = new HoaDonDAO();
        private readonly ArrayList ds;
        public HoaDonBUS()
        {
            ds = dao.LayDanhSach();
        }
        public DataTable LayHoaDonGanDay(DateTime tuNgay, DateTime denNgay)
        {
            if(tuNgay.Date > denNgay.Date)
            {
                throw new ArgumentException("Từ ngày phải nhỏ hơn hoặc bằng đến ngày.");
            }
            return dao.LayHoaDonGanDay(tuNgay.Date,denNgay.Date.AddDays(1));
        }

        public ArrayList LayDanhSach()
        {
            return ds;
        }

        public ArrayList LayChiTiet(string maHD)
        {
            if (string.IsNullOrWhiteSpace(maHD)) return new ArrayList();
            return dao.LayChiTiet(maHD.Trim());
        }

        public bool ThemHoaDon(HoaDonDTO hd, ArrayList dsChiTiet)
        {
            if (hd == null) throw new ArgumentException("Thông tin hóa đơn không hợp lệ.");
            if (string.IsNullOrWhiteSpace(hd.MaHD)) throw new ArgumentException("Mã hóa đơn không được để trống.");
            if (string.IsNullOrWhiteSpace(hd.MaNV)) throw new ArgumentException("Không xác định được nhân viên bán.");
            if (string.IsNullOrWhiteSpace(hd.MaKH)) throw new ArgumentException("Vui lòng chọn khách hàng.");
            if (hd.PhanTramGiam < 0 || hd.PhanTramGiam > 100)
                throw new ArgumentException("Phần trăm giảm giá phải từ 0 đến 100.");
            if (dsChiTiet == null || dsChiTiet.Count == 0)
                throw new ArgumentException("Hóa đơn phải có ít nhất 1 sản phẩm.");

            hd.MaHD = hd.MaHD.Trim();
            hd.MaNV = hd.MaNV.Trim();
            hd.MaKH = hd.MaKH.Trim();
            if (hd.MaHD.Length > 10) throw new ArgumentException("Mã hóa đơn không quá 10 ký tự.");
            if (hd.NgayLap == default) hd.NgayLap = DateTime.Now;
            if (hd.NgayLap < new DateTime(1753, 1, 1))
                throw new ArgumentException("Ngày lập hóa đơn không hợp lệ.");

            foreach (HoaDonDTO item in ds)
            {
                if (item.MaHD.ToLower() == hd.MaHD.ToLower())
                    throw new ArgumentException("Mã hóa đơn đã tồn tại.");
            }

            decimal tongTien = 0;
            ArrayList dsMaBT = new ArrayList();

            foreach (CTHDDTO? ct in dsChiTiet)
            {
                if (ct == null)
                    throw new ArgumentException("Chi tiết hóa đơn không hợp lệ.");
                if (string.IsNullOrWhiteSpace(ct.MaBT))
                    throw new ArgumentException("Mã biến thể không được để trống.");
                if (ct.SoLuong <= 0)
                    throw new ArgumentException($"Số lượng bán của '{ct.MaBT}' phải > 0.");
                if (ct.DonGia < 0)
                    throw new ArgumentException($"Đơn giá của '{ct.MaBT}' phải >= 0.");

                string maBT = ct.MaBT.Trim();
                if (dsMaBT.Contains(maBT.ToLower()))
                    throw new ArgumentException($"Biến thể '{maBT}' bị trùng trong cùng một hóa đơn.");
                dsMaBT.Add(maBT.ToLower());

                ct.MaHD = hd.MaHD;
                ct.MaBT = maBT;
                ct.ThanhTien = ct.SoLuong * ct.DonGia;
                tongTien += ct.ThanhTien;
            }

            hd.TongTien = tongTien;
            hd.ThanhTien = Math.Round(tongTien - (tongTien * hd.PhanTramGiam / 100m), 0, MidpointRounding.AwayFromZero);

            if (!dao.ThemHoaDon(hd, dsChiTiet)) return false;
            ds.Insert(0, hd);
            return true;
        }

        public ArrayList TimKiem(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa)) return ds;
            tuKhoa = tuKhoa.Trim().ToLower();
            ArrayList kq = new ArrayList();
            foreach (HoaDonDTO item in ds)
            {
                if (item.MaHD.ToLower().Contains(tuKhoa) ||
                    item.MaNV.ToLower().Contains(tuKhoa) ||
                    item.MaKH.ToLower().Contains(tuKhoa))
                {
                    kq.Add(item);
                }
            }
            return kq;
        }
    }
}