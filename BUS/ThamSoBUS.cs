using System;
using System.Collections;
using DAO;
using DTO;

namespace BUS
{
    public class ThamSoBUS
    {
        private readonly ThamSoDAO dao = new ThamSoDAO();
        private readonly ArrayList ds;

        public ThamSoBUS()
        {
            ds = dao.LayDanhSach();
        }

        public ArrayList LayDanhSach() => ds;

        public string LayGiaTri(string tenThamSo, string macDinh = "")
        {
            foreach (ThamSoDTO item in ds)
            {
                if (item.TenThamSo.Equals(tenThamSo, StringComparison.OrdinalIgnoreCase))
                    return item.GiaTri;
            }
            return macDinh;
        }

        public bool Them(ThamSoDTO ts)
        {
            KiemTra(ts);
            foreach (ThamSoDTO item in ds)
            {
                if (item.TenThamSo.ToLower() == ts.TenThamSo.ToLower())
                    throw new ArgumentException("Tên tham số đã tồn tại.");
            }
            if (!dao.Them(ts)) return false;
            ds.Add(ts);
            return true;
        }

        public bool Sua(ThamSoDTO ts)
        {
            KiemTra(ts);
            ThamSoDTO? canSua = null;
            foreach (ThamSoDTO item in ds)
            {
                if (item.TenThamSo.ToLower() == ts.TenThamSo.ToLower())
                {
                    canSua = item;
                    break;
                }
            }
            if (canSua == null) throw new ArgumentException("Tham số cần sửa không tồn tại.");
            if (!dao.Sua(ts)) return false;

            canSua.GiaTri = ts.GiaTri;
            canSua.MoTa = ts.MoTa;
            return true;
        }

        public bool Xoa(string tenThamSo)
        {
            if (string.IsNullOrWhiteSpace(tenThamSo)) throw new ArgumentException("Vui lòng chọn tham số cần xóa.");
            tenThamSo = tenThamSo.Trim();

            ThamSoDTO? canXoa = null;
            foreach (ThamSoDTO item in ds)
            {
                if (item.TenThamSo.ToLower() == tenThamSo.ToLower())
                {
                    canXoa = item;
                    break;
                }
            }
            if (canXoa == null) throw new ArgumentException("Tham số cần xóa không tồn tại.");
            if (!dao.Xoa(tenThamSo)) return false;
            ds.Remove(canXoa);
            return true;
        }

        public ArrayList TimKiem(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa)) return ds;
            tuKhoa = tuKhoa.Trim().ToLower();
            ArrayList kq = new ArrayList();
            foreach (ThamSoDTO item in ds)
            {
                if (item.TenThamSo.ToLower().Contains(tuKhoa) ||
                    item.GiaTri.ToLower().Contains(tuKhoa) ||
                    (item.MoTa != null && item.MoTa.ToLower().Contains(tuKhoa)))
                {
                    kq.Add(item);
                }
            }
            return kq;
        }

        private void KiemTra(ThamSoDTO ts)
        {
            if (ts == null) throw new ArgumentException("Thông tin tham số không hợp lệ.");
            if (string.IsNullOrWhiteSpace(ts.TenThamSo)) throw new ArgumentException("Tên tham số không được để trống.");
            if (string.IsNullOrWhiteSpace(ts.GiaTri)) throw new ArgumentException("Giá trị không được để trống.");

            ts.TenThamSo = ts.TenThamSo.Trim();
            ts.GiaTri = ts.GiaTri.Trim();
            ts.MoTa = string.IsNullOrWhiteSpace(ts.MoTa) ? null : ts.MoTa.Trim();

            if (ts.TenThamSo.Length > 50) throw new ArgumentException("Tên tham số không quá 50 ký tự.");
            if (ts.GiaTri.Length > 200) throw new ArgumentException("Giá trị không quá 200 ký tự.");
            if (ts.MoTa?.Length > 200) throw new ArgumentException("Mô tả không quá 200 ký tự.");
        }
    }
}