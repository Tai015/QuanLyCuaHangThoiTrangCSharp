# TaiFashion — Quản lý cửa hàng thời trang

Đồ án học phần **Ngôn ngữ lập trình C#**, Trường Đại học Sài Gòn, tháng 12/2026.

| Thông tin | Nội dung |
| --- | --- |
| Nhóm | 12 |
| Giảng viên hướng dẫn | ThS.NCS. Phùng Thái Thiên Trang |
| Sinh viên | Nguyễn Thiên Tài |
| MSSV / Lớp | 3123411264 / DCT123C6 |

Ứng dụng **Windows Forms** quản lý nghiệp vụ tại cửa hàng và website **Blazor** phục vụ mua sắm, tài khoản khách, đặt hàng và quản trị đơn. Cả hai dùng chung C# BUS–DAO, DTO và SQL Server.

## Chức năng

- Desktop: đăng nhập nhân viên, quản lý loại/sản phẩm/biến thể size–màu, nhà cung cấp, khách hàng, nhân viên và tham số.
- Nhập hàng: lập phiếu và dòng chi tiết, cộng tồn trong transaction.
- Bán tại quầy: giỏ hàng, giảm giá, lưu hóa đơn và trừ tồn có kiểm tra đủ hàng; xem hóa đơn, in PDF.
- Tìm kiếm trong BUS, tìm nâng cao AND/OR/NOT, nhập/xuất sản phẩm Excel.
- Tổng quan, thống kê thu–chi theo kỳ và bảng quý theo nhân viên, khách hàng, sản phẩm.
- Web: đăng ký/đăng nhập khách, lọc sản phẩm, chọn size–màu, giỏ hàng, đặt và hủy đơn chờ.
- Quản trị web: xem/tìm/lọc đơn, xác nhận tạo hóa đơn hoặc từ chối có lý do. Màn hình **main–subform** có danh sách cha phía trên **2/3** và các dòng hàng của đơn chọn phía dưới **1/3**, xử lý trên cùng trang.

## Cấu trúc

```text
GUI/                   Windows Forms
GUI/Web/               Website Blazor, project Web riêng
  Components/          Markup .razor và code-behind .razor.cs
  Services/            HTTP endpoints, xác thực, phiên và giỏ
BUS/                   Kiểm tra và xử lý nghiệp vụ
DAO/                   SQL, ánh xạ và transaction
DTO/                   Dữ liệu trao đổi
script/                Schema SQL Server và dữ liệu mẫu
image/                 Ảnh sản phẩm
tests/web_smoke.py     Kiểm thử HTTP, giao dịch, phân quyền và trình duyệt
output/bao-cao/        Báo cáo Word/PDF để in, bản Markdown và hình minh họa
```

## Cài đặt và chạy

1. Cài .NET SDK 10 trở lên, SQL Server, SSMS và IDE hỗ trợ WinForms nếu chạy desktop.
2. Tạo CSDL bằng `script/script.sql`. Script gốc dùng SQL Server 2025 (compatibility 170) và đường dẫn MDF/LDF của máy tạo: điều chỉnh đường dẫn/tùy chọn theo máy đích trước khi chạy. Không chạy script tạo mới đè lên CSDL đang dùng.
3. Đọc và chọn bộ dữ liệu mẫu phù hợp trong `script/them-du-lieu-day-du.sql` hoặc `script/them-du-lieu-san-pham.sql`; không chạy chồng dữ liệu tùy ý.
4. Mặc định kết nối SQL Server `.` bằng Windows Authentication, CSDL `QuanLyCuaHangThoiTrang`. Đổi qua `TAIFASHION_CONNECTION_STRING` hoặc cấu hình `DAO/MyConnection.cs` cho máy đích. Tài khoản chạy ứng dụng cần quyền CSDL.

Từ thư mục repository:

```powershell
dotnet restore QuanLyCuaHangThoiTrang.slnx
dotnet build QuanLyCuaHangThoiTrang.slnx

# Desktop
dotnet run --project GUI/GUI.csproj

# Website, chạy trong terminal khác
dotnet run --project GUI/Web/Web.csproj --launch-profile http
```

Web: **http://localhost:5163**. Quản trị: **http://localhost:5163/quan-tri/dang-nhap**, dùng tài khoản `NhanVien` có `VaiTro = QuanLy` đã có trong CSDL. Khách tạo tài khoản tại `/dang-ky`; không có tài khoản quản trị mặc định được tự tạo bởi web.

Trong Visual Studio chọn `GUI` hoặc `Web` làm startup project. Nếu cổng 5163 bị chiếm hoặc DLL bị khóa, dừng phiên đang chạy trước khi khởi động lại. Giữ thư mục `image`; in hóa đơn cần máy in Windows **Microsoft Print to PDF**. Nhập/xuất Excel dùng ClosedXML, không yêu cầu cài Microsoft Excel.

Chi tiết web, cấu hình và publish: [GUI/Web/README.md](GUI/Web/README.md).

## Quy tắc đơn đặt hàng

Đơn mới `ChoXacNhan` chưa giữ/trừ kho. Khi quản lý duyệt, DAO khóa đơn, tạo `HoaDon` và `CTHD`, trừ tồn có điều kiện đủ hàng, cập nhật `MaHD` và `DaXacNhan` trong một transaction. Lỗi hoặc thiếu tồn sẽ rollback; gửi duyệt trùng không trừ kho hai lần. Khách chỉ xem/hủy đơn của mình ở trạng thái chờ. Từ chối cần lý do và không đổi tồn.

Tài khoản khách dùng PBKDF2-SHA256 với salt ngẫu nhiên, vừa cột mật khẩu hiện tại. Cookie HttpOnly, antiforgery cho POST, phân quyền và kiểm tra sở hữu được áp dụng ở web. Tài khoản nhân viên vẫn dùng cơ chế đăng nhập hiện có của desktop.

## Báo cáo để in

- [PDF A4 — Nhóm 12](output/bao-cao/BaoCao_Nhom12_QuanLyCuaHangThoiTrang.pdf)
- [Word chỉnh sửa](output/bao-cao/BaoCao_Nhom12_QuanLyCuaHangThoiTrang.docx)
- [Nội dung Markdown](output/bao-cao/BaoCao_Nhom12_QuanLyCuaHangThoiTrang.md)

Báo cáo không có trang mục lục, dùng Times New Roman cỡ 13 theo yêu cầu học phần, bao gồm desktop, web, CSDL, thuật toán, main–subform, hướng dẫn cài đặt và kiểm thử. In PDF ở khổ A4, tỷ lệ 100%/Actual size.

## Kiểm thử

Build toàn solution đã thành công. Bộ kiểm thử web gần nhất đạt **46/46** trường hợp, kiểm tra đăng ký/đăng nhập, sở hữu đơn, CSRF, giá giả, gửi lặp, duyệt đồng thời, rollback thiếu kho và giao diện main–subform trên desktop/điện thoại.

```powershell
dotnet build QuanLyCuaHangThoiTrang.slnx --artifacts-path output/web-artifacts
python -m pip install pyodbc playwright
python tests/web_smoke.py
```

Cần SQL Server local có quyền tạo CSDL thử và Google Chrome. Bộ kiểm tra tạo CSDL tên ngẫu nhiên, rồi xóa CSDL thử khi kết thúc, không ghi dữ liệu vào CSDL cửa hàng. Kết quả và ảnh chụp ở `output/web-verification/` (không commit vào repository).

## Giới hạn hiện tại

Web chưa tích hợp thanh toán trực tuyến hoặc vận chuyển, chưa có hoàn kho cho đơn đã xác nhận. Chỉ tiêu thu–chi là doanh thu bán trừ tổng nhập trong kỳ, chưa phải lợi nhuận kế toán theo giá vốn. Dữ liệu cache của desktop có thể cần nạp lại sau khi web tạo hóa đơn. Build còn cảnh báo phụ thuộc NuGet được nêu trong báo cáo; cần rà soát khi triển khai thực tế.
