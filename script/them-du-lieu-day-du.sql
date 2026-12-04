-- DỮ LIỆU MẪU ĐẦY ĐỦ THEO YÊU CẦU:
-- (1) LoaiSanPham, NhaCungCap, KhachHang, NhanVien >= 10 dòng (SanPham đã có 30, BienTheSanPham đã có 80)
-- (2) HoaDon >= 20 dòng, PhieuNhap >= 20 dòng (rải đều 4 quý Q1-Q4 năm 2026 để test Thống kê)
-- (3) CTHD >= 30 dòng (40 dòng), CTPN >= 30 dòng (40 dòng)
-- Chạy file này trong SSMS (F5) SAU KHI đã chạy script.sql và them-du-lieu-san-pham.sql.

USE [QuanLyCuaHangThoiTrang];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- =========================================================
    -- 1. LOẠI SẢN PHẨM (bổ sung cho đủ 10 dòng)
    -- =========================================================
    INSERT INTO dbo.LoaiSanPham (MaLoai, TenLoai)
    SELECT v.MaLoai, v.TenLoai
    FROM (VALUES
        ('LP006', N'Quần jean nam'),
        ('LP007', N'Quần tây công sở'),
        ('LP008', N'Áo khoác'),
        ('LP009', N'Áo sơ mi nữ'),
        ('LP010', N'Phụ kiện thời trang')
    ) AS v(MaLoai, TenLoai)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.LoaiSanPham WHERE MaLoai = v.MaLoai OR TenLoai = v.TenLoai);

    -- =========================================================
    -- 2. NHÀ CUNG CẤP (10 dòng: NCC01 -> NCC10)
    -- =========================================================
    INSERT INTO dbo.NhaCungCap (MaNCC, TenNCC, SDT, Email, DiaChi)
    SELECT v.MaNCC, v.TenNCC, v.SDT, v.Email, v.DiaChi
    FROM (VALUES
        ('NCC01', N'Công ty May Việt Tiến', '0901110001', 'viettien@ncc.vn', N'Quận Tân Bình, TP.HCM'),
        ('NCC02', N'Xưởng Thời Trang An Phước', '0901110002', 'anphuoc@ncc.vn', N'Quận 1, TP.HCM'),
        ('NCC03', N'Kho Sỉ Thời Trang Bảo Minh', '0901110003', 'baominh@ncc.vn', N'Quận 5, TP.HCM'),
        ('NCC04', N'Xưởng Giày Da Hoàng Gia', '0901110004', 'hoanggia@ncc.vn', N'Quận Bình Tân, TP.HCM'),
        ('NCC05', N'Công ty Túi Xách Hana', '0901110005', 'hana@ncc.vn', N'Quận 3, TP.HCM'),
        ('NCC06', N'Xưởng Áo Thun Local Saigon', '0901110006', 'localsaigon@ncc.vn', N'Quận 10, TP.HCM'),
        ('NCC07', N'Nhà Phân Phối Vải Nam Long', '0901110007', 'namlong@ncc.vn', N'Quận Tân Phú, TP.HCM'),
        ('NCC08', N'Thời Trang Nữ Ivy Moda Sỉ', '0901110008', 'ivysi@ncc.vn', N'Quận Cầu Giấy, Hà Nội'),
        ('NCC09', N'Xưởng Đầm Dự Tiệc Luna', '0901110009', 'luna@ncc.vn', N'Quận Phú Nhuận, TP.HCM'),
        ('NCC10', N'Kho Giày Thể Thao Minh Phát', '0901110010', 'minhphat@ncc.vn', N'Quận Gò Vấp, TP.HCM')
    ) AS v(MaNCC, TenNCC, SDT, Email, DiaChi)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.NhaCungCap WHERE MaNCC = v.MaNCC);

    -- =========================================================
    -- 3. KHÁCH HÀNG (10 dòng: KH01 -> KH10)
    -- =========================================================
    INSERT INTO dbo.KhachHang (MaKH, HoTen, GioiTinh, NgaySinh, SDT, Email, DiaChi)
    SELECT v.MaKH, v.HoTen, v.GioiTinh, v.NgaySinh, v.SDT, v.Email, v.DiaChi
    FROM (VALUES
        ('KH01', N'Nguyễn Minh Anh', N'Nữ', '1998-03-15', '0912000001', 'minhanh@gmail.com', N'Quận 1, TP.HCM'),
        ('KH02', N'Trần Quốc Bảo', N'Nam', '1995-07-22', '0912000002', 'quocbao@gmail.com', N'Quận 3, TP.HCM'),
        ('KH03', N'Lê Thu Thảo', N'Nữ', '2000-11-05', '0912000003', 'thuthao@gmail.com', N'Quận Bình Thạnh, TP.HCM'),
        ('KH04', N'Phạm Hoàng Nam', N'Nam', '1993-01-19', '0912000004', 'hoangnam@gmail.com', N'Quận Tân Bình, TP.HCM'),
        ('KH05', N'Võ Ngọc Hân', N'Nữ', '1999-09-12', '0912000005', 'ngochan@gmail.com', N'Quận 7, TP.HCM'),
        ('KH06', N'Đặng Tuấn Kiệt', N'Nam', '1997-04-28', '0912000006', 'tuankiet@gmail.com', N'Quận 10, TP.HCM'),
        ('KH07', N'Bùi Khánh Linh', N'Nữ', '2001-06-30', '0912000007', 'khanhlinh@gmail.com', N'TP. Thủ Đức, TP.HCM'),
        ('KH08', N'Huỳnh Gia Huy', N'Nam', '1996-12-03', '0912000008', 'giahuy@gmail.com', N'Quận Phú Nhuận, TP.HCM'),
        ('KH09', N'Đỗ Thanh Trúc', N'Nữ', '1994-08-17', '0912000009', 'thanhtruc@gmail.com', N'Quận 5, TP.HCM'),
        ('KH10', N'Ngô Đức Thịnh', N'Nam', '2002-02-14', '0912000010', 'ducthinh@gmail.com', N'Quận Gò Vấp, TP.HCM')
    ) AS v(MaKH, HoTen, GioiTinh, NgaySinh, SDT, Email, DiaChi)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.KhachHang WHERE MaKH = v.MaKH OR SDT = v.SDT);

    -- =========================================================
    -- 4. NHÂN VIÊN (10 dòng: NV01 -> NV10)
    -- =========================================================
    INSERT INTO dbo.NhanVien (MaNV, HoTen, GioiTinh, NgaySinh, SDT, DiaChi, ChucVu, TenDangNhap, MatKhau, VaiTro)
    SELECT v.MaNV, v.HoTen, v.GioiTinh, v.NgaySinh, v.SDT, v.DiaChi, v.ChucVu, v.TenDangNhap, v.MatKhau, v.VaiTro
    FROM (VALUES
        ('NV01', N'Nguyễn Văn An', N'Nam', '1992-05-10', '0988000001', N'Quận 1, TP.HCM', N'Quản lý cửa hàng', 'quanly01', '123456', 'QuanLy'),
        ('NV02', N'Trần Thị Bích', N'Nữ', '1996-08-21', '0988000002', N'Quận 3, TP.HCM', N'Nhân viên bán hàng', 'nv02', '123456', 'NhanVien'),
        ('NV03', N'Lê Hoàng Phúc', N'Nam', '1998-01-14', '0988000003', N'Quận 5, TP.HCM', N'Nhân viên bán hàng', 'nv03', '123456', 'NhanVien'),
        ('NV04', N'Phạm Minh Thư', N'Nữ', '1999-10-09', '0988000004', N'Quận 10, TP.HCM', N'Thu ngân', 'nv04', '123456', 'NhanVien'),
        ('NV05', N'Vũ Quang Hải', N'Nam', '1997-03-25', '0988000005', N'Quận Tân Bình, TP.HCM', N'Thủ kho', 'nv05', '123456', 'NhanVien'),
        ('NV06', N'Hoàng Mỹ Duyên', N'Nữ', '2000-12-11', '0988000006', N'Quận Gò Vấp, TP.HCM', N'Nhân viên bán hàng', 'nv06', '123456', 'NhanVien'),
        ('NV07', N'Đinh Trọng Tín', N'Nam', '1995-09-02', '0988000007', N'Quận Bình Thạnh, TP.HCM', N'Nhân viên kho', 'nv07', '123456', 'NhanVien'),
        ('NV08', N'Phan Thảo Vy', N'Nữ', '2001-04-18', '0988000008', N'Quận 7, TP.HCM', N'Nhân viên bán hàng', 'nv08', '123456', 'NhanVien'),
        ('NV09', N'Trương Thành Đạt', N'Nam', '1994-11-27', '0988000009', N'TP. Thủ Đức, TP.HCM', N'Quản lý ca', 'nv09', '123456', 'QuanLy'),
        ('NV10', N'Lý Ngọc Mai', N'Nữ', '1999-07-06', '0988000010', N'Quận Phú Nhuận, TP.HCM', N'Thu ngân', 'nv10', '123456', 'NhanVien')
    ) AS v(MaNV, HoTen, GioiTinh, NgaySinh, SDT, DiaChi, ChucVu, TenDangNhap, MatKhau, VaiTro)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.NhanVien WHERE MaNV = v.MaNV OR TenDangNhap = v.TenDangNhap);

    -- =========================================================
    -- 5. THAM SỐ HỆ THỐNG (5 dòng)
    -- =========================================================
    INSERT INTO dbo.ThamSo (TenThamSo, GiaTri, MoTa)
    SELECT v.TenThamSo, v.GiaTri, v.MoTa
    FROM (VALUES
        ('TenCuaHang', N'TaiFashion', N'Tên hiển thị trên hóa đơn'),
        ('DiaChiCuaHang', N'273 An Dương Vương, Q.5, TP.HCM', N'Địa chỉ cửa hàng'),
        ('SoDienThoai', N'028 3835 4409', N'Hotline chăm sóc khách hàng'),
        ('GiamGiaToiDa', N'50', N'Phần trăm giảm giá tối đa (%)'),
        ('CanhBaoTonThap', N'5', N'Ngưỡng cảnh báo tồn kho thấp')
    ) AS v(TenThamSo, GiaTri, MoTa)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.ThamSo WHERE TenThamSo = v.TenThamSo);

    -- =========================================================
    -- 6. PHIẾU NHẬP (20 dòng: PN001 -> PN020, rải đều 4 quý 2026)
    --    + CHI TIẾT PHIẾU NHẬP (40 dòng: mỗi phiếu 2 biến thể)
    -- =========================================================
    DECLARE @PN TABLE (MaPN varchar(10), NgayNhap datetime, MaNV varchar(10), MaNCC varchar(10));
    INSERT INTO @PN VALUES
        ('PN001', '2026-01-10 09:00', 'NV01', 'NCC01'), ('PN002', '2026-01-22 10:30', 'NV05', 'NCC02'),
        ('PN003', '2026-02-05 14:00', 'NV07', 'NCC03'), ('PN004', '2026-02-18 11:15', 'NV05', 'NCC04'),
        ('PN005', '2026-03-08 15:20', 'NV01', 'NCC05'), ('PN006', '2026-04-12 09:45', 'NV05', 'NCC06'),
        ('PN007', '2026-04-25 16:00', 'NV07', 'NCC07'), ('PN008', '2026-05-09 10:10', 'NV01', 'NCC08'),
        ('PN009', '2026-05-21 13:30', 'NV05', 'NCC09'), ('PN010', '2026-06-14 15:00', 'NV07', 'NCC10'),
        ('PN011', '2026-07-04 09:20', 'NV01', 'NCC01'), ('PN012', '2026-07-19 14:15', 'NV05', 'NCC02'),
        ('PN013', '2026-08-08 10:40', 'NV07', 'NCC03'), ('PN014', '2026-08-23 16:20', 'NV05', 'NCC04'),
        ('PN015', '2026-09-11 11:00', 'NV01', 'NCC05'), ('PN016', '2026-10-03 09:30', 'NV05', 'NCC06'),
        ('PN017', '2026-10-18 14:45', 'NV07', 'NCC07'), ('PN018', '2026-11-06 10:00', 'NV01', 'NCC08'),
        ('PN019', '2026-11-20 15:30', 'NV05', 'NCC09'), ('PN020', '2026-12-01 09:15', 'NV07', 'NCC10');

    INSERT INTO dbo.PhieuNhap (MaPN, NgayNhap, MaNV, MaNCC, TongTien)
    SELECT p.MaPN, p.NgayNhap, p.MaNV, p.MaNCC, 0
    FROM @PN p
    WHERE NOT EXISTS (SELECT 1 FROM dbo.PhieuNhap WHERE MaPN = p.MaPN);

    DECLARE @CTPN TABLE (MaPN varchar(10), MaBT varchar(10), SoLuong int, DonGiaNhap decimal(18,0));
    INSERT INTO @CTPN VALUES
        ('PN001','BT00101',5,180000), ('PN001','BT00102',5,180000),
        ('PN002','BT00201',4,150000), ('PN002','BT00202',6,150000),
        ('PN003','BT00301',5,190000), ('PN003','BT00302',5,190000),
        ('PN004','BT00401',8,160000), ('PN004','BT00402',4,160000),
        ('PN005','BT00501',5,180000), ('PN005','BT00502',5,180000),
        ('PN006','BT00601',4,220000), ('PN006','BT00602',6,220000),
        ('PN007','BT00701',5,240000), ('PN007','BT00702',5,240000),
        ('PN008','BT00103',4,180000), ('PN008','BT00203',6,150000),
        ('PN009','BT00303',5,190000), ('PN009','BT00403',5,160000),
        ('PN010','BT00503',6,180000), ('PN010','BT00603',4,220000),
        ('PN011','BT00703',5,240000), ('PN011','BT00101',4,180000),
        ('PN012','BT00201',5,150000), ('PN012','BT00301',5,190000),
        ('PN013','BT00401',6,160000), ('PN013','BT00501',4,180000),
        ('PN014','BT00601',5,220000), ('PN014','BT00701',5,240000),
        ('PN015','BT00102',7,180000), ('PN015','BT00202',3,150000),
        ('PN016','BT00302',5,190000), ('PN016','BT00402',5,160000),
        ('PN017','BT00502',4,180000), ('PN017','BT00602',6,220000),
        ('PN018','BT00702',5,240000), ('PN018','BT00103',5,180000),
        ('PN019','BT00203',6,150000), ('PN019','BT00303',4,190000),
        ('PN020','BT00403',5,160000), ('PN020','BT00503',5,180000);

    INSERT INTO dbo.CTPN (MaPN, MaBT, SoLuong, DonGiaNhap, ThanhTien)
    SELECT c.MaPN, c.MaBT, c.SoLuong, c.DonGiaNhap, c.SoLuong * c.DonGiaNhap
    FROM @CTPN c
    WHERE EXISTS (SELECT 1 FROM dbo.BienTheSanPham WHERE MaBT = c.MaBT)
      AND NOT EXISTS (SELECT 1 FROM dbo.CTPN WHERE MaPN = c.MaPN AND MaBT = c.MaBT);

    UPDATE pn
    SET pn.TongTien = ISNULL((SELECT SUM(ThanhTien) FROM dbo.CTPN WHERE MaPN = pn.MaPN), 0)
    FROM dbo.PhieuNhap pn
    WHERE pn.MaPN IN (SELECT MaPN FROM @PN);

    -- =========================================================
    -- 7. HÓA ĐƠN (20 dòng: HD001 -> HD020, rải đều 4 quý 2026)
    --    + CHI TIẾT HÓA ĐƠN (40 dòng: mỗi hóa đơn 2 biến thể)
    -- =========================================================
    DECLARE @HD TABLE (MaHD varchar(10), NgayLap datetime, MaNV varchar(10), MaKH varchar(10), PhanTramGiam int);
    INSERT INTO @HD VALUES
        ('HD001', '2026-01-15 10:00', 'NV02', 'KH01', 0),  ('HD002', '2026-01-28 15:30', 'NV03', 'KH02', 5),
        ('HD003', '2026-02-10 11:20', 'NV04', 'KH03', 0),  ('HD004', '2026-02-22 18:10', 'NV02', 'KH04', 10),
        ('HD005', '2026-03-14 14:45', 'NV06', 'KH05', 0),  ('HD006', '2026-04-05 09:30', 'NV08', 'KH06', 5),
        ('HD007', '2026-04-19 16:20', 'NV02', 'KH07', 0),  ('HD008', '2026-05-03 19:00', 'NV03', 'KH08', 0),
        ('HD009', '2026-05-24 13:15', 'NV04', 'KH09', 10), ('HD010', '2026-06-18 17:40', 'NV06', 'KH10', 0),
        ('HD011', '2026-07-07 10:25', 'NV08', 'KH01', 5),  ('HD012', '2026-07-21 15:50', 'NV02', 'KH02', 0),
        ('HD013', '2026-08-12 12:10', 'NV03', 'KH03', 0),  ('HD014', '2026-08-29 18:30', 'NV04', 'KH04', 5),
        ('HD015', '2026-09-16 14:00', 'NV06', 'KH05', 0),  ('HD016', '2026-10-09 11:15', 'NV08', 'KH06', 10),
        ('HD017', '2026-10-25 16:45', 'NV02', 'KH07', 0),  ('HD018', '2026-11-11 20:00', 'NV03', 'KH08', 15),
        ('HD019', '2026-11-26 15:10', 'NV04', 'KH09', 0),  ('HD020', '2026-12-02 10:30', 'NV06', 'KH10', 5);

    INSERT INTO dbo.HoaDon (MaHD, NgayLap, MaNV, MaKH, TongTien, PhanTramGiam, ThanhTien)
    SELECT h.MaHD, h.NgayLap, h.MaNV, h.MaKH, 0, h.PhanTramGiam, 0
    FROM @HD h
    WHERE NOT EXISTS (SELECT 1 FROM dbo.HoaDon WHERE MaHD = h.MaHD);

    DECLARE @CTHD TABLE (MaHD varchar(10), MaBT varchar(10), SoLuong int, DonGia decimal(18,0));
    INSERT INTO @CTHD VALUES
        ('HD001','BT00101',2,290000), ('HD001','BT00201',1,250000),
        ('HD002','BT00301',1,320000), ('HD002','BT00401',2,270000),
        ('HD003','BT00501',2,300000), ('HD003','BT00601',1,390000),
        ('HD004','BT00701',1,420000), ('HD004','BT00102',2,290000),
        ('HD005','BT00202',3,250000), ('HD005','BT00302',1,320000),
        ('HD006','BT00402',2,270000), ('HD006','BT00502',2,300000),
        ('HD007','BT00602',1,390000), ('HD007','BT00702',1,420000),
        ('HD008','BT00103',2,290000), ('HD008','BT00203',2,250000),
        ('HD009','BT00303',2,320000), ('HD009','BT00403',1,270000),
        ('HD010','BT00503',1,300000), ('HD010','BT00603',2,390000),
        ('HD011','BT00703',1,420000), ('HD011','BT00101',1,290000),
        ('HD012','BT00201',2,250000), ('HD012','BT00301',2,320000),
        ('HD013','BT00401',1,270000), ('HD013','BT00501',2,300000),
        ('HD014','BT00601',2,390000), ('HD014','BT00701',1,420000),
        ('HD015','BT00102',1,290000), ('HD015','BT00202',2,250000),
        ('HD016','BT00302',2,320000), ('HD016','BT00402',2,270000),
        ('HD017','BT00502',1,300000), ('HD017','BT00602',2,390000),
        ('HD018','BT00702',2,420000), ('HD018','BT00103',3,290000),
        ('HD019','BT00203',1,250000), ('HD019','BT00303',2,320000),
        ('HD020','BT00403',2,270000), ('HD020','BT00503',1,300000);

    INSERT INTO dbo.CTHD (MaHD, MaBT, SoLuong, DonGia, ThanhTien)
    SELECT c.MaHD, c.MaBT, c.SoLuong, c.DonGia, c.SoLuong * c.DonGia
    FROM @CTHD c
    WHERE EXISTS (SELECT 1 FROM dbo.BienTheSanPham WHERE MaBT = c.MaBT)
      AND NOT EXISTS (SELECT 1 FROM dbo.CTHD WHERE MaHD = c.MaHD AND MaBT = c.MaBT);

    UPDATE hd
    SET hd.TongTien = ISNULL((SELECT SUM(ThanhTien) FROM dbo.CTHD WHERE MaHD = hd.MaHD), 0),
        hd.ThanhTien = ISNULL((SELECT SUM(ThanhTien) FROM dbo.CTHD WHERE MaHD = hd.MaHD), 0) * (100 - hd.PhanTramGiam) / 100
    FROM dbo.HoaDon hd
    WHERE hd.MaHD IN (SELECT MaHD FROM @HD);

    -- Đồng bộ lại tồn kho = tồn đầu kỳ (10) + Tổng nhập (CTPN) - Tổng bán (CTHD)
    -- để tồn kho khớp 100% với lịch sử nhập - bán (không bị lệch/âm).
    UPDATE bt
    SET bt.SoLuongTon = 10
        + ISNULL((SELECT SUM(SoLuong) FROM dbo.CTPN WHERE MaBT = bt.MaBT), 0)
        - ISNULL((SELECT SUM(SoLuong) FROM dbo.CTHD WHERE MaBT = bt.MaBT), 0)
    FROM dbo.BienTheSanPham bt
    WHERE bt.MaBT IN (
        SELECT MaBT FROM @CTPN
        UNION
        SELECT MaBT FROM @CTHD
    );

    COMMIT TRANSACTION;
    PRINT N'Đã thêm dữ liệu mẫu thành công!';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
