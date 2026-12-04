using System.Collections;
using DAO;
using DTO;

namespace BUS
{
    public class BienTheSanPhamBUS
    {
        private readonly BienTheSanPhamDAO dao = new BienTheSanPhamDAO();
        private readonly ArrayList ds;

        public BienTheSanPhamBUS()
        {
            ds = dao.LayDanhSach();
        }
        public ArrayList LayTheoMaSP(string maSP)
        {
            ArrayList kq = new ArrayList();
            if (string.IsNullOrWhiteSpace(maSP)) return kq;

            foreach (BienTheSanPhamDTO item in ds)
            {
                if (item.MaSP.ToLower() == maSP.Trim().ToLower())
                    kq.Add(item);
            }
            return kq;
        }
        public ArrayList LayDanhSach()
        {
            return ds;
        }
        public bool Them(BienTheSanPhamDTO bt)
        {
            KiemTra(bt);
            foreach (BienTheSanPhamDTO item in ds)
            {
                if (item.MaBT.ToLower() == bt.MaBT.ToLower())
                    throw new ArgumentException("Mã biến thể đã tồn tại.");
                if (item.MaSP.ToLower() == bt.MaSP.ToLower() &&
                    item.Size.ToLower() == bt.Size.ToLower() &&
                    item.MauSac.ToLower() == bt.MauSac.ToLower())
                    throw new ArgumentException("Sản phẩm này đã có biến thể cùng Size và Màu sắc.");
            }
            if (!dao.Them(bt)) return false;
            ds.Add(bt);
            return true;
        }

        public bool Sua(BienTheSanPhamDTO bt)
        {
            KiemTra(bt);
            BienTheSanPhamDTO? canSua = null;
            foreach (BienTheSanPhamDTO item in ds)
            {
                if (item.MaBT.ToLower() == bt.MaBT.ToLower())
                    canSua = item;
                else if (item.MaSP.ToLower() == bt.MaSP.ToLower() &&
                         item.Size.ToLower() == bt.Size.ToLower() &&
                         item.MauSac.ToLower() == bt.MauSac.ToLower())
                    throw new ArgumentException("Sản phẩm này đã có biến thể khác cùng Size và Màu sắc.");
            }
            if (canSua == null) throw new ArgumentException("Biến thể cần sửa không tồn tại.");
            if (!dao.Sua(bt)) return false;

            canSua.MaSP = bt.MaSP;
            canSua.Size = bt.Size;
            canSua.MauSac = bt.MauSac;
            canSua.DonGiaNhap = bt.DonGiaNhap;
            canSua.DonGiaBan = bt.DonGiaBan;
            canSua.SoLuongTon = bt.SoLuongTon;
            return true;
        }

        public bool Xoa(string maBT)
        {
            if (string.IsNullOrWhiteSpace(maBT)) throw new ArgumentException("Vui lòng chọn biến thể cần xóa.");
            maBT = maBT.Trim();

            BienTheSanPhamDTO? canXoa = null;
            foreach (BienTheSanPhamDTO item in ds)
            {
                if (item.MaBT.ToLower() == maBT.ToLower())
                {
                    canXoa = item;
                    break;
                }
            }
            if (canXoa == null) throw new ArgumentException("Biến thể cần xóa không tồn tại.");
            if (dao.KiemTra(maBT)) throw new ArgumentException("Không thể xóa biến thể đã có trong hóa đơn, phiếu nhập hoặc đơn đặt.");

            if (!dao.Xoa(maBT)) return false;
            ds.Remove(canXoa);
            return true;
        }

        public ArrayList TimKiem(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa)) return ds;
            tuKhoa = tuKhoa.Trim().ToLower();
            ArrayList kq = new ArrayList();
            foreach (BienTheSanPhamDTO item in ds)
            {
                if (item.MaBT.ToLower().Contains(tuKhoa) ||
                    item.MaSP.ToLower().Contains(tuKhoa) ||
                    item.Size.ToLower().Contains(tuKhoa) ||
                    item.MauSac.ToLower().Contains(tuKhoa))
                {
                    kq.Add(item);
                }
            }
            return kq;
        }
        public int TinhTongTonTheoMaSP(string maSP)
        {
            int tong = 0;
            foreach(BienTheSanPhamDTO item in LayTheoMaSP(maSP))
            {
                tong += item.SoLuongTon;
            }
            return tong;
        }
        public ArrayList TimNangCao(string tuKhoa,string noiLogic, string truongSo, string phepToan,decimal giaTriSo, bool phuDinh)
        {
            ArrayList kq = new ArrayList();
            string tk = tuKhoa?.Trim().ToLower() ?? "";
            foreach(BienTheSanPhamDTO item in ds)
            {
                bool dkChu = string.IsNullOrEmpty(tk) || item.MaBT.ToLower().Contains(tk) || item.MaSP.ToLower().Contains(tk) || item.MauSac.ToLower().Contains(tk);
                decimal so = truongSo switch
                {
                    "Giá nhập" => item.DonGiaNhap,
                    "Tồn kho" => item.SoLuongTon,
                    _ => item.DonGiaBan
                };
                bool dkSo = SoSanh(so, phepToan, giaTriSo);
                bool khop = (noiLogic == "AND") ? (dkChu && dkSo) : (dkChu || dkSo);
                if(phuDinh) khop = !khop;
                if(khop) kq.Add(item);
            }
            return kq;
        }
        private bool SoSanh(decimal a, string phepToan, decimal b)
        {
            return phepToan switch
            {
                ">" => a > b,
                ">=" => a >= b,
                "<" => a < b,
                "<=" => a <= b,
                "<>" => a != b,
                _ => a == b
            };
        }
        private void KiemTra(BienTheSanPhamDTO bt)
        {
            if (bt == null) throw new ArgumentException("Thông tin biến thể không hợp lệ.");
            if (string.IsNullOrWhiteSpace(bt.MaBT)) throw new ArgumentException("Mã biến thể không được để trống.");
            if (string.IsNullOrWhiteSpace(bt.MaSP)) throw new ArgumentException("Vui lòng chọn sản phẩm.");
            if (string.IsNullOrWhiteSpace(bt.Size)) throw new ArgumentException("Size không được để trống.");
            if (string.IsNullOrWhiteSpace(bt.MauSac)) throw new ArgumentException("Màu sắc không được để trống.");

            bt.MaBT = bt.MaBT.Trim();
            bt.MaSP = bt.MaSP.Trim();
            bt.Size = bt.Size.Trim();
            bt.MauSac = bt.MauSac.Trim();

            if (bt.MaBT.Length > 10) throw new ArgumentException("Mã biến thể không quá 10 ký tự.");
            if (bt.MaSP.Length > 10) throw new ArgumentException("Mã sản phẩm không quá 10 ký tự.");
            if (bt.Size.Length > 10) throw new ArgumentException("Size không quá 10 ký tự.");
            if (bt.MauSac.Length > 30) throw new ArgumentException("Màu sắc không quá 30 ký tự.");
            if (bt.DonGiaNhap < 0) throw new ArgumentException("Đơn giá nhập phải >= 0.");
            if (bt.DonGiaBan < 0) throw new ArgumentException("Đơn giá bán phải >= 0.");
            if (bt.SoLuongTon < 0) throw new ArgumentException("Số lượng tồn phải >= 0.");
        }
    }
}