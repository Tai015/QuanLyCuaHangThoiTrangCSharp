using System;
using System.Collections;
using DAO;
using DTO;

namespace BUS
{
    public class PhieuNhapBUS
    {
        private readonly PhieuNhapDAO dao = new PhieuNhapDAO();
        private readonly ArrayList ds;

        public PhieuNhapBUS()
        {
            ds = dao.LayDanhSach();
        }

        public ArrayList LayDanhSach()
        {
            return ds;
        }

        public ArrayList LayChiTiet(string maPN)
        {
            if (string.IsNullOrWhiteSpace(maPN)) return new ArrayList();
            return dao.LayChiTiet(maPN.Trim());
        }

        public bool ThemPhieuNhap(PhieuNhapDTO pn, ArrayList dsChiTiet)
        {
            if (pn == null) throw new ArgumentException("Thông tin phiếu nhập không hợp lệ.");
            if (pn.NgayNhap < new DateTime(1753, 1, 1))
                throw new ArgumentException("Ngày nhập chưa được chọn hoặc không hợp lệ.");
            if (pn.NgayNhap.Date > DateTime.Today)
                throw new ArgumentException("Ngày nhập không được lớn hơn ngày hiện tại.");
            if (string.IsNullOrWhiteSpace(pn.MaPN)) throw new ArgumentException("Mã phiếu nhập không được để trống.");
            if (string.IsNullOrWhiteSpace(pn.MaNV)) throw new ArgumentException("Không xác định được nhân viên lập phiếu.");
            if (string.IsNullOrWhiteSpace(pn.MaNCC)) throw new ArgumentException("Vui lòng chọn nhà cung cấp.");
            if (dsChiTiet == null || dsChiTiet.Count == 0)
                throw new ArgumentException("Phiếu nhập phải có ít nhất 1 sản phẩm.");

            pn.MaPN = pn.MaPN.Trim();
            pn.MaNV = pn.MaNV.Trim();
            pn.MaNCC = pn.MaNCC.Trim();
            if (pn.MaPN.Length > 10) throw new ArgumentException("Mã phiếu nhập không quá 10 ký tự.");
            if (pn.NgayNhap == default) pn.NgayNhap = DateTime.Now;
            if (pn.NgayNhap < new DateTime(1753, 1, 1))
                throw new ArgumentException("Ngày nhập không hợp lệ.");

            foreach (PhieuNhapDTO item in ds)
            {
                if (item.MaPN.ToLower() == pn.MaPN.ToLower())
                    throw new ArgumentException("Mã phiếu nhập đã tồn tại.");
            }

            decimal tongTien = 0;
            ArrayList dsMaBT = new ArrayList();

            foreach (CTPNDTO ct in dsChiTiet)
            {
                if(ct == null)
                throw new ArgumentException("Chi tiết phiếu nhập không hợp lệ .");
                if (string.IsNullOrWhiteSpace(ct.MaBT))
                    throw new ArgumentException("Mã biến thể không được để trống.");
                if (ct.SoLuong <= 0)
                    throw new ArgumentException($"Số lượng nhập của '{ct.MaBT}' phải > 0.");
                if (ct.DonGiaNhap < 0)
                    throw new ArgumentException($"Đơn giá nhập của '{ct.MaBT}' phải >= 0.");

                string maBT = ct.MaBT.Trim();
                if (dsMaBT.Contains(maBT.ToLower()))
                    throw new ArgumentException($"Biến thể '{maBT}' bị trùng trong cùng một phiếu nhập.");
                dsMaBT.Add(maBT.ToLower());

                ct.MaPN = pn.MaPN;
                ct.MaBT = maBT;
                ct.ThanhTien = ct.SoLuong * ct.DonGiaNhap;
                tongTien += ct.ThanhTien;
            }

            pn.TongTien = tongTien;

            if (!dao.ThemPhieuNhap(pn, dsChiTiet)) return false;
            ds.Insert(0, pn);
            return true;
        }

        public ArrayList TimKiem(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa)) return ds;
            tuKhoa = tuKhoa.Trim().ToLower();
            ArrayList kq = new ArrayList();
            foreach (PhieuNhapDTO item in ds)
            {
                if (item.MaPN.ToLower().Contains(tuKhoa) ||
                    item.MaNV.ToLower().Contains(tuKhoa) ||
                    item.MaNCC.ToLower().Contains(tuKhoa))
                {
                    kq.Add(item);
                }
            }
            return kq;
        }
    }
}