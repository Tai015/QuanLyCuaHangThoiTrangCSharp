-- DỮ LIỆU MẪU CHO 30 SẢN PHẨM CÓ ẢNH TRONG THƯ MỤC image.
-- Chạy file này SAU KHI đã tạo CSDL bằng script.sql, trong SSMS (F5).
-- File độc lập: không cần chạy lại CREATE DATABASE / CREATE TABLE.
-- Gồm 5 loại, 30 sản phẩm, 80 biến thể (áo/đầm/giày: 3 size; túi: 1 size).
-- Giá nhập/bán là giá GIẢ LẬP, đơn vị VND, không phải giá từ nguồn ảnh.
-- Mỗi biến thể mới có 10 sản phẩm tồn ĐẦU KỲ để thử bán hàng.
-- Tồn đầu kỳ này không tạo phiếu nhập và không được tính vào báo cáo tổng chi.
-- Có thể đổi @TonDauKy = 0 nếu muốn nhập kho qua chức năng phiếu nhập.
-- HinhAnh là đường dẫn tương đối từ gốc dự án: image/SPxxx_....jpg.
-- Dùng N'...' để giữ nguyên tiếng Việt. Thương hiệu thiếu được lưu NULL.
-- Chạy lại: bỏ qua dữ liệu đã có, không cập nhật giá hay cộng lại tồn kho.
-- Mã bị trùng với sản phẩm/biến thể khác sẽ báo lỗi và hoàn tác cả lần chạy.

USE [QuanLyCuaHangThoiTrang];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @TonDauKy int = 10;

BEGIN TRY
    BEGIN TRANSACTION;

    -- 1. Loại sản phẩm: tái sử dụng loại đã có cùng tên, kể cả khác mã.
    DECLARE @Loai TABLE
    (
        MaLoai varchar(10) PRIMARY KEY,
        TenLoai nvarchar(100) NOT NULL UNIQUE
    );
    INSERT INTO @Loai (MaLoai, TenLoai)
    VALUES
        ('LP001', N'Áo nam'),
        ('LP002', N'Váy đầm nữ'),
        ('LP003', N'Túi và ba lô'),
        ('LP004', N'Giày nam'),
        ('LP005', N'Giày dép nữ');

    IF EXISTS
    (
        SELECT 1
        FROM @Loai AS l
        JOIN dbo.LoaiSanPham AS cu ON cu.MaLoai = l.MaLoai
        WHERE cu.TenLoai <> l.TenLoai
          AND NOT EXISTS
              (SELECT 1 FROM dbo.LoaiSanPham WHERE TenLoai = l.TenLoai)
    )
        THROW 50001, N'Mã LP001–LP005 đã được dùng cho loại khác. Hãy sửa mã loại gợi ý trong file này.', 1;

    INSERT INTO dbo.LoaiSanPham (MaLoai, TenLoai)
    SELECT l.MaLoai, l.TenLoai
    FROM @Loai AS l
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.LoaiSanPham WHERE TenLoai = l.TenLoai);

    -- 2. Dữ liệu sản phẩm, giá và màu mẫu (giá/màu sẽ đưa vào bảng biến thể).
    DECLARE @SanPham TABLE
    (
        MaSP varchar(10) PRIMARY KEY,
        TenSP nvarchar(150) NOT NULL,
        MaLoai varchar(10) NOT NULL,
        ThuongHieu nvarchar(50) NULL,
        HinhAnh nvarchar(255) NOT NULL,
        MauSac nvarchar(30) NOT NULL,
        DonGiaNhap decimal(18, 0) NOT NULL,
        DonGiaBan decimal(18, 0) NOT NULL
    );
    INSERT INTO @SanPham
        (MaSP, TenSP, MaLoai, ThuongHieu, HinhAnh, MauSac, DonGiaNhap, DonGiaBan)
    VALUES
        ('SP001', N'Áo sơ mi caro xanh đen', 'LP001', N'Fashion Trends', N'image/SP001_ao-so-mi-caro-xanh-den.jpg', N'Xanh đen', 180000, 290000),
        ('SP002', N'Áo thun nam Gigabyte Aorus', 'LP001', N'Gigabyte', N'image/SP002_ao-thun-nam-gigabyte-aorus.jpg', N'Trắng', 150000, 250000),
        ('SP003', N'Áo sơ mi nam kẻ ô', 'LP001', N'Classic Wear', N'image/SP003_ao-so-mi-nam-ke-o.jpg', N'Đỏ đen', 190000, 320000),
        ('SP004', N'Áo sơ mi nam tay ngắn', 'LP001', N'Casual Comfort', N'image/SP004_ao-so-mi-nam-tay-ngan.jpg', N'Xanh họa tiết', 160000, 270000),
        ('SP005', N'Áo sơ mi nam caro', 'LP001', N'Urban Chic', N'image/SP005_ao-so-mi-nam-caro.jpg', N'Xanh rêu', 180000, 300000),
        ('SP006', N'Đầm chấm bi xanh', 'LP002', NULL, N'image/SP006_dam-cham-bi-xanh.jpg', N'Xanh chấm bi', 220000, 390000),
        ('SP007', N'Váy nữ mùa hè', 'LP002', NULL, N'image/SP007_vay-nu-mua-he.jpg', N'Trắng đen', 240000, 420000),
        ('SP008', N'Đầm xám', 'LP002', NULL, N'image/SP008_dam-xam.jpg', N'Xám', 230000, 400000),
        ('SP009', N'Đầm ngắn', 'LP002', NULL, N'image/SP009_dam-ngan.jpg', N'Xanh ngọc', 200000, 350000),
        ('SP010', N'Đầm kẻ tartan', 'LP002', NULL, N'image/SP010_dam-ke-tartan.jpg', N'Đen trắng', 250000, 450000),
        ('SP011', N'Đầm dài họa tiết hoa nền đen', 'LP002', NULL, N'image/SP011_dam-dai-hoa-tiet-hoa-nen-den.jpg', N'Đen hoa', 450000, 790000),
        ('SP012', N'Đầm dạ hội đỏ cúp ngực', 'LP002', NULL, N'image/SP012_dam-da-hoi-do-cup-nguc.jpg', N'Đỏ', 500000, 890000),
        ('SP013', N'Đầm dạ hội đen cúp ngực', 'LP002', NULL, N'image/SP013_dam-da-hoi-den-cup-nguc.jpg', N'Đen', 480000, 850000),
        ('SP014', N'Đầm trắng chấm bi', 'LP002', NULL, N'image/SP014_dam-trang-cham-bi.jpg', N'Trắng chấm bi', 280000, 490000),
        ('SP015', N'Đầm nữ đỏ đô phối tay', 'LP002', NULL, N'image/SP015_dam-nu-do-do-phoi-tay.jpg', N'Đỏ đô', 350000, 590000),
        ('SP016', N'Túi xách nữ xanh dương', 'LP003', N'Fashionista', N'image/SP016_tui-xach-nu-xanh-duong.jpg', N'Xanh dương', 320000, 550000),
        ('SP017', N'Túi da nữ Heshe', 'LP003', N'Heshe', N'image/SP017_tui-da-nu-heshe.jpg', N'Nâu', 450000, 750000),
        ('SP018', N'Túi xách nữ Prada', 'LP003', N'Prada', N'image/SP018_tui-xach-nu-prada.jpg', N'Xanh nhạt', 900000, 1500000),
        ('SP019', N'Ba lô giả da trắng', 'LP003', N'Urban Chic', N'image/SP019_ba-lo-gia-da-trang.jpg', N'Trắng', 280000, 480000),
        ('SP020', N'Túi xách nữ đen', 'LP003', N'Elegance Collection', N'image/SP020_tui-xach-nu-den.jpg', N'Đen', 380000, 650000),
        ('SP021', N'Giày Nike Air Jordan 1 đỏ đen', 'LP004', N'Nike', N'image/SP021_giay-nike-air-jordan-1-do-den.jpg', N'Đỏ đen', 1500000, 2200000),
        ('SP022', N'Giày bóng chày Nike', 'LP004', N'Nike', N'image/SP022_giay-bong-chay-nike.jpg', N'Trắng xanh', 1100000, 1700000),
        ('SP023', N'Giày Puma Future Rider', 'LP004', N'Puma', N'image/SP023_giay-puma-future-rider.jpg', N'Nhiều màu', 850000, 1350000),
        ('SP024', N'Giày thể thao Off White trắng đỏ mẫu 1', 'LP004', N'Off White', N'image/SP024_giay-off-white-trang-do-01.jpg', N'Trắng đỏ', 1200000, 1850000),
        ('SP025', N'Giày thể thao Off White trắng đỏ mẫu 2', 'LP004', N'Off White', N'image/SP025_giay-off-white-trang-do-02.jpg', N'Trắng đỏ', 1200000, 1850000),
        ('SP026', N'Giày cao gót đen nâu', 'LP005', N'Comfort Trends', N'image/SP026_giay-cao-got-den-nau.jpg', N'Đen nâu', 280000, 450000),
        ('SP027', N'Dép cao gót đen', 'LP005', N'Calvin Klein', N'image/SP027_dep-cao-got-den.jpg', N'Đen', 350000, 590000),
        ('SP028', N'Giày nữ ánh vàng', 'LP005', N'Fashion Diva', N'image/SP028_giay-nu-anh-vang.jpg', N'Vàng', 420000, 690000),
        ('SP029', N'Giày nữ Pampi', 'LP005', N'Pampi', N'image/SP029_giay-nu-pampi.jpg', N'Đen', 300000, 490000),
        ('SP030', N'Giày nữ đỏ', 'LP005', N'Fashion Express', N'image/SP030_giay-nu-do.jpg', N'Đỏ', 320000, 520000);

    -- Dừng nếu mã SP001–SP030 đã thuộc về một sản phẩm khác.
    IF EXISTS
    (
        SELECT 1
        FROM @SanPham AS s
        JOIN dbo.SanPham AS cu ON cu.MaSP = s.MaSP
        JOIN @Loai AS l ON l.MaLoai = s.MaLoai
        JOIN dbo.LoaiSanPham AS loaiThucTe ON loaiThucTe.TenLoai = l.TenLoai
        WHERE cu.TenSP <> s.TenSP
           OR cu.MaLoai <> loaiThucTe.MaLoai
           OR ISNULL(cu.ThuongHieu, N'') <> ISNULL(s.ThuongHieu, N'')
           OR ISNULL(cu.HinhAnh, N'') <> s.HinhAnh
    )
        THROW 50002, N'Mã SP001–SP030 đã có dữ liệu khác. Hãy đối chiếu và sửa mã trong file trước khi chạy.', 1;

    INSERT INTO dbo.SanPham (MaSP, TenSP, MaLoai, ThuongHieu, HinhAnh)
    SELECT s.MaSP, s.TenSP, loaiThucTe.MaLoai, s.ThuongHieu, s.HinhAnh
    FROM @SanPham AS s
    JOIN @Loai AS l ON l.MaLoai = s.MaLoai
    JOIN dbo.LoaiSanPham AS loaiThucTe ON loaiThucTe.TenLoai = l.TenLoai
    WHERE NOT EXISTS (SELECT 1 FROM dbo.SanPham WHERE MaSP = s.MaSP);

    -- 3. Tạo size: túi dùng Free; quần áo và giày có ba size.
    DECLARE @Size TABLE
    (
        MaLoai varchar(10) NOT NULL,
        ThuTu int NOT NULL,
        Size nvarchar(10) NOT NULL,
        PRIMARY KEY (MaLoai, ThuTu)
    );
    INSERT INTO @Size (MaLoai, ThuTu, Size)
    VALUES
        ('LP001', 1, N'M'),
        ('LP001', 2, N'L'),
        ('LP001', 3, N'XL'),
        ('LP002', 1, N'S'),
        ('LP002', 2, N'M'),
        ('LP002', 3, N'L'),
        ('LP003', 1, N'Free'),
        ('LP004', 1, N'40'),
        ('LP004', 2, N'41'),
        ('LP004', 3, N'42'),
        ('LP005', 1, N'36'),
        ('LP005', 2, N'37'),
        ('LP005', 3, N'38');

    DECLARE @BienThe TABLE
    (
        MaBT varchar(10) PRIMARY KEY,
        MaSP varchar(10) NOT NULL,
        Size nvarchar(10) NOT NULL,
        MauSac nvarchar(30) NOT NULL,
        DonGiaNhap decimal(18, 0) NOT NULL,
        DonGiaBan decimal(18, 0) NOT NULL,
        SoLuongTon int NOT NULL,
        UNIQUE (MaSP, Size, MauSac)
    );
    -- Ví dụ: SP001 -> BT00101, BT00102, BT00103.
    INSERT INTO @BienThe (MaBT, MaSP, Size, MauSac, DonGiaNhap, DonGiaBan, SoLuongTon)
    SELECT 'BT' + SUBSTRING(s.MaSP, 3, 3)
                + RIGHT('00' + CAST(z.ThuTu AS varchar(2)), 2),
           s.MaSP, z.Size, s.MauSac, s.DonGiaNhap, s.DonGiaBan, @TonDauKy
    FROM @SanPham AS s
    JOIN @Size AS z ON z.MaLoai = s.MaLoai;

    IF EXISTS
    (
        SELECT 1
        FROM @BienThe AS b
        JOIN dbo.BienTheSanPham AS cu ON cu.MaBT = b.MaBT
        WHERE cu.MaSP <> b.MaSP OR cu.Size <> b.Size OR cu.MauSac <> b.MauSac
    )
        THROW 50003, N'Mã biến thể BTxxx01–BTxxx03 đã thuộc biến thể khác. Hãy sửa quy tắc mã trong file.', 1;

    INSERT INTO dbo.BienTheSanPham
        (MaBT, MaSP, Size, MauSac, DonGiaNhap, DonGiaBan, SoLuongTon)
    SELECT b.MaBT, b.MaSP, b.Size, b.MauSac, b.DonGiaNhap, b.DonGiaBan, b.SoLuongTon
    FROM @BienThe AS b
    WHERE NOT EXISTS
    (
        SELECT 1 FROM dbo.BienTheSanPham AS cu
        WHERE cu.MaSP = b.MaSP AND cu.Size = b.Size AND cu.MauSac = b.MauSac
    );

    COMMIT TRANSACTION;

    -- 4. Kiểm tra dữ liệu vừa thêm: tên loại, đường dẫn ảnh, giá và tồn thực tế.
    SELECT s.MaSP, s.TenSP, l.TenLoai, s.ThuongHieu, s.HinhAnh,
           b.MaBT, b.Size, b.MauSac, b.DonGiaNhap, b.DonGiaBan, b.SoLuongTon
    FROM dbo.SanPham AS s
    JOIN @SanPham AS mau ON mau.MaSP = s.MaSP
    JOIN dbo.LoaiSanPham AS l ON l.MaLoai = s.MaLoai
    JOIN dbo.BienTheSanPham AS b ON b.MaSP = s.MaSP
    ORDER BY s.MaSP, b.Size;

    PRINT N'Đã thêm dữ liệu còn thiếu. Dữ liệu có sẵn được giữ nguyên.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
