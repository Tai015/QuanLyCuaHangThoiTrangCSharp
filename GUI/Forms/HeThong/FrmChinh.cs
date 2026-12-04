using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using GUI.UserControls;
using DTO;

namespace GUI.Forms.HeThong
{
    public partial class FrmChinh : Form
    {
        private readonly NhanVienDTO nhanVienDangNhap;
        private readonly List<IDisposable> taiNguyen = new();
        private readonly Color mauMenu = Color.FromArgb(111, 29, 55);
        private readonly Color mauHover = Color.FromArgb(128, 43, 69);
        private readonly Color mauChon = Color.FromArgb(142, 53, 80);
        private readonly Color mauPhu = Color.FromArgb(230, 207, 215);
        private readonly Color mauKe = Color.FromArgb(153, 88, 109);

        private Button? nutDangChon;
        private Label lblTieuDeTrang = null!;
        private Panel pnlNoiDung = null!;
        private Panel pnlCuonMenu = null!;

        public bool YeuCauDangXuat { get; private set; }

        public FrmChinh(NhanVienDTO nhanVien)
        {
            InitializeComponent();
            nhanVienDangNhap = nhanVien
                ?? throw new ArgumentNullException(nameof(nhanVien));
            KhoiTaoGiaoDien();

            Disposed += (s, e) =>
            {
                foreach (IDisposable item in taiNguyen)
                    item.Dispose();
                taiNguyen.Clear();
            };
        }

        private void KhoiTaoGiaoDien()
        {
            SuspendLayout();
            Text = $"TaiFashion - {nhanVienDangNhap.HoTen}";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1200, 740);
            MinimumSize = new Size(1000, 650);
            WindowState = FormWindowState.Maximized;
            Font = TaoFont(10);
            BackColor = Color.FromArgb(246, 244, 247);
            DoubleBuffered = true;

            var khung = new TableLayoutPanel
            {
                Name = "tlpChinh", Dock = DockStyle.Fill,
                ColumnCount = 2, RowCount = 1,
                Margin = Padding.Empty, Padding = Padding.Empty
            };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 264));
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var sidebar = new TableLayoutPanel
            {
                Name = "tlpSidebar", Dock = DockStyle.Fill,
                ColumnCount = 1, RowCount = 3,
                BackColor = mauMenu, Margin = Padding.Empty,
                Padding = new Padding(12, 12, 12, 8)
            };
            sidebar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            sidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));

            var benPhai = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
                Margin = Padding.Empty, Padding = new Padding(24)
            };
            benPhai.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            benPhai.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            benPhai.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            lblTieuDeTrang = TaoNhan("Tổng quan", 20, FontStyle.Bold, mauMenu);
            lblTieuDeTrang.Name = "lblTieuDeTrang";
            pnlNoiDung = new Panel
            {
                Name = "pnlNoiDung", Dock = DockStyle.Fill,
                BackColor = Color.White, Margin = Padding.Empty,
                Padding = new Padding(16)
            };
            benPhai.Controls.Add(lblTieuDeTrang, 0, 0);
            benPhai.Controls.Add(pnlNoiDung, 0, 1);

            sidebar.Controls.Add(TaoThuongHieu(), 0, 0);
            sidebar.Controls.Add(TaoMenu(), 0, 1);
            sidebar.Controls.Add(TaoTaiKhoan(), 0, 2);
            khung.Controls.Add(sidebar, 0, 0);
            khung.Controls.Add(benPhai, 1, 0);
            Controls.Add(khung);
            ResumeLayout(true);
        }

        private Control TaoThuongHieu()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            var bang = new TableLayoutPanel
            {
                Dock = DockStyle.Top, Height = 46,
                ColumnCount = 2, RowCount = 2, Margin = Padding.Empty
            };
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 48));
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            bang.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
            bang.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));

            var logo = new Panel
            {
                Size = new Size(38, 38), Anchor = AnchorStyles.None,
                BackColor = Color.FromArgb(137, 39, 58), Margin = Padding.Empty
            };
            BoGoc(logo, 8);
            logo.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Color.FromArgb(212, 178, 123), 1.8f);
                e.Graphics.DrawArc(pen, 15, 6, 9, 9, 180, 270);
                e.Graphics.DrawLine(pen, 19, 14, 19, 18);
                e.Graphics.DrawLines(pen, new PointF[]
                {
                    new(19, 18), new(6, 26), new(6, 28),
                    new(32, 28), new(32, 26), new(19, 18)
                });
            };
            bang.Controls.Add(logo, 0, 0);
            bang.SetRowSpan(logo, 2);
            bang.Controls.Add(TaoNhan("TAIFASHION", 11, FontStyle.Bold, Color.White), 1, 0);
            bang.Controls.Add(TaoNhan("FASHION MANAGEMENT", 7.5f, FontStyle.Regular, mauPhu), 1, 1);
            panel.Controls.Add(bang);
            panel.Controls.Add(new Panel
            {
                Dock = DockStyle.Bottom, Height = 1, BackColor = mauKe
            });
            return panel;
        }

        private Control TaoMenu()
        {
            pnlCuonMenu = new Panel
            {
                Name = "pnlCuonMenu", Dock = DockStyle.Fill,
                AutoScroll = true, Margin = Padding.Empty
            };
            var bang = new TableLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1, RowCount = 0, Margin = Padding.Empty
            };
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            Button tongQuan = TaoNutMenu("Tổng quan", "\uE80F");
            ThemHang(bang, tongQuan, 40);
            ThemNhom(bang, "QUẢN LÝ BÁN HÀNG");
            ThemHang(bang, TaoNutMenu("Bán hàng", "\uE7BF"), 38);
            ThemHang(bang, TaoNutMenu("Hóa đơn", "\uE8A5"), 38);
            ThemHang(bang, TaoNutMenu("Khách hàng", "\uE716"), 38);
            ThemDuongKe(bang);
            ThemNhom(bang, "QUẢN LÝ KHO");
            ThemHang(bang, TaoNutMenu("Sản phẩm", "\uE7B8"), 38);
            ThemHang(bang, TaoNutMenu("Biến thể sản phẩm", "\uE8A9"), 38);
            ThemHang(bang, TaoNutMenu("Loại sản phẩm", "\uE8EC"), 38);
            ThemHang(bang, TaoNutMenu("Nhà cung cấp", "\uE821"), 38);
            ThemHang(bang, TaoNutMenu("Phiếu nhập", "\uE8B5"), 38);
            ThemDuongKe(bang);
            if(nhanVienDangNhap.VaiTro == "QuanLy")
            {
                ThemDuongKe(bang);
                ThemNhom(bang, "HỆ THỐNG");
                ThemHang(bang, TaoNutMenu("Nhân viên", "\uE77B"), 38);
                ThemHang(bang, TaoNutMenu("Thống kê – Báo cáo", "\uEB11"), 38);
                ThemHang(bang, TaoNutMenu("Tham số hệ thống", "\uE9E9"), 38);
            }

            pnlCuonMenu.Controls.Add(bang);
            ChonMenu(tongQuan);
            return pnlCuonMenu;
        }

        private Button TaoNutMenu(string ten, string maIcon)
        {
            var nut = new Button
            {
                Text = ten, Dock = DockStyle.Fill,
                Font = TaoFont(9.5f, FontStyle.Bold),
                Image = TaoIcon(maIcon, Color.White),
                ImageAlign = ContentAlignment.MiddleLeft,
                TextAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                BackColor = mauMenu, ForeColor = Color.White,
                UseVisualStyleBackColor = false, FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 2, 0, 2),
                Padding = new Padding(8, 0, 4, 0), Cursor = Cursors.Hand
            };
            nut.FlatAppearance.BorderSize = 0;
            nut.FlatAppearance.MouseOverBackColor = mauHover;
            nut.FlatAppearance.MouseDownBackColor = mauChon;
            BoGoc(nut, 7);
            nut.Click += (s, e) => ChonMenu(nut);
            nut.Enter += (s, e) => pnlCuonMenu.ScrollControlIntoView(nut);
            return nut;
        }

        private void ChonMenu(Button nut)
        {
            if (nutDangChon != null)
            {
                nutDangChon.BackColor = mauMenu;
                nutDangChon.FlatAppearance.MouseOverBackColor = mauHover;
                nutDangChon.AccessibleDescription = string.Empty;
            }
            nutDangChon = nut;
            nut.BackColor = mauChon;
            nut.FlatAppearance.MouseOverBackColor = mauChon;
            nut.AccessibleDescription = "Đang chọn";
            lblTieuDeTrang.Text = nut.Text;
            switch (nut.Text)
            {
                case "Tổng quan":
                    MoTrang(new UcTongQuan());
                    break;
                case "Loại sản phẩm":
                    MoTrang(new UcLoaiSanPham());
                    break;
                case "Nhà cung cấp":
                    MoTrang(new UcNhaCungCap());
                    break;
                case "Khách hàng":
                    MoTrang(new UcKhachHang());
                    break;
                case "Sản phẩm":
                    MoTrang(new UcSanPham());
                    break;
                case "Biến thể sản phẩm":
                    MoTrang(new UcBienTheSanPham());
                    break;
                case "Nhân viên":
                    if (nhanVienDangNhap.VaiTro != "QuanLy")
                    {
                        MessageBox.Show("Chỉ Quản lý mới được truy cập mục Nhân viên!", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    MoTrang(new UcNhanVien(nhanVienDangNhap.MaNV));
                    break;
                case "Phiếu nhập":
                    MoTrang(new UcPhieuNhap(nhanVienDangNhap.MaNV));
                    break;
                case "Bán hàng":
                    MoTrang(new UcBanHang(nhanVienDangNhap.MaNV));
                    break;
                case "Hóa đơn":
                    MoTrang(new UcHoaDon());
                    break;
                case "Thống kê – Báo cáo":
                    if (nhanVienDangNhap.VaiTro != "QuanLy") return;
                    MoTrang(new UcThongKe());
                    break;
                case "Tham số hệ thống":
                    if (nhanVienDangNhap.VaiTro != "QuanLy") return;
                    MoTrang(new UcThamSo());
                    break;
            }
        }

        private Control TaoTaiKhoan()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            panel.Controls.Add(new Panel
            {
                Dock = DockStyle.Top, Height = 1, BackColor = mauKe
            });
            var bang = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1,
                Padding = new Padding(0, 10, 0, 0), Margin = Padding.Empty
            };
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42));
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 36));
            bang.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var avatar = new PictureBox
            {
                Size = new Size(34, 34), Anchor = AnchorStyles.None,
                BackColor = Color.White, Image = TaoIcon("\uE77B", mauMenu),
                SizeMode = PictureBoxSizeMode.CenterImage, Margin = Padding.Empty,
                TabStop = false
            };
            BoGoc(avatar, 17);
            var thongTin = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
                Margin = Padding.Empty
            };
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            thongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            thongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            Label ten = TaoNhan(nhanVienDangNhap.HoTen, 9, FontStyle.Bold, Color.White);
            ten.TextAlign = ContentAlignment.BottomLeft;
            Label vaiTro = TaoNhan(nhanVienDangNhap.VaiTro, 8, FontStyle.Regular, mauPhu);
            vaiTro.TextAlign = ContentAlignment.TopLeft;
            thongTin.Controls.Add(ten, 0, 0);
            thongTin.Controls.Add(vaiTro, 0, 1);

            var dangXuat = new Button
            {
                Name = "btnDangXuat", Dock = DockStyle.Fill,
                Image = TaoIcon("\uF3B1", Color.White),
                BackColor = mauMenu, FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false, Cursor = Cursors.Hand,
                Margin = new Padding(0, 8, 0, 8), AccessibleName = "Đăng xuất"
            };
            dangXuat.FlatAppearance.BorderSize = 0;
            dangXuat.FlatAppearance.MouseOverBackColor = mauHover;
            BoGoc(dangXuat, 7);
            dangXuat.Click += DangXuat_Click;
            var goiY = new ToolTip();
            taiNguyen.Add(goiY);
            goiY.SetToolTip(dangXuat, "Đăng xuất");

            bang.Controls.Add(avatar, 0, 0);
            bang.Controls.Add(thongTin, 1, 0);
            bang.Controls.Add(dangXuat, 2, 0);
            panel.Controls.Add(bang);
            return panel;
        }

        private void DangXuat_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Bạn muốn đăng xuất?", "TaiFashion",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            YeuCauDangXuat = true;
            Close();
        }

        private void ThemHang(TableLayoutPanel bang, Control control, int cao)
        {
            int hang = bang.RowCount++;
            bang.RowStyles.Add(new RowStyle(SizeType.Absolute, cao));
            bang.Controls.Add(control, 0, hang);
        }

        private void ThemNhom(TableLayoutPanel bang, string ten)
        {
            Label nhan = TaoNhan(ten, 8, FontStyle.Bold, mauPhu);
            nhan.TextAlign = ContentAlignment.BottomLeft;
            nhan.Padding = new Padding(0, 0, 0, 5);
            ThemHang(bang, nhan, 30);
        }

        private void ThemDuongKe(TableLayoutPanel bang)
        {
            ThemHang(bang, new Panel
            {
                Dock = DockStyle.Fill, BackColor = mauKe,
                Margin = new Padding(0, 10, 0, 9)
            }, 20);
        }

        private Label TaoNhan(string text, float co, FontStyle kieu, Color mau)
        {
            return new Label
            {
                Text = text, Font = TaoFont(co, kieu), ForeColor = mau,
                Dock = DockStyle.Fill, AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty
            };
        }

        private Font TaoFont(float co, FontStyle kieu = FontStyle.Regular)
        {
            var font = new Font("Segoe UI", co, kieu);
            taiNguyen.Add(font);
            return font;
        }

        private Image TaoIcon(string ma, Color mau)
        {
            var anh = new Bitmap(24, 24);
            using var g = Graphics.FromImage(anh);
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using var font = new Font("Segoe MDL2 Assets", 15, FontStyle.Regular, GraphicsUnit.Pixel);
            using var brush = new SolidBrush(mau);
            using var format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            g.DrawString(ma, font, brush, new RectangleF(0, 0, 24, 24), format);
            taiNguyen.Add(anh);
            return anh;
        }

        private void BoGoc(Control control, int banKinh)
        {
            void CapNhat()
            {
                if (control.Width < 2 || control.Height < 2) return;
                using var path = new GraphicsPath();
                path.AddRoundedRectangle(
                    new RectangleF(0, 0, control.Width, control.Height),
                    new SizeF(banKinh, banKinh));
                control.Region = new Region(path);
            }
            control.SizeChanged += (s, e) => CapNhat();
            CapNhat();
        }
        private void MoTrang(UserControl uc)
        {
            foreach (Control c in pnlNoiDung.Controls)
                c.Dispose();
            pnlNoiDung.Controls.Clear();

            uc.Dock = DockStyle.Fill;
            pnlNoiDung.Controls.Add(uc);
        }
    }
}