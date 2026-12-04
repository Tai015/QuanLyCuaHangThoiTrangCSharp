using System.Collections;
using System.Data;
using DAO;
using DTO;

namespace BUS
{
    public class NhanVienBUS
    {
        private readonly ArrayList ds;
        private readonly NhanVienDAO nhanVienDAO = new NhanVienDAO();
        public NhanVienBUS()
        {
            ds = nhanVienDAO.LayDanhSach();
        }
        public ArrayList LayDanhSach()
        {
            return ds;
        }
        public NhanVienDTO? DangNhap(String tenDangNhap, String matKhau)
        {
            if(string.IsNullOrWhiteSpace(tenDangNhap))
            {
                throw new ArgumentException("Tên đăng nhập không được để trống.");
            }
            if(string.IsNullOrWhiteSpace(matKhau))
            {
                throw new ArgumentException("Mật khẩu không được để trống.");
            }
            return nhanVienDAO.DangNhap(tenDangNhap, matKhau);
        }
         public bool Them(NhanVienDTO nv)
        {
            KiemTra(nv);
            foreach (NhanVienDTO item in ds)
            {
                if (item.MaNV.ToLower() == nv.MaNV.ToLower())
                    throw new ArgumentException("Mã nhân viên đã tồn tại.");
                if (item.TenDangNhap.ToLower() == nv.TenDangNhap.ToLower())
                    throw new ArgumentException("Tên đăng nhập đã tồn tại.");
            }
            if (!nhanVienDAO.Them(nv)) return false;
            ds.Add(nv);
            return true;
        }

        public bool Sua(NhanVienDTO nv)
        {
            KiemTra(nv);
            NhanVienDTO? canSua = null;
            foreach (NhanVienDTO item in ds)
            {
                if (item.MaNV.ToLower() == nv.MaNV.ToLower())
                    canSua = item;
                else if (item.TenDangNhap.ToLower() == nv.TenDangNhap.ToLower())
                    throw new ArgumentException("Tên đăng nhập đã được nhân viên khác sử dụng.");
            }
            if (canSua == null) throw new ArgumentException("Nhân viên cần sửa không tồn tại.");
            if (!nhanVienDAO.Sua(nv)) return false;

            canSua.HoTen = nv.HoTen;
            canSua.GioiTinh = nv.GioiTinh;
            canSua.NgaySinh = nv.NgaySinh;
            canSua.SDT = nv.SDT;
            canSua.DiaChi = nv.DiaChi;
            canSua.ChucVu = nv.ChucVu;
            canSua.TenDangNhap = nv.TenDangNhap;
            canSua.MatKhau = nv.MatKhau;
            canSua.VaiTro = nv.VaiTro;
            return true;
        }

        public bool Xoa(string maNV, string maNVDangNhap)
        {
            if (string.IsNullOrWhiteSpace(maNV)) throw new ArgumentException("Vui lòng chọn nhân viên cần xóa.");
            maNV = maNV.Trim();

            if (maNV.ToLower() == maNVDangNhap.Trim().ToLower())
                throw new ArgumentException("Không thể tự xóa tài khoản đang đăng nhập.");

            NhanVienDTO? canXoa = null;
            foreach (NhanVienDTO item in ds)
            {
                if (item.MaNV.ToLower() == maNV.ToLower())
                {
                    canXoa = item;
                    break;
                }
            }
            if (canXoa == null) throw new ArgumentException("Nhân viên cần xóa không tồn tại.");
            if (nhanVienDAO.KiemTra(maNV)) throw new ArgumentException("Không thể xóa nhân viên đã lập hóa đơn hoặc phiếu nhập.");
            if (!nhanVienDAO.Xoa(maNV)) return false;
            ds.Remove(canXoa);
            return true;
        }

        public ArrayList TimKiem(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa)) return ds;
            tuKhoa = tuKhoa.Trim().ToLower();
            ArrayList kq = new ArrayList();
            foreach (NhanVienDTO item in ds)
            {
                if (item.MaNV.ToLower().Contains(tuKhoa) ||
                    item.HoTen.ToLower().Contains(tuKhoa) ||
                    item.TenDangNhap.ToLower().Contains(tuKhoa) ||
                    item.VaiTro.ToLower().Contains(tuKhoa))
                {
                    kq.Add(item);
                }
            }
            return kq;
        }

        private void KiemTra(NhanVienDTO nv)
        {
            if (nv == null) throw new ArgumentException("Thông tin nhân viên không hợp lệ.");
            if (string.IsNullOrWhiteSpace(nv.MaNV)) throw new ArgumentException("Mã nhân viên không được để trống.");
            if (string.IsNullOrWhiteSpace(nv.HoTen)) throw new ArgumentException("Họ tên không được để trống.");
            if (string.IsNullOrWhiteSpace(nv.TenDangNhap)) throw new ArgumentException("Tên đăng nhập không được để trống.");
            if (string.IsNullOrWhiteSpace(nv.MatKhau)) throw new ArgumentException("Mật khẩu không được để trống.");

            nv.MaNV = nv.MaNV.Trim();
            nv.HoTen = nv.HoTen.Trim();
            nv.GioiTinh = nv.GioiTinh.Trim();
            nv.SDT = string.IsNullOrWhiteSpace(nv.SDT) ? null : nv.SDT.Trim();
            nv.DiaChi = string.IsNullOrWhiteSpace(nv.DiaChi) ? null : nv.DiaChi.Trim();
            nv.ChucVu = string.IsNullOrWhiteSpace(nv.ChucVu) ? null : nv.ChucVu.Trim();
            nv.TenDangNhap = nv.TenDangNhap.Trim();
            nv.VaiTro = nv.VaiTro.Trim();

            if (nv.MaNV.Length > 10) throw new ArgumentException("Mã nhân viên không quá 10 ký tự.");
            if (nv.HoTen.Length > 100) throw new ArgumentException("Họ tên không quá 100 ký tự.");
            if (nv.DiaChi?.Length > 200) throw new ArgumentException("Địa chỉ không quá 200 ký tự.");
            if (nv.ChucVu?.Length > 50) throw new ArgumentException("Chức vụ không quá 50 ký tự.");
            if (nv.TenDangNhap.Length > 50) throw new ArgumentException("Tên đăng nhập không quá 50 ký tự.");
            if (nv.MatKhau.Length > 64) throw new ArgumentException("Mật khẩu không quá 64 ký tự.");

            if (nv.GioiTinh != "Nam" && nv.GioiTinh != "Nữ")
                throw new ArgumentException("Giới tính chỉ được chọn Nam hoặc Nữ.");
            if (nv.VaiTro != "QuanLy" && nv.VaiTro != "NhanVien")
                throw new ArgumentException("Vai trò chỉ được chọn QuanLy hoặc NhanVien.");
            if (nv.NgaySinh.HasValue && nv.NgaySinh.Value.Date > DateTime.Today)
                throw new ArgumentException("Ngày sinh không được lớn hơn ngày hiện tại.");
            if(nv.SDT != null)
            {
                if(nv.SDT.Length > 15) throw new ArgumentException("Số điện thoại không quá 15 ký tự");
                foreach(char c in nv.SDT)
                {
                    if(!char.IsDigit(c))
                    {
                        throw new ArgumentException("Số điện thoại chỉ được chứa chữ số");
                    }
                }
            }
        }
            
    }
}
