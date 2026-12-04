using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using BUS;

namespace GUI.Forms.HeThong
{
    public partial class FrmDangNhap : Form
    {
        private readonly NhanVienBUS nhanVienBUS = new NhanVienBUS();

        private TextBox txtTaiKhoan = null!;
        private TextBox txtMatKhau = null!;

        private Button btnHienMatKhau = null!;
        private Button btnDangNhap = null!;
        private Button btnThoat = null!;

        private bool hienMatKhau = false;

        private readonly Color mauDo = Color.FromArgb(135, 11, 53);
        private readonly Color mauDoDam = Color.FromArgb(106, 8, 40);
        private readonly Color mauKem = Color.FromArgb(250, 244, 244);
        private readonly Color mauChu = Color.FromArgb(30, 25, 32);
        private readonly Color mauXam = Color.FromArgb(125, 115, 128);
        private readonly Color mauVien = Color.FromArgb(205, 195, 200);

        public FrmDangNhap()
        {
            InitializeComponent();
            KhoiTaoGiaoDien();
        }

        // =====================================================
        // HÀM TIỆN ÍCH
        // =====================================================

        // Tạo bản sao ảnh với kích thước phù hợp (chất lượng cao, giữ nền trong suốt).
        private Image ThuNhoAnh(Image anhGoc, int rong, int cao)
        {
            if (anhGoc == null)
                return null;

            // Nhân theo DPI để icon vẫn nét khi Windows scale 125%, 150%...
            float heSo = DeviceDpi / 96f;
            int w = Math.Max(1, (int)(rong * heSo));
            int h = Math.Max(1, (int)(cao * heSo));

            var bmp = new Bitmap(w, h);
            using (var g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(anhGoc, 0, 0, w, h);
            }
            return bmp;
        }

        // Label dùng AutoSize + Dock.Fill nên chữ không bị cắt khi đổi DPI.
        private Label TaoNhan(
            string text,
            float coChu,
            FontStyle kieu,
            Color mau,
            ContentAlignment canh = ContentAlignment.MiddleLeft)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", coChu, kieu),
                ForeColor = mau,
                TextAlign = canh,
                AutoSize = true,
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };
        }

        // Bảng 1 cột, mỗi control một hàng.
        // hangCuoiGian = true: hàng cuối chiếm hết phần không gian còn lại.
        private TableLayoutPanel TaoBangDoc(bool hangCuoiGian, params Control[] cacHang)
        {
            var bang = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = cacHang.Length,
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };

            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            for (int i = 0; i < cacHang.Length; i++)
            {
                bool hangGian = hangCuoiGian && i == cacHang.Length - 1;

                bang.RowStyles.Add(hangGian
                    ? new RowStyle(SizeType.Percent, 100)
                    : new RowStyle(SizeType.AutoSize));

                bang.Controls.Add(cacHang[i], 0, i);
            }

            return bang;
        }

        // Dòng nhãn có icon nhỏ phía trước (Tên đăng nhập / Mật khẩu).
        private TableLayoutPanel TaoDongNhan(Image icon, string text)
        {
            var dong = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 1,
                Dock = DockStyle.Fill,
                AutoSize = true,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 4, 0, 0)
            };

            dong.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 34));
            dong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            dong.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var pic = new PictureBox
            {
                Image = icon,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(24, 24),
                Anchor = AnchorStyles.None,
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };

            dong.Controls.Add(pic, 0, 0);
            dong.Controls.Add(TaoNhan(text, 12, FontStyle.Bold, mauChu), 1, 0);

            return dong;
        }

        // Khung ô nhập: viền mảnh, đổi sang màu đỏ khi đang focus.
        // Nếu có nutPhai (nút con mắt) thì nút nằm TRONG khung, không bị TextBox đè.
        private GraphicsPath TaoDuongBoGoc(RectangleF vung, float banKinh)
        {
            var path = new GraphicsPath();
            path.AddRoundedRectangle(vung, new SizeF(banKinh, banKinh));
            
            return path;
        }
        private void BoGocNut(Button nut, bool veVien)
        {
            void CapNhatVung()
            {
                if(nut.Width < 4 || nut.Height < 4) return;

                using var path = TaoDuongBoGoc(new RectangleF(0, 0, nut.Width, nut.Height), 10);

                nut.Region = new Region(path);
                nut.Invalidate();
            }
            nut.SizeChanged += (s, e) => CapNhatVung();
            nut.Paint += (s, e)=>
            {
                if(!veVien || nut.Width < 4 || nut.Height < 4) return;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = TaoDuongBoGoc(new RectangleF(1, 1, nut.Width - 3, nut.Height - 3), 10);

                using var pen = new Pen(mauDo, 1.5f);
                e.Graphics.DrawPath(pen, path);
            };
            CapNhatVung();
        }
        private TableLayoutPanel TaoKhungNhap(TextBox txt, Button? nutPhai)
        {
            var khung = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 1,
                Dock = DockStyle.Fill,
                Height = 50,
                BackColor = Color.White,
                Padding = new Padding(12, 4, 6, 4),
                Margin = new Padding(0, 6, 0, 18)
            };

            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, nutPhai == null ? 0 : 42));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            txt.BorderStyle = BorderStyle.None;
            txt.Dock = DockStyle.None;
            txt.Anchor = AnchorStyles.Left | AnchorStyles.Right; // tự canh giữa theo chiều dọc
            txt.Margin = Padding.Empty;

            khung.Controls.Add(txt, 0, 0);

            if (nutPhai != null)
            {
                nutPhai.Dock = DockStyle.Fill;
                nutPhai.Margin = Padding.Empty;
                khung.Controls.Add(nutPhai, 1, 0);
            }

            khung.Paint += (s, e) =>
            {
                if(khung.Width < 4 || khung.Height < 4) return;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                bool dangNhapLieu = khung.ContainsFocus;

                Color mau = dangNhapLieu ? mauDo : mauVien;
                float doDay = dangNhapLieu ? 2f : 1f;
                
                var vungVien = new RectangleF(1,1, khung.Width -3, khung.Height -3);
                using var path = TaoDuongBoGoc(vungVien, 9);
                using var pen = new Pen(mau, doDay);

                e.Graphics.DrawPath(pen, path);
            };

            txt.Enter += (s, e) => khung.Invalidate();
            txt.Leave += (s, e) => khung.Invalidate();

            return khung;
        }

        // =====================================================
        // DỰNG GIAO DIỆN
        // =====================================================

        private void KhoiTaoGiaoDien()
        {
            // CẤU HÌNH FORM
            // Không đặt MinimumSize/MaximumSize: hai thuộc tính này tính cả thanh tiêu đề
            // và viền, nên đặt bằng ClientSize sẽ làm vùng bên trong bị cắt.
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;

            Text = "TaiFashion - Đăng nhập";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(960, 600);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);
            DoubleBuffered = true;

            Controls.Clear();

            // ==============================
            // KHUNG CHÍNH: 2 CỘT 42% | 58%
            // ==============================

            var goc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty
            };
            goc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            goc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            goc.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // ==============================
            // PANEL BÊN TRÁI
            // ==============================

            var pnlTrai = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = Color.White
            };
            var picThuongHieu = new PictureBox
            {
                Image = GUI.Properties.Resources.PanelThuongHieu,
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Margin = Padding.Empty,
                BackColor = Color.White,
                TabStop = false
            };
            pnlTrai.Controls.Add(picThuongHieu);
            // ==============================
            // PANEL BÊN PHẢI
            // ==============================

            var pnlPhai = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 1,
                BackColor = Color.White,
                Margin = Padding.Empty,

                Padding = new Padding(36,28,36,28)
            };
            pnlPhai.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            pnlPhai.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // ----- Tiêu đề: icon + "ĐĂNG NHẬP" + phụ đề -----
            var picUser = new PictureBox
            {
                Image = GUI.Properties.Resources.IconUser,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(76, 76),
                Anchor = AnchorStyles.None,
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };

            var lblTieuDe = TaoNhan("ĐĂNG NHẬP", 30, FontStyle.Bold, mauDo);
            var lblPhuDe = TaoNhan("Vui lòng đăng nhập để tiếp tục", 12, FontStyle.Regular, mauXam);

            var bangChu = TaoBangDoc(false, lblTieuDe, lblPhuDe);
            bangChu.Dock = DockStyle.None;
            bangChu.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            bangChu.AutoSize = true;

            var tieuDe = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 1,
                Dock = DockStyle.Fill,
                AutoSize = true,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 28)
            };
            tieuDe.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92));
            tieuDe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tieuDe.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tieuDe.Controls.Add(picUser, 0, 0);
            tieuDe.Controls.Add(bangChu, 1, 0);
            tieuDe.Margin = new Padding(0, 0, 0, 8);

            var picDuongKe = new PictureBox
            {
                Image = GUI.Properties.Resources.DuongKeTieuDe,
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Height = 8,
                Margin = new Padding(94, 0, 40, 20),
                BackColor = Color.White,
                TabStop = false
            };

            // ----- Ô nhập -----
            txtTaiKhoan = new TextBox
            {
                Name = "txtTaiKhoan",
                Font = new Font("Segoe UI", 13),
                PlaceholderText = "Nhập tên đăng nhập",
                BackColor = Color.White,
                ForeColor = mauChu
            };

            txtMatKhau = new TextBox
            {
                Name = "txtMatKhau",
                Font = new Font("Segoe UI", 13),
                PlaceholderText = "Nhập mật khẩu",
                UseSystemPasswordChar = true,
                BackColor = Color.White,
                ForeColor = mauChu
            };

            // ----- Nút hiện / ẩn mật khẩu (nằm trong khung ô mật khẩu) -----
            btnHienMatKhau = new Button
            {
                Image = ThuNhoAnh(GUI.Properties.Resources.IconEyeOff, 22, 22),
                ImageAlign = ContentAlignment.MiddleCenter,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnHienMatKhau.FlatAppearance.BorderSize = 0;
            btnHienMatKhau.FlatAppearance.MouseOverBackColor = mauKem;
            btnHienMatKhau.FlatAppearance.MouseDownBackColor = mauKem;

            btnHienMatKhau.Click += (s, e) =>
            {
                hienMatKhau = !hienMatKhau;

                txtMatKhau.UseSystemPasswordChar = !hienMatKhau;

                // Giải phóng Bitmap cũ do ThuNhoAnh tạo ra.
                var anhCu = btnHienMatKhau.Image;

                btnHienMatKhau.Image = ThuNhoAnh(
                    hienMatKhau
                        ? GUI.Properties.Resources.IconEye
                        : GUI.Properties.Resources.IconEyeOff,
                    22,
                    22);

                anhCu?.Dispose();
                txtMatKhau.Focus();
            };

            var khungTaiKhoan = TaoKhungNhap(txtTaiKhoan, null);
            var khungMatKhau = TaoKhungNhap(txtMatKhau, btnHienMatKhau);

            // ----- Nút ĐĂNG NHẬP -----
            btnDangNhap = new Button
            {
                Text = "ĐĂNG NHẬP",
                Image = ThuNhoAnh(GUI.Properties.Resources.IconLogin, 28, 28),
                ImageAlign = ContentAlignment.MiddleRight,
                TextAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = mauDo,
                Dock = DockStyle.Fill,
                Height = 54,
                Margin = new Padding(0, 4, 0, 12),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDangNhap.BackgroundImage = GUI.Properties.Resources.NenNutDangNhap;
            btnDangNhap.BackgroundImageLayout = ImageLayout.Stretch;
            btnDangNhap.BackColor = Color.White;
            btnDangNhap.UseVisualStyleBackColor = false;

            btnDangNhap.FlatAppearance.BorderSize = 0;
            btnDangNhap.FlatAppearance.MouseOverBackColor = Color.White;
            btnDangNhap.FlatAppearance.MouseDownBackColor = Color.White;
            btnDangNhap.Click += BtnDangNhap_Click;
            BoGocNut(btnDangNhap, false);

            // ----- Nút THOÁT -----
            btnThoat = new Button
            {
                Text = "THOÁT",
                Image = ThuNhoAnh(GUI.Properties.Resources.IconExit, 28, 28),
                ImageAlign = ContentAlignment.MiddleRight,
                TextAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = mauDo,
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Height = 54,
                Margin = new Padding(0, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.FlatAppearance.BorderSize = 0;
            btnThoat.FlatAppearance.MouseOverBackColor = mauKem;
            btnThoat.FlatAppearance.MouseDownBackColor = Color.FromArgb(240,220,227);
            BoGocNut(btnThoat, true);
            btnThoat.Click += (s, e) =>
            {
                var ketQua = MessageBox.Show(
                    "Bạn có chắc chắn muốn thoát chương trình?",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (ketQua == DialogResult.Yes)
                {
                    Application.Exit();
                }
            };

            // ----- Footer -----
            var lblFooter = TaoNhan("TaiFashion © 2026", 10, FontStyle.Regular, mauXam, ContentAlignment.MiddleCenter);
            lblFooter.Margin = new Padding(0, 24, 0, 0);

            // ----- Gom nội dung, rộng cố định 440px, tự canh giữa panel phải -----
            var noiDung = TaoBangDoc(
                false,
                tieuDe,
                picDuongKe,
                TaoDongNhan(GUI.Properties.Resources.IconUser, "Tên đăng nhập"),
                khungTaiKhoan,
                TaoDongNhan(GUI.Properties.Resources.IconLock, "Mật khẩu"),
                khungMatKhau,
                btnDangNhap,
                btnThoat,
                lblFooter);

            noiDung.Dock = DockStyle.None;
            noiDung.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            noiDung.AutoSize = true;
            noiDung.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            noiDung.Margin = Padding.Empty;
            noiDung.ColumnStyles[0] = new ColumnStyle(SizeType.Percent, 100);

            pnlPhai.Controls.Add(noiDung, 0, 0);

            // ==============================
            // GHÉP VÀO FORM
            // ==============================

            goc.Controls.Add(pnlTrai, 0, 0);
            goc.Controls.Add(pnlPhai, 1, 0);
            Controls.Add(goc);

            // ENTER ĐỂ ĐĂNG NHẬP
            AcceptButton = btnDangNhap;

            // FOCUS VÀO TÊN ĐĂNG NHẬP
            ActiveControl = txtTaiKhoan;

            // Giải phóng các Bitmap tự tạo khi đóng form.
            FormClosed += (s, e) =>
            {
                btnDangNhap.Image?.Dispose();
                btnThoat.Image?.Dispose();
                btnHienMatKhau.Image?.Dispose();
            };
        }

        // ==============================
        // XỬ LÝ ĐĂNG NHẬP
        // ==============================

        private void BtnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                var nhanVien = nhanVienBUS.DangNhap(
                    txtTaiKhoan.Text.Trim(),
                    txtMatKhau.Text
                );

                if (nhanVien == null)
                {
                    MessageBox.Show(
                        "Tên đăng nhập hoặc mật khẩu không chính xác.",
                        "Đăng nhập thất bại",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                    return;
                }

                MessageBox.Show(
                    $"Xin chào {nhanVien.HoTen}!",
                    "Đăng nhập thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                using var frmChinh = new FrmChinh(nhanVien);
                Hide();
                try
                {
                    frmChinh.ShowDialog();
                }
                catch (Exception ex)
                {
                   Show();
                   throw;
                }
                if(frmChinh.YeuCauDangXuat)
                {
                    txtMatKhau.Clear();

                    Show();
                    ActiveControl = txtTaiKhoan;
                }
                else
                {
                    Close();
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Thông tin chưa hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể đăng nhập. Chi tiết lỗi: " + ex.Message,
                    "Lỗi đăng nhập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}