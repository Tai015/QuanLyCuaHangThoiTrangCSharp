using System.Collections;
using DAO;
using DTO;
namespace BUS
{
    public class LoaiSanPhamBUS
    {
        private readonly LoaiSanPhamDAO loaiSanPhamDAO = new LoaiSanPhamDAO();
        private ArrayList ds = new ArrayList();
        public LoaiSanPhamBUS()
        {
            ds = loaiSanPhamDAO.LayDanhSach();
        }
        public ArrayList LayDanhSach()
        {
            return ds;
        }
        public bool Them(LoaiSanPhamDTO loai)
        {
            KiemTra(loai);
            foreach(LoaiSanPhamDTO l in ds)
            {
                if(l.MaLoai.ToLower() == loai.MaLoai.ToLower())
                {
                    throw new ArgumentException("Mã loại sản phẩm đã tồn tại.");
                }
                if(l.TenLoai.ToLower() == loai.TenLoai.ToLower())
                {
                    throw new ArgumentException("Tên loại sản phẩm đã tồn tại.");
                }
            }
            if(!loaiSanPhamDAO.Them(loai)) return false;
            ds.Add(loai);
            return true;
        }
        public bool Sua(LoaiSanPhamDTO loai)
        {
            KiemTra(loai);
            LoaiSanPhamDTO? loaiCanSua = null;
            foreach(LoaiSanPhamDTO l in ds)
            {
                if(l.MaLoai.ToLower() == loai.MaLoai.ToLower())
                {
                    loaiCanSua = l;
                }
                else if(l.TenLoai.ToLower() == loai.TenLoai.ToLower())
                {
                    throw new ArgumentException("Tên loại sản phẩm đã được loại khác sử dụng");
                }
            }
            if(loaiCanSua == null)
            {
                throw new ArgumentException("Loại sản phẩm cần sửa không tồn tại");
            }
            if(!loaiSanPhamDAO.Sua(loai))
            {
                return false;
            }
            loaiCanSua.TenLoai = loai.TenLoai;
            return true;
        }
        public bool Xoa(String maLoai)
        {
            if(string.IsNullOrWhiteSpace(maLoai))
            {
                throw new ArgumentException("Vui lòng chọn loại sản phẩm cần xóa");
            }
            maLoai = maLoai.Trim();

            LoaiSanPhamDTO? loaiCanXoa = null;
            foreach(LoaiSanPhamDTO l in ds)
            {
                if(l.MaLoai.ToLower() == maLoai.ToLower())
                {
                    loaiCanXoa = l;
                    break;
                }
            }
            if(loaiCanXoa == null)
            {
                throw new ArgumentException("Loại sản phẩm cần xóa không tồn tại.");
            }
            if(loaiSanPhamDAO.DaCoSanPham(maLoai))
            {
                throw new ArgumentException("Không thể xóa loại đang có sản phẩm");
            }
            if(!loaiSanPhamDAO.Xoa(maLoai))
            {
                return false;
            }
            ds.Remove(loaiCanXoa);
            return true;
        }
        public ArrayList TimKiem(string tuKhoa)
        {
            if(string.IsNullOrWhiteSpace(tuKhoa))
            {
                return ds;
            }
            tuKhoa = tuKhoa.Trim().ToLower();
            ArrayList kq = new ArrayList();
            foreach(LoaiSanPhamDTO l in ds)
            {
                if(l.MaLoai.ToLower().Contains(tuKhoa) || l.TenLoai.ToLower().Contains(tuKhoa))
                {
                    kq.Add(l);
                }
            }
            return kq;
        }
        private void KiemTra(LoaiSanPhamDTO loai)
        {
            if(loai == null)
            {
                throw new ArgumentException("Thông tin loại sản phẩm không hợp lệ");
            }
            if(string.IsNullOrWhiteSpace(loai.MaLoai))
            {
                throw new ArgumentException("Mã loại sản phẩm không được để trống");
            }
            if(string.IsNullOrWhiteSpace(loai.TenLoai))
            {
                throw new ArgumentException("Tên loại sản phẩm không được để trống");
            }
            loai.MaLoai = loai.MaLoai.Trim();
            loai.TenLoai = loai.TenLoai.Trim();
            if(loai.MaLoai.Length > 10)
            {
                throw new ArgumentException("Mã loại sản phẩm không quá 10 ký tự.");
            }
            if(loai.TenLoai.Length > 100)
            {
                throw new ArgumentException("Tên loại sản phẩm không quá 100 ký tự.");
            }
        }
        
    }
    
}