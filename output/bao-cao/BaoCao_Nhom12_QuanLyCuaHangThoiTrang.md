

---

TRƯỜNG ĐẠI HỌC SÀI GÒN

ĐỒ ÁN HỌC PHẦN

NGÔN NGỮ LẬP TRÌNH C#

BÁO CÁO ĐỒ ÁN

QUẢN LÝ CỬA HÀNG THỜI TRANG

Ứng dụng TaiFashion

Giảng viên hướng dẫn: Phùng Thái Thiên Trang

Nhóm thực hiện: Nhóm 12

| STT | Họ và tên | MSSV | Lớp |
| --- | --- | --- | --- |
| 1 | Nguyễn Thiên Tài | 3123411264 | DCT123C6 |

Tháng 12/2026


---

# I. GIỚI THIỆU ĐỀ TÀI

## 1. Bối cảnh và lý do chọn đề tài

Cửa hàng thời trang quản lý nhiều mẫu sản phẩm, mỗi mẫu có các biến thể theo kích cỡ và màu sắc. Khi ghi chép bằng sổ hoặc tệp rời, việc cập nhật hàng nhập, hàng bán và số lượng tồn dễ thiếu đồng bộ; tổng hợp doanh thu theo nhân viên, khách hàng hoặc sản phẩm mất nhiều thời gian.

TaiFashion gồm ứng dụng Windows Forms cho nghiệp vụ tại cửa hàng và website Blazor cho khách mua hàng, quản trị đơn đặt. Hai giao diện C# dùng chung BUS–DAO, DTO và SQL Server, nối quy trình từ danh mục, nhập kho, bán tại quầy đến đặt trực tuyến, xác nhận đơn và thống kê.

## 2. Mục tiêu và phạm vi

| Nhóm nghiệp vụ | Nội dung thực hiện |
| --- | --- |
| Danh mục | Loại sản phẩm, sản phẩm, biến thể, nhà cung cấp, khách hàng, nhân viên. |
| Giao dịch | Lập phiếu nhập và cộng tồn; lập hóa đơn bán hàng và trừ tồn trong transaction. |
| Tra cứu, báo cáo | Tìm trên ArrayList ở BUS; tìm nâng cao; xem chi tiết; tổng hợp theo kỳ và đối tượng. |
| Web và dữ liệu | Đăng ký/đăng nhập khách, giỏ hàng, đặt/duyệt/hủy đơn; Excel, PDF và tham số cửa hàng. |

## 3. Đối tượng sử dụng

Nhân viên dùng các chức năng danh mục và giao dịch được mở trong giao diện chính. Vai trò QuanLy được truy cập thêm quản lý nhân viên, thống kê và tham số hệ thống. Mã nhân viên đăng nhập được truyền vào màn hình bán hàng, nhập hàng để ghi nhận người lập chứng từ. Khách web đăng ký tài khoản riêng, đặt hàng và xem/hủy đơn của mình; quản lý dùng tài khoản nhân viên QuanLy để duyệt hoặc từ chối đơn trực tuyến.



---

# II. THIẾT KẾ MÔ HÌNH CƠ SỞ DỮ LIỆU

CSDL QuanLyCuaHangThoiTrang có 15 bảng trong script/script.sql. Sơ đồ dưới thể hiện các khóa chính, khóa ngoại và quan hệ giữa danh mục, chứng từ tại quầy và đơn đặt trực tuyến.

![Hình 1. Mô hình quan hệ CSDL; PK: khóa chính, FK: khóa ngoại.](hinh-anh/18_so_do_csdl.png)

Sản phẩm được phân loại và có nhiều biến thể. Hóa đơn/phiếu nhập lưu phần đầu chứng từ, CTHD/CTPN lưu các dòng hàng tham chiếu đến biến thể. Quan hệ nhà cung cấp–sản phẩm được biểu diễn qua SanPhamNCC.

TaiKhoanKhachHang liên kết hồ sơ khách để đăng nhập web; DonDatHang và CTDonDat lưu đơn trực tuyến. Đơn được xác nhận liên kết HoaDon qua MaHD. ThamSo lưu cấu hình dạng tên–giá trị và không có khóa ngoại. Quan hệ 1–N thể hiện phía một và phía nhiều của khóa ngoại; tính bắt buộc phụ thuộc ràng buộc NULL của từng cột.



---

# II. THIẾT KẾ CSDL (TIẾP)

## 1. Các bảng và dữ liệu chính

| Bảng | Khóa chính | Thuộc tính, vai trò chính |
| --- | --- | --- |
| LoaiSanPham | MaLoai | TenLoai duy nhất. |
| SanPham | MaSP | TenSP, MaLoai, ThuongHieu, HinhAnh. |
| BienTheSanPham | MaBT | MaSP, Size, MauSac, DonGiaNhap, DonGiaBan, SoLuongTon. |
| KhachHang | MaKH | HoTen, GioiTinh, NgaySinh, SDT duy nhất, Email, DiaChi. |
| NhanVien | MaNV | HoTen, TenDangNhap duy nhất, MatKhau, VaiTro và thông tin liên hệ. |
| NhaCungCap | MaNCC | TenNCC, SDT, Email, DiaChi. |
| PhieuNhap | MaPN | NgayNhap, MaNV, MaNCC, TongTien. |
| CTPN | MaPN + MaBT | SoLuong, DonGiaNhap, ThanhTien. |
| HoaDon | MaHD | NgayLap, MaNV, MaKH, TongTien, PhanTramGiam, ThanhTien. |
| CTHD | MaHD + MaBT | SoLuong, DonGia, ThanhTien. |
| SanPhamNCC | MaSP + MaNCC | Liên kết nhiều–nhiều sản phẩm và nhà cung cấp. |
| ThamSo | TenThamSo | GiaTri, MoTa. |
| DonDatHang / CTDonDat | MaDDH / MaDDH + MaBT | Đầu đơn, trạng thái, địa chỉ, người xử lý, MaHD và các dòng sản phẩm. |
| TaiKhoanKhachHang | MaKH | TenDangNhap duy nhất; MatKhau lưu PBKDF2; MaKH là khóa ngoại. |

## 2. Ràng buộc toàn vẹn

Mã nghiệp vụ chính dùng varchar(10); tên tiếng Việt dùng nvarchar; tiền dùng decimal(18,0); số lượng dùng int. CSDL kiểm tra số lượng chi tiết > 0, giá và tồn ≥ 0, giảm giá từ 0 đến 100; bộ (MaSP, Size, MauSac) là duy nhất. VaiTro chỉ nhận QuanLy hoặc NhanVien. Khóa ngoại bảo vệ các liên kết chứng từ và danh mục.



---

# III. CÁC CHỨC NĂNG CHÍNH

## 1. Đăng nhập và điều hướng

![Hình 2. Màn hình đăng nhập.](hinh-anh/01_dang_nhap.png)

![Hình 3. Màn hình chính với menu bên trái và vùng nội dung.](hinh-anh/02_man_hinh_chinh.png)

Đầu vào: Tên đăng nhập và mật khẩu.

Xử lý: FrmDangNhap gọi NhanVienBUS.DangNhap; BUS kiểm tra trường trống, DAO tra cứu bằng tham số @u, @p. Đúng tài khoản thì mở FrmChinh và truyền NhanVienDTO.

Đầu ra: Thông báo thất bại hoặc phiên giao diện mang thông tin nhân viên; đăng xuất trả về form đăng nhập và xóa ô mật khẩu.

Chú thích: biểu tượng con mắt đổi chế độ hiển thị mật khẩu; nút Đăng nhập/Enter xác nhận. Menu chọn chức năng đưa UserControl vào pnlNoiDung. Quyền truy cập hiện được kiểm tra tại FrmChinh; cần bổ sung kiểm tra quyền ở BUS khi mở rộng.



---

# III. CÁC CHỨC NĂNG CHÍNH (TIẾP)

## 2. Quản lý sản phẩm

![Hình 4. Danh sách sản phẩm, biến thể và vùng ảnh của dòng chọn.](hinh-anh/06_san_pham.png)

![Hình 5. Form sửa sản phẩm; nút “...” hỗ trợ chọn dữ liệu.](hinh-anh/07_form_san_pham.png)

Đầu vào: MaSP, TenSP, MaLoai; thương hiệu và đường dẫn ảnh tùy chọn.

Xử lý: SanPhamBUS.KiemTra kiểm tra bắt buộc, giới hạn mã 10 ký tự, tên 150, thương hiệu 50 và đường dẫn ảnh 255; Them/Sua/Xoa gọi DAO. Khi đổi dòng, giao diện lấy biến thể của MaSP và thử tải ảnh theo đường dẫn.

Đầu ra: Thông tin sản phẩm và các biến thể tương ứng; tổng tồn của sản phẩm là tổng tồn các biến thể.

Chú thích: bảng trên chọn mẫu sản phẩm; bảng dưới liệt kê size, màu, giá nhập, giá bán và tồn. Nút Nhập Excel/Xuất Excel phục vụ trao đổi danh mục. Vùng ảnh có thể trống khi tệp không được tìm thấy; cần giữ thư mục image đúng vị trí khi chạy.



---

# III. CÁC CHỨC NĂNG CHÍNH (TIẾP)

## 3. Quản lý biến thể và tìm kiếm nâng cao

![Hình 6. Biến thể sản phẩm và các điều kiện tìm nâng cao.](hinh-anh/08_bien_the.png)

Đầu vào: Mã biến thể, mã sản phẩm, size, màu, giá nhập/bán, tồn; từ khóa và điều kiện số.

Xử lý: BienTheSanPhamBUS kiểm tra dữ liệu, không nhận giá hoặc tồn âm; cặp sản phẩm–size–màu được bảo vệ duy nhất ở CSDL. Tìm nâng cao duyệt danh sách ArrayList ngay trong BUS.

Đầu ra: Danh sách biến thể thỏa điều kiện hoặc kết quả CRUD; các tổng tồn được tính theo dữ liệu biến thể.

## Biểu thức tìm kiếm

Điều kiện chữ: từ khóa rỗng hoặc xuất hiện trong mã biến thể, mã sản phẩm, màu sắc. Điều kiện số: chọn Giá nhập, Giá bán hoặc Tồn kho và phép >, ≥, <, ≤, =, <>. Hai điều kiện kết hợp AND/OR; chọn NOT thì phủ định toàn bộ kết quả kết hợp.

Ví dụ: từ khóa “Xanh”, trường Tồn kho, toán tử >, giá trị 10, AND → tìm biến thể có mã/màu chứa “xanh” và tồn > 10. Nếu bật NOT thì trả các biến thể không thỏa biểu thức đó. Khi dùng OR với từ khóa rỗng, điều kiện chữ đúng nên mọi biến thể đều khớp trước khi phủ định.

Hàm chính: TimKiem(string), TimNangCao(tuKhoa, noiLogic, truongSo, phepToan, giaTriSo, phuDinh), SoSanh và TinhTongTonTheoMaSP. Tìm kiếm là thao tác đọc và không cập nhật CSDL.



---

# III. CÁC CHỨC NĂNG CHÍNH (TIẾP)

## 4. Danh mục, khách hàng và nhân viên

![Hình 7. Loại sản phẩm — bảng danh sách và các nút thao tác.](hinh-anh/04_loai_san_pham_bao_cao.png)

![Hình 8. Nhà cung cấp — bảng danh sách và các nút thao tác.](hinh-anh/05_nha_cung_cap_bao_cao.png)

![Hình 9. Khách hàng — bảng danh sách và các nút thao tác.](hinh-anh/09_khach_hang_bao_cao.png)

![Hình 10. Nhân viên và tài khoản — bảng danh sách và các nút thao tác.](hinh-anh/10_nhan_vien_bao_cao.png)

Đầu vào: Mã, tên và thông tin liên hệ theo thực thể; nhân viên có tên đăng nhập, mật khẩu, vai trò.

Xử lý: GUI mở form thêm/sửa; BUS chuẩn hóa, kiểm tra trùng mã và dữ liệu bắt buộc rồi gọi DAO. ArrayList chỉ cập nhật sau khi thao tác CSDL thành công; TimKiem duyệt danh sách trong BUS.

Đầu ra: Danh sách mới hoặc thông báo lỗi; mã bị khóa khi sửa và xóa cần xác nhận.

Loại sản phẩm kiểm tra trùng tên; không xóa loại đã có sản phẩm hoặc nhà cung cấp đã phát sinh. Khách hàng phải có mã, họ tên, SĐT gồm chữ số và duy nhất; ngày sinh không ở tương lai. Nhân viên có tên đăng nhập duy nhất và vai trò QuanLy/NhanVien; không tự xóa tài khoản đang dùng hoặc nhân viên đã có chứng từ. Đăng nhập nhân viên hiện vẫn theo cách đối chiếu trực tiếp của desktop.



---

# III. CÁC CHỨC NĂNG CHÍNH (TIẾP)

## 5. Nhập hàng và tăng tồn kho

![Hình 11. Form lập phiếu nhập hàng.](hinh-anh/12_lap_phieu_nhap.png)

![Hình 12. Danh sách phiếu nhập và phần chi tiết bên dưới.](hinh-anh/11_phieu_nhap_gon.png)

Đầu vào: Mã phiếu, ngày nhập, nhân viên, nhà cung cấp và các dòng biến thể–số lượng–giá nhập.

Xử lý: PhieuNhapBUS.ThemPhieuNhap kiểm tra chi tiết, tính tiền; PhieuNhapDAO lưu đầu phiếu, CTPN, cộng tồn và cập nhật giá nhập trong cùng SqlTransaction. Lỗi ở bất kỳ bước nào thì rollback.

Đầu ra: Phiếu nhập và chi tiết đã lưu; tồn mới = tồn cũ + lượng nhập.

Công thức: thành tiền dòng = số lượng × đơn giá nhập; tổng phiếu = Σ thành tiền dòng. Số lượng phải > 0, giá nhập ≥ 0 và không lặp biến thể trong một phiếu. Chọn đầu phiếu trên DataGridView để gọi LayChiTiet và hiện CTPN bằng ListView.



---

# III. CÁC CHỨC NĂNG CHÍNH (TIẾP)

## 6. Bán hàng và lập hóa đơn

![Hình 13. Giỏ hàng nhập thử trên giao diện; chưa lưu vào CSDL.](hinh-anh/13_ban_hang_nhap_thu.png)

Màn hình gồm mã hóa đơn, chọn khách hàng/biến thể bằng nút “...”, số lượng, đơn giá bán khóa nhập, phần trăm giảm và bảng giỏ hàng. Các nút Thêm/Xóa chỉ thay đổi giỏ tạm; nút thanh toán gọi BUS lưu chứng từ.

Đầu vào: HoaDonDTO và ArrayList chứa các đối tượng CTHDDTO; mã nhân viên từ phiên đăng nhập.

Xử lý: HoaDonBUS.ThemHoaDon kiểm tra mã, khách hàng, nhân viên, giảm 0–100%, ít nhất một dòng, lượng > 0, giá ≥ 0 và không trùng biến thể. BUS tính lại tiền trước khi gọi DAO.

Đầu ra: Hóa đơn, CTHD và tồn kho đã cập nhật; chỉ thêm hóa đơn vào danh sách BUS sau khi DAO thành công.

## Công thức tính tiền

Thành tiền dòng = số lượng × đơn giá. Tổng tiền T = Σ thành tiền dòng. Tiền giảm = T × p/100. Tiền thanh toán = Round(T − T × p/100, 0, AwayFromZero). Tiền dùng decimal và làm tròn đến đồng khi lưu.

Ví dụ minh họa: mua 2 sản phẩm giá 290.000đ, giảm 10% → T = 580.000đ, giảm 58.000đ, thanh toán 522.000đ. Đây là ví dụ tính toán; ảnh giỏ hàng chỉ phục vụ mô tả và không tạo giao dịch mới.



---

# III. CÁC CHỨC NĂNG CHÍNH (TIẾP)

## 7. Xem hóa đơn, chi tiết và in PDF

![Hình 14. Hóa đơn dạng cha–con; chi tiết được hiển thị bằng ListView.](hinh-anh/14_hoa_don.png)

Bảng trên hiển thị mã hóa đơn, thời điểm lập, nhân viên, khách hàng, tổng tiền, giảm giá và thanh toán. Chọn một dòng sẽ gọi HoaDonBUS.LayChiTiet(maHD) để hiển thị các biến thể, số lượng, đơn giá và thành tiền ở phần dưới. Ô từ khóa tìm mã hóa đơn, mã nhân viên hoặc mã khách hàng trên ArrayList.

Đầu vào: Mã hóa đơn đang chọn; đường dẫn PDF khi người dùng bấm In PDF.

Xử lý: UcHoaDon.BtnInPDF_Click lấy đầu hóa đơn và CTHD qua BUS; đọc tên/địa chỉ/số điện thoại cửa hàng từ ThamSoBUS; dùng PrintDocument với máy in Microsoft Print to PDF.

Đầu ra: Tệp hóa đơn PDF gồm thông tin cửa hàng, mã/ngày lập, nhân viên, khách hàng, các dòng hàng, tổng tiền, giảm giá và thanh toán; có xử lý phân trang.

## Bảo đảm tồn kho khi lưu bán hàng

HoaDonDAO.ThemHoaDon dùng một SqlConnection và một transaction cho cả đầu hóa đơn, CTHD và trừ tồn. Câu UPDATE chỉ thực hiện khi SoLuongTon ≥ lượng bán; nếu không cập nhật được dòng nào thì phát sinh lỗi và rollback toàn bộ, tránh bán vượt tồn khi có thao tác đồng thời.

Ứng dụng hiện có lập mới và xem chứng từ; chưa cung cấp luồng sửa/hủy hóa đơn kèm hoàn kho. Muốn mở rộng phải thiết kế điều chỉnh tồn và lịch sử chứng từ đồng bộ.



---

# III. CÁC CHỨC NĂNG CHÍNH (TIẾP)

## 8. Thống kê và tổng quan cửa hàng

![Hình 15. Thống kê năm 2026, theo nhân viên và bốn quý.](hinh-anh/15_thong_ke.png)

Đầu vào: Kiểu lọc ngày/tháng/quý/năm, kỳ, năm và đối tượng nhân viên/khách hàng/sản phẩm.

Xử lý: UcThongKe đổi bộ lọc thành khoảng ngày để tính ba thẻ; ThongKeBUS/DAO truy vấn và tạo bảng tổng hợp Q1–Q4, TC. BUS thêm dòng TC cuối bảng.

Đầu ra: Tổng thu bán hàng, tổng chi nhập hàng, chênh lệch thu–chi và bảng tổng hợp theo đối tượng.

Tổng thu = Σ HoaDon.ThanhTien; tổng chi = Σ PhieuNhap.TongTien; chỉ tiêu mang nhãn “Lợi nhuận (Thu − Chi)” = tổng thu − tổng chi. Đây là chênh lệch bán hàng với chi nhập trong kỳ, chưa phải lợi nhuận kế toán vì chưa phân bổ giá vốn hàng đã bán và chi phí vận hành.

Q1–Q4 tổng hợp tiền theo quý; TC = Q1 + Q2 + Q3 + Q4. Với sản phẩm theo quý, tiền dòng được phân bổ giảm giá hóa đơn theo tỷ lệ rồi tổng hợp/làm tròn. Các hàm theo nhân viên/khách hàng cộng tiền sau giảm giá của đầu hóa đơn.

Trong giao diện hiện tại, ba thẻ theo khoảng kỳ chọn nhưng bảng Q1–Q4 luôn trình bày cả năm được chọn (hoặc năm của Đến ngày). Hàm ThongKeTheoSanPham theo khoảng ngày hiện cộng tiền chi tiết trước giảm giá; khi đối chiếu cần phân biệt với bảng quý đã phân bổ giảm giá.

## Tổng quan cửa hàng

UcTongQuan dùng lại ThongKeBUS và HoaDonBUS: doanh thu = tổng HoaDon.ThanhTien, số hóa đơn = COUNT(*) theo kỳ; số sản phẩm và tổng tồn là dữ liệu hiện tại. BUS lọc từ đầu ngày đến trước đầu ngày kế tiếp của ngày cuối để lấy đủ giao dịch; bảng hiển thị TOP 10 hóa đơn gần nhất. Khoảng ngày ngược bị từ chối, tổng rỗng trả 0.



---

# III. CÁC CHỨC NĂNG CHÍNH (TIẾP)

## 9. Excel, tham số và form chọn dữ liệu

![Hình 16. Tham số cửa hàng được quản lý theo tên–giá trị.](hinh-anh/16_tham_so_gon.png)

## a. Nhập và xuất Excel

Đầu vào: Tệp .xlsx hoặc danh sách sản phẩm hiện có.

Xử lý: UcSanPham dùng ClosedXML, đọc worksheet đầu từ dòng 2; mỗi dòng tạo SanPhamDTO rồi gọi spBUS.Them. Xuất tạo sheet SanPham với các cột MaSP, TenSP, MaLoai, ThuongHieu, HinhAnh.

Đầu ra: Tệp danh sách sản phẩm hoặc số dòng nhập thành công, số dòng lỗi/trùng. Nhập theo từng dòng; không có transaction chung cho toàn tệp.

MaLoai phải có sẵn trước khi nhập. Các dòng hợp lệ có thể đã được ghi dù dòng khác lỗi. Bản hiện tại tổng hợp số lỗi, chưa nêu chi tiết lỗi theo số dòng. Tệp mẫu được cung cấp tại output/SanPham_Demo_Import.xlsx.

## b. Tham số hệ thống

ThamSoBUS có LayGiaTri, Them, Sua, Xoa, TimKiem; đầu vào là TenThamSo, GiaTri, MoTa. Tên tham số tối đa 50 ký tự, giá trị/mô tả tối đa 200. In hóa đơn dùng TenCuaHang, DiaChiCuaHang, SoDienThoai; chỉ QuanLy mở được màn hình cấu hình từ FrmChinh.

## c. Trao đổi dữ liệu giữa form

Các form chọn loại, sản phẩm, nhà cung cấp, khách hàng và biến thể mở từ nút “...”. Ví dụ FrmChonBienThe trả MaBTChon, MoTaChon, DonGiaNhapChon, DonGiaBanChon, TonKhoChon bằng thuộc tính static. Form gọi chỉ nhận khi DialogResult.OK; các giá trị chọn được reset trong constructor.



---

# III. WEBSITE VÀ ĐƠN ĐẶT HÀNG

## 10. Tài khoản khách hàng, giỏ hàng và đặt hàng

![Hình 17. Biểu mẫu đăng ký và giỏ hàng trên web (dữ liệu kiểm thử).](hinh-anh/24_tai_khoan_gio_web.png)

Đầu vào: Đăng ký: tên đăng nhập, họ tên, SĐT, email tùy chọn, mật khẩu và xác nhận.

Xử lý: TaiKhoanKhachHangBUS kiểm tra dữ liệu, băm PBKDF2-SHA256 với salt ngẫu nhiên; DAO ghi KhachHang và TaiKhoanKhachHang trong cùng transaction. Trùng tên/SĐT thì rollback.

Đầu ra: Tài khoản khách và cookie đăng nhập; đăng nhập sai báo lỗi. Mật khẩu băm có phiên bản, vừa varchar(64).

Trang chủ đọc SanPham/BienTheSanPham, lọc tên, loại và thương hiệu; khách chọn size/màu và thêm giỏ. Giỏ cookie được bảo vệ, chỉ giữ mã biến thể–số lượng; cho cập nhật/xóa, tối đa 30 biến thể, mỗi dòng 1–99. Khách phải đăng nhập trước khi đặt, nhập địa chỉ 10–200 ký tự và ghi chú tối đa 200 ký tự.

Đầu vào: Danh sách MaBT–SoLuong, địa chỉ và ghi chú; MaKH lấy từ phiên đăng nhập.

Xử lý: DonDatHangBUS.DatHang kiểm tra; DAO đọc lại giá/tồn, tính tổng và lưu đầu đơn cùng CTDonDat trong transaction. Token 30 phút gắn mã đơn cố định chống gửi lặp.

Đầu ra: Đơn ChoXacNhan, chưa giữ/trừ kho; xóa giỏ và chọn đơn mới trong main–subform.

Công thức: tiền dòng = số lượng × giá bán hiện tại; TongTien = tổng tiền dòng, PhanTramGiam = 0 và ThanhTien = TongTien khi khách đặt. Giá, tổng tiền, mức giảm và mã khách do trình duyệt tự gửi không được tin cậy.



---

# III. ĐƠN ĐẶT HÀNG: MAIN–SUBFORM

## 11. Quản lý đơn và sản phẩm trên cùng màn hình

![Hình 18. Main ở trên chiếm 2/3, subform ở dưới chiếm 1/3 chiều cao.](hinh-anh/20_don_dat_main_sub.png)

Main hiển thị mã/ngày đặt, khách hàng, địa chỉ, thành tiền và trạng thái. Subform hiển thị CTDonDat của dòng chọn: sản phẩm, size, màu, số lượng, đơn giá, thành tiền; kèm thông tin nhận hàng và nút xử lý. Chọn mã bằng chuột hoặc Tab/Enter tô sáng dòng và nạp bảng con ngay cùng trang, giữ danh sách cha.

Đầu vào: Từ khóa, trạng thái và mã đơn đang chọn.

Xử lý: OrderWorkspace.razor.cs gọi LayChoQuanLy hoặc LayCuaKhach, lọc danh sách rồi chỉ chọn mã còn trong kết quả. Mặc định chọn dòng đầu; hết kết quả xóa subform. ChiTietChoQuanLy/ChiTietCuaKhach nạp các dòng con.

Đầu ra: Hai bảng đồng bộ. Khách chỉ thấy đơn của mình, quản lý thấy tất cả đơn; không mở trang chi tiết riêng.

Desktop dùng hai hàng 2fr–1fr trong khung 840px, khoảng cách 16px; hai vùng cuộn riêng. Điện thoại dùng chiều cao linh hoạt. Các nút duyệt, từ chối hoặc hủy nằm ngay subform; chỉ hiển thị khi đơn đang chờ xác nhận.



---

# III. XỬ LÝ ĐƠN VÀ LIÊN KẾT HÓA ĐƠN

## 12. Trạng thái và quyền xử lý

| Chuyển trạng thái | Người thực hiện | Kết quả |
| --- | --- | --- |
| Tạo → ChoXacNhan | Khách đăng nhập | Lưu DonDatHang + CTDonDat; chưa trừ tồn. |
| ChoXacNhan → DaHuy | Chính chủ đơn | Hủy đơn chờ; không phát sinh hóa đơn. |
| ChoXacNhan → TuChoi | Quản lý | Ghi lý do, nhân viên và thời điểm xử lý; không đổi tồn. |
| ChoXacNhan → DaXacNhan | Quản lý | Tạo HoaDon/CTHD, trừ tồn, ghi MaHD và người/thời điểm xử lý. |

## a. Xác nhận đơn

Đầu vào: MaDDH, thao tác và MaNV từ phiên quản trị.

Xử lý: DonDatHangBUS.XuLy kiểm tra vai trò và mã; DAO khóa đầu đơn bằng UPDLOCK/HOLDLOCK, chỉ xử lý ChoXacNhan. DAO tạo hóa đơn từ tiền/chi tiết đã lưu, UPDATE tồn với điều kiện đủ hàng, ghi CTHD và cập nhật đơn trong cùng connection/transaction.

Đầu ra: MaHD và trạng thái DaXacNhan khi commit. Thiếu tồn hoặc lỗi thì rollback tất cả; hai lần duyệt đồng thời chỉ thành công một lần.

## b. Hủy và từ chối

Huy(maDon, maKH) chỉ UPDATE khi MaKH thuộc phiên và đơn đang chờ. XuLy(..., duyet=false, lyDo) yêu cầu quản lý và lý do 1–200 ký tự, ghi TuChoi, MaNVXuLy, NgayXuLy, LyDoTuChoi. Không hủy/duyệt lại đơn đã kết thúc; chưa có luồng hoàn kho cho đơn đã xác nhận.

## c. Phiên, phân quyền và đồng bộ desktop

Trang và endpoint kiểm tra vai trò; BUS/DAO kiểm tra lại quyền quản lý. Khách không đọc/hủy được đơn người khác; MaKH và MaNV lấy từ cookie xác thực HttpOnly. Mọi POST dùng antiforgery; đăng nhập giới hạn tần suất. Hóa đơn web xuất hiện trong danh sách/thống kê desktop khi nạp lại dữ liệu. Chưa tích hợp thanh toán trực tuyến hoặc vận chuyển.

Các file .razor giữ markup/binding; partial class .razor.cs giữ inject, tham số và xử lý tải/lọc. ShopEndpoints.cs nhận POST, ShopSession.cs giữ phiên/giỏ; nghiệp vụ ở BUS và SQL/transaction ở DAO. Không dùng biến static để chia sẻ tài khoản giữa người dùng web.



---

# IV. HƯỚNG DẪN CÀI ĐẶT ĐỒ ÁN

## 1. Cấu trúc thư mục và phân lớp

![Hình 19. Source desktop và web; lược bỏ bin, obj và tài liệu phụ.](hinh-anh/19_cay_thu_muc.png)

GUI nhận dữ liệu từ control, hiển thị và gọi BUS. BUS kiểm tra nghiệp vụ, quản lý ArrayList, tìm kiếm và tính tiền. DAO truy cập CSDL, ánh xạ DTO và quản lý transaction. DTO chứa dữ liệu trao đổi. Luồng xử lý chính: GUI → BUS → DAO → SQL Server; kết quả trả theo chiều ngược lại.

Tham chiếu: GUI và Web → BUS, DTO; BUS → DAO, DTO; DAO → DTO. Web nằm tại GUI/Web, là project riêng trong solution; .razor.cs chứa code-behind, Services nhận HTTP và quản lý phiên. MyConnection cung cấp SqlConnection mới cho mỗi lần truy cập. SqlHelper hỗ trợ ExecuteQuery trả DataTable và ExecuteNonQuery trả số dòng ảnh hưởng; nghiệp vụ nhiều câu lệnh dùng connection/transaction riêng trong DAO.

## 2. Công cụ, phiên bản và nơi tải

| Công cụ/thư viện | Yêu cầu và đường dẫn chính thức |
| --- | --- |
| .NET / IDE | .NET SDK 10 hoặc SDK hỗ trợ net10.0; IDE hỗ trợ WinForms. https://dotnet.microsoft.com/download/dotnet/10.0 |
| SQL Server / SSMS | Script gốc dùng compatibility 170 (SQL Server 2025). https://www.microsoft.com/sql-server/sql-server-downloads ; https://aka.ms/ssms |
| NuGet | Microsoft.Data.SqlClient 7.1.1; ClosedXML 0.105.1. https://www.nuget.org/packages/Microsoft.Data.SqlClient/7.1.1 ; https://www.nuget.org/packages/ClosedXML/0.105.1 |



---

# IV. HƯỚNG DẪN CÀI ĐẶT (TIẾP)

## 3. Khởi tạo cơ sở dữ liệu

Bước 1. Cài SQL Server, bật dịch vụ và kết nối bằng SSMS. Chạy script/script.sql trên instance đích. Đây là script tạo CSDL mới: nếu CSDL cùng tên đã tồn tại, kiểm tra hoặc dùng instance thử nghiệm trước khi thực thi, tránh thao tác ghi đè ngoài ý muốn.

Bước 2. Script có đường dẫn vật lý .mdf/.ldf theo máy tạo script. Khi chuyển máy, sửa FILENAME về thư mục DATA hợp lệ hoặc thay riêng phần CREATE DATABASE bằng lệnh bên dưới; giữ phần USE và CREATE TABLE tiếp theo. Compatibility 170 và tùy chọn SQL Server 2025 cần được điều chỉnh phù hợp nếu dùng phiên bản cũ hơn.

```text
CREATE DATABASE QuanLyCuaHangThoiTrang;
```

Bước 3. Dữ liệu mẫu có trong script/them-du-lieu-san-pham.sql và script/them-du-lieu-day-du.sql. Đọc điều kiện kiểm tra trùng, thứ tự và nội dung từng script trước khi chạy; chọn bộ dữ liệu phù hợp, không chạy chồng tùy ý. Tài khoản demo phải lấy từ bộ dữ liệu thực tế đã nạp.

## 4. Cấu hình kết nối

Mở DAO/MyConnection.cs và điều chỉnh chuỗi kết nối theo instance đang cài. Cấu hình hiện tại dùng SQL Server mặc định trên máy local và Windows Authentication:

```text
Server=.; Database=QuanLyCuaHangThoiTrang;
Trusted_Connection=True; TrustServerCertificate=True
```

Nếu dùng SQL Express, đổi Server thành tên instance tương ứng, ví dụ .\SQLEXPRESS. Tài khoản Windows chạy ứng dụng phải có quyền CSDL cần thiết. Đối với C# string thường, ký tự gạch chéo ngược cần được escape hoặc dùng chuỗi @"...". Tiếng Việt lưu qua nvarchar; không dùng tùy chọn kết nối của MySQL cho SqlClient.

## 5. Khôi phục thư viện và chạy ứng dụng

```text
dotnet restore QuanLyCuaHangThoiTrang.slnx
dotnet build QuanLyCuaHangThoiTrang.slnx
dotnet run --project GUI/GUI.csproj
dotnet run --project GUI/Web/Web.csproj --launch-profile http
```

Trong IDE, mở solution .slnx, chọn GUI (desktop) hoặc Web làm startup project. Web: http://localhost:5163; quản trị: /quan-tri/dang-nhap, dùng tài khoản QuanLy. Nếu cổng đã bị chiếm, dừng phiên web cũ trước khi chạy lại. Biến TAIFASHION_CONNECTION_STRING cho phép đổi kết nối web. Giữ thư mục image để tải ảnh; bật máy in Microsoft Print to PDF để xuất hóa đơn. Khi build lại, đóng bản ứng dụng đang chạy để DLL không bị khóa. Không cần cài Microsoft Excel để ClosedXML đọc/ghi .xlsx.



---

# IV. KIỂM TRA VÀ KỊCH BẢN DEMO

## 6. Kết quả kiểm tra đã thực hiện

Ngày 04/12/2026, build toàn solution desktop/web thành công (0 lỗi). Còn cảnh báo NuGet của System.Security.Cryptography.Pkcs 9.0.18; cần rà soát khi triển khai. Bộ statistics-smoke đạt 6/6 kiểm tra thống kê quý.

Web đạt 46/46 kiểm tra tự động trên CSDL thử độc lập: đăng ký/trùng dữ liệu, đăng nhập, quyền khách/quản lý, giá giả, đặt lặp, duyệt đồng thời và rollback thiếu kho. Kiểm tra trình duyệt xác nhận chọn dòng cập nhật subform, tỷ lệ 2/3–1/3, lọc/xóa chọn và bố cục điện thoại. CSDL thử được xóa sau khi chạy, không ghi vào dữ liệu cửa hàng.

Ảnh desktop và web trong báo cáo được chụp từ mã chạy. Ảnh web sử dụng dữ liệu kiểm thử; giỏ bán hàng desktop chỉ nhập trong bộ nhớ. Nhật ký build, kiểm tra và ảnh minh chứng được đóng gói cùng báo cáo.

## 7. Kịch bản demo đề xuất khi bảo vệ

| Bước | Thao tác và kết quả cần quan sát |
| --- | --- |
| 1 | Đăng nhập đúng/sai; tài khoản nhân viên không mở mục chỉ dành cho quản lý. |
| 2 | Tạo loại, nhà cung cấp, sản phẩm và biến thể trên CSDL demo; thử trùng mã. |
| 3 | Lập phiếu nhập 5 đơn vị; đối chiếu tổng phiếu và tồn tăng đúng 5. |
| 4 | Bán 2 đơn vị, giảm 10%; đối chiếu tiền và tồn giảm đúng 2; thử bán vượt tồn. |
| 5 | Chọn hóa đơn/phiếu nhập để xem ListView; tìm nâng cao AND/OR/NOT. |
| 6 | Xem bảng Q1–Q4 theo ba đối tượng; thử khoảng ngày ngược và kỳ không có dữ liệu. |
| 7 | Xuất/nhập Excel, in PDF; trên web đăng ký, đặt hàng, chọn đơn ở main và xem subform. |
| 8 | Quản trị duyệt/từ chối đơn, khách hủy đơn chờ; đối chiếu hóa đơn và tồn trên desktop. |

Các bước trên là kịch bản bảo vệ; kết quả kiểm thử đã chạy được nêu riêng ở trên. Hướng dẫn và kiểm tra web: GUI/Web/README.md và tests/web_smoke.py; bằng chứng tại output/web-verification và nhật ký build.



---

# V. SẢN PHẨM ĐỒ ÁN VÀ KẾT LUẬN

## 1. Thành phần bàn giao

Mã nguồn gồm solution, năm project GUI, Web, BUS, DAO, DTO, script CSDL, ảnh sản phẩm, bộ kiểm thử và tệp Excel demo. Tải tại GitHub bằng Code → Download ZIP hoặc sao chép repository. Hướng dẫn cài đặt nằm trong README.md và GUI/Web/README.md.

Báo cáo Word/PDF và hình minh họa được lưu tại output/bao-cao trong repository. Bản PDF khổ A4 gồm 20 trang, font Times New Roman 13, sẵn sàng in ở tỷ lệ 100%.

Repository mã nguồn:

[https://github.com/Tai015/QuanLyCuaHangThoiTrangCSharp](https://github.com/Tai015/QuanLyCuaHangThoiTrangCSharp)

Thư mục báo cáo Word/PDF:

[https://github.com/Tai015/QuanLyCuaHangThoiTrangCSharp/tree/main/output/bao-cao](https://github.com/Tai015/QuanLyCuaHangThoiTrangCSharp/tree/main/output/bao-cao)

## 2. Kết quả đạt được

Đề tài hiện thực hệ thống quản lý cửa hàng thời trang gồm desktop Windows Forms và web Blazor với cấu trúc GUI–BUS–DAO và DTO. Các quy trình chính gồm quản lý danh mục, biến thể size/màu, nhập hàng, bán hàng, tra cứu chứng từ, thống kê quý, Excel, PDF, đăng ký/đăng nhập khách và main–subform đặt/duyệt/hủy đơn web. Transaction gắn chứng từ với thay đổi tồn giúp bảo đảm tính toàn vẹn khi lưu giao dịch.

## 3. Hạn chế và hướng phát triển

Tài khoản khách đã băm mật khẩu và phân quyền; tài khoản nhân viên còn dùng cách đăng nhập desktop. Cần hoàn thiện băm mật khẩu nhân viên, phân quyền desktop, làm mới bộ nhớ danh sách khi nhiều cửa sổ hoặc máy cùng cập nhật, sửa/hủy chứng từ kèm điều chỉnh kho, và thông báo chi tiết dòng lỗi Excel. Chỉ tiêu thu–chi cần mở rộng thành tính giá vốn/chi phí nếu sử dụng như báo cáo lợi nhuận kế toán.

Định hướng tiếp theo là chuẩn hóa cách phân bổ giảm giá giữa các báo cáo, bổ sung kiểm thử giao dịch và nhiều người dùng, cập nhật phụ thuộc có cảnh báo, sao lưu/phục hồi và bổ sung thanh toán, vận chuyển cho luồng đặt hàng hiện có.

## 4. Tài liệu tham khảo

[1] C-w4-YeuCauDoAn.pdf; C-w7-YeuCauDoAn.pdf, tài liệu yêu cầu học phần trong thư mục dự án.
[2] Mã nguồn GUI, BUS, DAO, DTO và script/script.sql của đồ án.
[3] Microsoft Learn: https://learn.microsoft.com/dotnet/desktop/winforms/ ; https://learn.microsoft.com/sql/relational-databases/
[4] ClosedXML Documentation: https://docs.closedxml.io/ .

