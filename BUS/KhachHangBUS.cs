using System;
using System.Collections;
using DAO;
using DTO;

namespace BUS
{
    public class KhachHangBUS
    {
        private readonly KhachHangDAO dao = new KhachHangDAO();
        private readonly ArrayList ds;

        public KhachHangBUS()
        {
            ds = dao.LayDanhSach();
        }

        public ArrayList LayDanhSach()
        {
            return ds;
        }

        public bool Them(KhachHangDTO kh)
        {
            KiemTra(kh);
            foreach (KhachHangDTO item in ds)
            {
                if (item.MaKH.ToLower() == kh.MaKH.ToLower())
                    throw new ArgumentException("Mã khách hàng đã tồn tại.");
                if (item.SDT == kh.SDT)
                    throw new ArgumentException("Số điện thoại đã được khách hàng khác sử dụng.");
            }
            if (!dao.Them(kh)) return false;
            ds.Add(kh);
            return true;
        }

        public bool Sua(KhachHangDTO kh)
        {
            KiemTra(kh);
            KhachHangDTO? canSua = null;
            foreach (KhachHangDTO item in ds)
            {
                if (item.MaKH.ToLower() == kh.MaKH.ToLower())
                    canSua = item;
                else if (item.SDT == kh.SDT)
                    throw new ArgumentException("Số điện thoại đã được khách hàng khác sử dụng.");
            }
            if (canSua == null)
                throw new ArgumentException("Khách hàng cần sửa không tồn tại.");

            if (!dao.Sua(kh)) return false;

            canSua.HoTen = kh.HoTen;
            canSua.GioiTinh = kh.GioiTinh;
            canSua.NgaySinh = kh.NgaySinh;
            canSua.SDT = kh.SDT;
            canSua.Email = kh.Email;
            canSua.DiaChi = kh.DiaChi;
            return true;
        }

        public bool Xoa(string maKH)
        {
            if (string.IsNullOrWhiteSpace(maKH))
                throw new ArgumentException("Vui lòng chọn khách hàng cần xóa.");
            maKH = maKH.Trim();

            KhachHangDTO? canXoa = null;
            foreach (KhachHangDTO item in ds)
            {
                if (item.MaKH.ToLower() == maKH.ToLower())
                {
                    canXoa = item;
                    break;
                }
            }
            if (canXoa == null)
                throw new ArgumentException("Khách hàng cần xóa không tồn tại.");
            if (dao.KiemTra(maKH))
                throw new ArgumentException("Không thể xóa khách hàng đã có hóa đơn, đơn đặt hàng hoặc tài khoản.");

            if (!dao.Xoa(maKH)) return false;
            ds.Remove(canXoa);
            return true;
        }

        public ArrayList TimKiem(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa)) return ds;
            tuKhoa = tuKhoa.Trim().ToLower();
            ArrayList kq = new ArrayList();
            foreach (KhachHangDTO item in ds)
            {
                if (item.MaKH.ToLower().Contains(tuKhoa) ||
                    item.HoTen.ToLower().Contains(tuKhoa) ||
                    item.SDT.Contains(tuKhoa))
                {
                    kq.Add(item);
                }
            }
            return kq;
        }

        private void KiemTra(KhachHangDTO kh)
        {
            if (kh == null) throw new ArgumentException("Thông tin khách hàng không hợp lệ.");
            if (string.IsNullOrWhiteSpace(kh.MaKH)) throw new ArgumentException("Mã khách hàng không được để trống.");
            if (string.IsNullOrWhiteSpace(kh.HoTen)) throw new ArgumentException("Họ tên không được để trống.");
            if (string.IsNullOrWhiteSpace(kh.SDT)) throw new ArgumentException("Số điện thoại không được để trống.");

            kh.MaKH = kh.MaKH.Trim();
            kh.HoTen = kh.HoTen.Trim();
            kh.SDT = kh.SDT.Trim();
            kh.GioiTinh = string.IsNullOrWhiteSpace(kh.GioiTinh) ? null : kh.GioiTinh.Trim();
            kh.Email = string.IsNullOrWhiteSpace(kh.Email) ? null : kh.Email.Trim();
            kh.DiaChi = string.IsNullOrWhiteSpace(kh.DiaChi) ? null : kh.DiaChi.Trim();

            if (kh.MaKH.Length > 10) throw new ArgumentException("Mã khách hàng không quá 10 ký tự.");
            if (kh.HoTen.Length > 100) throw new ArgumentException("Họ tên không quá 100 ký tự.");
            if (kh.SDT.Length > 15) throw new ArgumentException("Số điện thoại không quá 15 ký tự.");
            if (kh.GioiTinh != null && kh.GioiTinh != "Nam" && kh.GioiTinh != "Nữ")
                throw new ArgumentException("Giới tính chỉ được chọn Nam hoặc Nữ.");
            if (kh.NgaySinh.HasValue && kh.NgaySinh.Value.Date > DateTime.Today)
                throw new ArgumentException("Ngày sinh không được lớn hơn ngày hiện tại.");
            if (kh.Email?.Length > 100) throw new ArgumentException("Email không quá 100 ký tự.");
            if (kh.DiaChi?.Length > 200) throw new ArgumentException("Địa chỉ không quá 200 ký tự.");
            foreach (char c in kh.SDT)
            {
                if(!char.IsDigit(c))
                {
                    throw new ArgumentException("Số điện thoại chỉ được chứa chữ số");
                }
            }
        }
    }
}
