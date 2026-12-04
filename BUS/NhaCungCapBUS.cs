using System.Collections;
using DAO;
using DTO;
namespace BUS
{
    public class NhaCungCapBUS
    {
        private readonly NhaCungCapDAO dao = new NhaCungCapDAO();
        private readonly ArrayList ds;

        public NhaCungCapBUS()
        {
            ds = dao.LayDanhSach();
        }
        public ArrayList LayDanhSach()
        {
            return ds;
        }
        public bool Them(NhaCungCapDTO ncc)
        {
            KiemTra(ncc);
            foreach(NhaCungCapDTO n in ds)
            {
                if(n.MaNCC.ToLower() == ncc.MaNCC.ToLower())
                {
                    throw new ArgumentException("Mã nhà cung cấp đã tồn tại.");
                }
            }
            if(!dao.Them(ncc)) return false;
            ds.Add(ncc);
            return true;
        }
        public bool Sua(NhaCungCapDTO ncc)
        {
            KiemTra(ncc);
            NhaCungCapDTO? canSua = null;
            foreach(NhaCungCapDTO n in ds)
            {
                if(n.MaNCC.ToLower() == ncc.MaNCC.ToLower())
                {
                    canSua = n;
                    break;
                }
            }
            if(canSua == null)
            {
                throw new ArgumentException("Nhà cung cấp cần sửa không tồn tại.");
            }
            if(!dao.Sua(ncc))
            {
                return false;
            }
            canSua.TenNCC = ncc.TenNCC;
            canSua.SDT = ncc.SDT;
            canSua.Email = ncc.Email;
            canSua.DiaChi = ncc.DiaChi;
            return true;
        }
        public bool Xoa(string maNCC)
        {
            if(string.IsNullOrWhiteSpace(maNCC))
            {
                throw new ArgumentException("Vui lòng chọn nhà cung cấp cần xóa");
            }
            maNCC = maNCC.Trim();

            NhaCungCapDTO nccXoa = null;
            foreach(NhaCungCapDTO n in ds)
            {
                if(n.MaNCC.ToLower() == maNCC.ToLower())
                {
                    nccXoa = n;
                    break;
                }
            }
            if(nccXoa == null)
            {
                throw new ArgumentException("Nhà cung cấp cần xóa không tồn tại");
            }
            if(dao.KiemTraNCC(maNCC))
            {
                throw new ArgumentException("Không thể xóa nhà cung cấp đã có phiếu nhập hoặc sản phẩm.");
            }
            if(!dao.Xoa(maNCC))
            {
                return false;
            }
            ds.Remove(nccXoa);
            return true;
        }
        public ArrayList TimKiem(String tuKhoa)
        {
            if(string.IsNullOrWhiteSpace(tuKhoa))
            {
                return ds;
            }
            tuKhoa = tuKhoa.Trim().ToLower();
            ArrayList kq = new ArrayList();
            foreach(NhaCungCapDTO n in ds)
            {
                if(n.MaNCC.ToLower().Contains(tuKhoa) || n.TenNCC.ToLower().Contains(tuKhoa))
                {
                    kq.Add(n);
                }
            }
            return kq;
        }
        private void KiemTra(NhaCungCapDTO ncc)
        {
            if (ncc == null)
            {
                throw new ArgumentException("Thông tin nhà cung cấp không hợp lệ");
            }
            if(string.IsNullOrWhiteSpace(ncc.MaNCC))
            {
                throw new ArgumentException("Mã nhà cung cấp không được để trống");
            }
            if(string.IsNullOrWhiteSpace(ncc.TenNCC))
            {
                throw new ArgumentException("Tên nhà cung cấp không được để trống");
            }
            ncc.MaNCC = ncc.MaNCC.Trim();
            ncc.TenNCC = ncc.TenNCC.Trim();
            ncc.SDT = string.IsNullOrWhiteSpace(ncc.SDT) ? null : ncc.SDT.Trim();
            ncc.Email = string.IsNullOrWhiteSpace(ncc.Email) ? null : ncc.Email.Trim();
            ncc.DiaChi = string.IsNullOrWhiteSpace(ncc.DiaChi) ? null : ncc.DiaChi.Trim();

            if (ncc.MaNCC.Length > 10) throw new ArgumentException("Mã nhà cung cấp không quá 10 ký tự.");
            if (ncc.TenNCC.Length > 100) throw new ArgumentException("Tên nhà cung cấp không quá 100 ký tự.");
            if (ncc.SDT?.Length > 15) throw new ArgumentException("Số điện thoại không quá 15 ký tự.");
            if (ncc.Email?.Length > 100) throw new ArgumentException("Email không quá 100 ký tự.");
            if (ncc.DiaChi?.Length > 200) throw new ArgumentException("Địa chỉ không quá 200 ký tự.");
        }
    }
}