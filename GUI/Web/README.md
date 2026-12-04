# TaiFashion Web — Nhóm 12

Web Blazor ASP.NET Core .NET 10, dùng chung DTO–BUS–DAO và SQL Server với ứng dụng Windows Forms.

## Chạy tại máy

Cài .NET SDK 10 trở lên, SQL Server và tạo CSDL bằng `script/script.sql` nếu máy chưa có CSDL. Dự án hiện có sẵn các bảng cần dùng, không cần thêm bảng hoặc thay cấu trúc.

Tại thư mục chứa `QuanLyCuaHangThoiTrang.slnx`:

```powershell
dotnet run --project GUI/Web/Web.csproj --launch-profile http
```

Mở **http://localhost:5163**. Trong Visual Studio có thể chọn `Web` làm startup project để chạy website, hoặc `GUI` để chạy desktop. `GUI.csproj` đã loại phần mã trong thư mục Web khỏi quá trình biên dịch WinForms.

Mặc định kết nối instance `.` bằng Windows Authentication, database `QuanLyCuaHangThoiTrang`. Để đổi CSDL cho web, thiết lập biến môi trường trong terminal chạy ứng dụng:

```powershell
$env:TAIFASHION_CONNECTION_STRING = 'Server=.;Database=QuanLyCuaHangThoiTrang;Integrated Security=True;TrustServerCertificate=True'
dotnet run --project GUI/Web/Web.csproj --launch-profile http
```

Hoặc đặt cấu hình `ConnectionStrings:TaiFashion` bằng .NET user secrets/biến môi trường `ConnectionStrings__TaiFashion`. Nếu có giá trị này, web ưu tiên nó. Không ghi thông tin đăng nhập thật vào source.

## Các màn hình

| Địa chỉ | Chức năng |
| --- | --- |
| `/` | Danh mục sản phẩm, tìm tên/thương hiệu, lọc loại, chọn size/màu và thêm giỏ |
| `/dang-ky` | Đăng ký tài khoản khách hàng, tạo cả KhachHang và TaiKhoanKhachHang |
| `/dang-nhap` | Đăng nhập khách hàng |
| `/gio-hang` | Cập nhật/xóa sản phẩm, nhập địa chỉ và ghi chú để đặt hàng |
| `/don-hang` | Main–subform của khách: chọn đơn ở bảng trên để hiển thị sản phẩm phía dưới |
| `/don-hang?selected={maDon}` | Chọn đơn ngay trong main–subform, xem trạng thái/lý do và hủy đơn đang chờ |
| `/quan-tri/dang-nhap` | Đăng nhập bằng tài khoản NhanVien có VaiTro = QuanLy |
| `/quan-tri/don-hang` | Main–subform quản trị: danh sách chiếm 2/3 chiều cao, sản phẩm đơn chọn chiếm 1/3 |
| `/quan-tri/don-hang?selected={maDon}` | Chọn đơn, xác nhận hoặc từ chối ngay ở subform cùng trang |

Khách tạo tài khoản mới bằng số điện thoại chưa được dùng trong KhachHang. Không tự liên kết tài khoản với hồ sơ khách hàng cũ chỉ bằng số điện thoại. Web không tạo sẵn tài khoản quản trị; dùng tài khoản quản lý hiện có trong ứng dụng desktop.

## Quy trình đặt và duyệt đơn

1. Khách chọn sản phẩm, size/màu vào giỏ; đăng nhập hoặc đăng ký trước khi đặt.
2. Máy chủ lấy giá bán hiện tại từ BienTheSanPham, tính tổng và ghi DonDatHang + CTDonDat trong cùng transaction. Khách không tự chọn giảm giá hoặc giá bán.
3. Đơn mới là `ChoXacNhan`. Đơn chờ chưa giữ/trừ tồn; cửa hàng cần kiểm tra lại tồn khi xác nhận. Khách có thể hủy thành `DaHuy` trong thời gian chờ.
4. Quản trị xác nhận: khóa đơn, kiểm tra tồn, tạo HoaDon + CTHD, trừ tồn, liên kết MaHD và chuyển `DaXacNhan` trong **một transaction**. Thiếu hàng thì rollback toàn bộ; đơn vẫn chờ. Hai lần duyệt đồng thời chỉ được tạo một hóa đơn.
5. Quản trị từ chối cần nhập lý do, chuyển `TuChoi`; không thay đổi tồn. Khách nhìn thấy lý do trên chi tiết đơn.

Hóa đơn tạo từ web xuất hiện trong phần Hóa đơn/Thống kê của desktop khi dữ liệu được nạp lại; danh sách đã mở sẵn trong BUS desktop có thể cần mở lại màn hình/ứng dụng để tải dữ liệu mới. Web hiện chưa tích hợp cổng thanh toán hoặc đơn vị vận chuyển và không có luồng hủy đơn đã xác nhận/hoàn kho.

## Tài khoản và phiên

- Khách: mật khẩu PBKDF2-SHA256 với salt ngẫu nhiên, định dạng có phiên bản vừa cột MatKhau varchar(64) hiện tại. Không lưu mật khẩu rõ. Tài khoản khách phải được tạo từ luồng đăng ký này; tài khoản khách chèn tay bằng mật khẩu rõ không được chấp nhận.
- Quản trị: dùng cách đăng nhập của NhanVienBUS hiện có để tương thích desktop.
- Cookie xác thực HttpOnly, phân quyền ở trang, endpoint và BUS quản trị; mọi POST có antiforgery. Khách chỉ truy cập được đơn có MaKH của phiên đăng nhập.
- Giỏ được bảo vệ bằng ASP.NET Data Protection, chỉ chứa mã biến thể và số lượng. Mỗi giỏ tối đa 30 biến thể, mỗi biến thể tối đa 99 sản phẩm; giá và tồn được đọc lại từ CSDL.
- Biểu mẫu đặt hàng có token hết hạn sau 30 phút và mã đơn cố định để chống gửi lặp. Cookie giỏ xóa khi đăng xuất.

Các trang dùng Blazor render trên máy chủ và biểu mẫu POST/Redirect/GET để thiết lập cookie đăng nhập đúng theo HTTP, không dùng biến static để giữ tài khoản/giỏ giữa người dùng.

## Tổ chức giao diện và code-behind

Các file `.razor` chứa markup, binding và vòng lặp hiển thị; các file cùng tên `.razor.cs` là partial class chứa inject, tham số, trạng thái và xử lý tải/lọc dữ liệu. Ví dụ: `Home.razor` / `Home.razor.cs`, `Cart.razor` / `Cart.razor.cs`, `OrderWorkspace.razor` / `OrderWorkspace.razor.cs`. HTTP POST vẫn nằm riêng trong `Services/ShopEndpoints.cs`; quy tắc nghiệp vụ trong BUS và SQL/transaction trong DAO.

`OrderWorkspace.razor.css` quy định bố cục cha–con theo chiều dọc: desktop có khung 840px, hai hàng `2fr 1fr` (không tính khoảng cách 16px). Bảng main và bảng sub có vùng cuộn riêng; chọn mã đơn bằng chuột hoặc Tab/Enter giữ danh sách trên cùng trang, tô sáng dòng đang chọn và nạp CTDonDat vào subform. Lọc chỉ chọn đơn còn trong kết quả; kết quả rỗng thì xóa subform. Trên điện thoại chuyển sang chiều cao linh hoạt để đọc và thao tác dễ dàng. Không còn trang đường dẫn chi tiết riêng.

## Kiểm tra tự động

```powershell
dotnet build QuanLyCuaHangThoiTrang.slnx --artifacts-path output/web-artifacts
python -m pip install pyodbc playwright
python tests/web_smoke.py
```

Bộ kiểm tra cần SQL Server local cho phép tạo CSDL thử và Google Chrome đã cài. Nó tạo CSDL `TaiFashion_WebTest_<mã ngẫu nhiên>` từ schema thật, kiểm tra HTTP/transaction/phân quyền và giao diện, rồi xóa riêng CSDL thử; không ghi vào dữ liệu cửa hàng. Kết quả và ảnh chụp lưu tại `output/web-verification/`.

Nếu ổ chứa thư mục DATA mặc định của SQL Server không đủ dung lượng, đặt `TAIFASHION_TEST_DATA_DIR` thành thư mục thử ở ổ khác mà tài khoản dịch vụ SQL Server có quyền ghi. Biến này chỉ quyết định vị trí `.mdf/.ldf` của CSDL kiểm thử; không đổi kết nối cửa hàng. Bộ kiểm tra xóa CSDL thử sau khi kết thúc.

## Publish

```powershell
dotnet publish GUI/Web/Web.csproj -c Release -o output/web-publish
```

Ảnh sản phẩm được chép vào `wwwroot/products` khi publish. Trên máy chủ, cấu hình kết nối SQL Server, HTTPS và lưu bền khóa Data Protection nếu chạy nhiều instance hoặc thay container. Môi trường Production tự chuyển HTTPS; profile `http` chỉ dùng để chạy tại máy.
