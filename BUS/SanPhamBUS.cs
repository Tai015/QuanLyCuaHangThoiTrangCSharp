using System;
using System.Collections;
using System.Formats.Tar;
using DAO;
using DTO;

namespace BUS
{
    public class SanPhamBUS
    {
        private readonly SanPhamDAO dao = new SanPhamDAO();
        private readonly ArrayList ds;

        public SanPhamBUS()
        {
            ds = dao.LayDanhSach();
        }

        public ArrayList LayDanhSach() => ds;

        public bool Them(SanPhamDTO sp)
        {
            KiemTra(sp);
            foreach (SanPhamDTO item in ds)
            {
                if (item.MaSP.ToLower() == sp.MaSP.ToLower())
                    throw new ArgumentException("Mã sản phẩm đã tồn tại.");
            }
            if (!dao.Them(sp)) return false;
            ds.Add(sp);
            return true;
        }

        public bool Sua(SanPhamDTO sp)
        {
            KiemTra(sp);
            SanPhamDTO? canSua = null;
            foreach (SanPhamDTO item in ds)
            {
                if (item.MaSP.ToLower() == sp.MaSP.ToLower())
                {
                    canSua = item;
                    break;
                }
            }
            if (canSua == null) throw new ArgumentException("Sản phẩm cần sửa không tồn tại.");
            if (!dao.Sua(sp)) return false;

            canSua.TenSP = sp.TenSP;
            canSua.MaLoai = sp.MaLoai;
            canSua.ThuongHieu = sp.ThuongHieu;
            canSua.HinhAnh = sp.HinhAnh;
            return true;
        }

        public bool Xoa(string maSP)
        {
            if (string.IsNullOrWhiteSpace(maSP)) throw new ArgumentException("Vui lòng chọn sản phẩm cần xóa.");
            maSP = maSP.Trim();

            SanPhamDTO? canXoa = null;
            foreach (SanPhamDTO item in ds)
            {
                if (item.MaSP.ToLower() == maSP.ToLower())
                {
                    canXoa = item;
                    break;
                }
            }
            if (canXoa == null) throw new ArgumentException("Sản phẩm cần xóa không tồn tại.");
            if (dao.KiemTra(maSP)) throw new ArgumentException("Không thể xóa sản phẩm đã có biến thể hoặc nhà cung cấp.");

            if (!dao.Xoa(maSP)) return false;
            ds.Remove(canXoa);
            return true;
        }

        public ArrayList TimKiem(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa)) return ds;
            tuKhoa = tuKhoa.Trim().ToLower();
            ArrayList kq = new ArrayList();
            foreach (SanPhamDTO item in ds)
            {
                if (item.MaSP.ToLower().Contains(tuKhoa) ||
                    item.TenSP.ToLower().Contains(tuKhoa) ||
                    item.MaLoai.ToLower().Contains(tuKhoa) ||
                    (item.ThuongHieu != null && item.ThuongHieu.ToLower().Contains(tuKhoa)))
                {
                    kq.Add(item);
                }
            }
            return kq;
        }

        private void KiemTra(SanPhamDTO sp)
        {
            if (sp == null) throw new ArgumentException("Thông tin sản phẩm không hợp lệ.");
            if (string.IsNullOrWhiteSpace(sp.MaSP)) throw new ArgumentException("Mã sản phẩm không được để trống.");
            if (string.IsNullOrWhiteSpace(sp.TenSP)) throw new ArgumentException("Tên sản phẩm không được để trống.");
            if (string.IsNullOrWhiteSpace(sp.MaLoai)) throw new ArgumentException("Vui lòng chọn loại sản phẩm.");

            sp.MaSP = sp.MaSP.Trim();
            sp.TenSP = sp.TenSP.Trim();
            sp.MaLoai = sp.MaLoai.Trim();
            sp.ThuongHieu = string.IsNullOrWhiteSpace(sp.ThuongHieu) ? null : sp.ThuongHieu.Trim();
            sp.HinhAnh = string.IsNullOrWhiteSpace(sp.HinhAnh) ? null : sp.HinhAnh.Trim();

            if (sp.MaSP.Length > 10) throw new ArgumentException("Mã sản phẩm không quá 10 ký tự.");
            if (sp.TenSP.Length > 150) throw new ArgumentException("Tên sản phẩm không quá 150 ký tự.");
            if (sp.MaLoai.Length > 10) throw new ArgumentException("Mã loại không quá 10 ký tự.");
            if (sp.ThuongHieu?.Length > 50) throw new ArgumentException("Thương hiệu không quá 50 ký tự.");
            if (sp.HinhAnh?.Length > 255) throw new ArgumentException("Đường dẫn hình ảnh không quá 255 ký tự.");
        }
    }
}



    ///tim ten