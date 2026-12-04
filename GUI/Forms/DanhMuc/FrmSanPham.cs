using System;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI.Forms.DanhMuc
{
    public class FrmSanPham : Form
    {
        private readonly SanPhamBUS bus;
        private readonly SanPhamDTO? spSua;
        private readonly Color mauChinh = Color.FromArgb(111, 29, 55);

        private TextBox txtMa = null!;
        private TextBox txtTen = null!;
        private TextBox txtMaLoai = null!;
        private TextBox txtThuongHieu = null!;
        private TextBox txtHinhAnh = null!;

        public FrmSanPham(SanPhamBUS bus, SanPhamDTO? spSua = null)
        {
            this.bus = bus;
            this.spSua = spSua;

            Text = spSua == null ? "Thêm sản phẩm" : "Sửa sản phẩm";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(490, 320);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            TaoGiaoDien();
            NapDuLieu();
        }

        private void TaoGiaoDien()
        {
            var khung = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 6,
                Padding = new Padding(18)
            };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 55));
            for (int i = 0; i < 5; i++) khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            txtMa = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 10 };
            txtTen = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 150 };
            txtMaLoai = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, ReadOnly = true }; // Khóa nhập tay
            txtThuongHieu = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 50 };
            txtHinhAnh = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 255 };

            var btnChonLoai = new Button { Text = "...", Dock = DockStyle.Fill, Margin = new Padding(6, 5, 0, 5), Cursor = Cursors.Hand };
            btnChonLoai.Click += (s, e) =>
            {
                using var frm = new FrmChonLoaiSanPham();
                if (frm.ShowDialog(this) == DialogResult.OK)
                    txtMaLoai.Text = FrmChonLoaiSanPham.MaLoaiChon;
            };

            var btnChonAnh = new Button { Text = "Ảnh", Dock = DockStyle.Fill, Margin = new Padding(6, 5, 0, 5), Cursor = Cursors.Hand };
            btnChonAnh.Click += (s, e) =>
            {
                using var ofd = new OpenFileDialog { Filter = "Ảnh|*.jpg;*.jpeg;*.png;*.bmp" };
                if (ofd.ShowDialog(this) == DialogResult.OK)
                    txtHinhAnh.Text = ofd.FileName;
            };

            ThemDong(khung, 0, "Mã SP:", txtMa, true);
            ThemDong(khung, 1, "Tên SP:", txtTen, true);
            ThemDong(khung, 2, "Mã loại:", txtMaLoai, false);
            khung.Controls.Add(btnChonLoai, 2, 2);
            ThemDong(khung, 3, "Thương hiệu:", txtThuongHieu, true);
            ThemDong(khung, 4, "Hình ảnh:", txtHinhAnh, false);
            khung.Controls.Add(btnChonAnh, 2, 4);

            var thanhNut = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 14, 0, 0) };
            var btnLuu = new Button { Text = "Lưu", Width = 95, Height = 34, BackColor = mauChinh, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.Click += BtnLuu_Click;

            var btnHuy = new Button { Text = "Hủy", Width = 95, Height = 34, BackColor = Color.DimGray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Margin = new Padding(0, 0, 8, 0) };
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.Click += (s, e) => Close();

            thanhNut.Controls.Add(btnLuu);
            thanhNut.Controls.Add(btnHuy);
            khung.Controls.Add(thanhNut, 0, 5);
            khung.SetColumnSpan(thanhNut, 3);

            AcceptButton = btnLuu;
            CancelButton = btnHuy;
            Controls.Add(khung);
        }

        private void ThemDong(TableLayoutPanel khung, int hang, string nhan, Control ctrl, bool gopCot)
        {
            khung.Controls.Add(new Label { Text = nhan, AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(0, 0, 12, 0) }, 0, hang);
            khung.Controls.Add(ctrl, 1, hang);
            if (gopCot) khung.SetColumnSpan(ctrl, 2);
        }

        private void NapDuLieu()
        {
            if (spSua == null) return;
            txtMa.Text = spSua.MaSP;
            txtTen.Text = spSua.TenSP;
            txtMaLoai.Text = spSua.MaLoai;
            txtThuongHieu.Text = spSua.ThuongHieu ?? "";
            txtHinhAnh.Text = spSua.HinhAnh ?? "";
            txtMa.Enabled = false;
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            try
            {
                var sp = new SanPhamDTO
                {
                    MaSP = txtMa.Text,
                    TenSP = txtTen.Text,
                    MaLoai = txtMaLoai.Text,
                    ThuongHieu = txtThuongHieu.Text,
                    HinhAnh = txtHinhAnh.Text
                };
                bool ok = spSua == null ? bus.Them(sp) : bus.Sua(sp);
                if (ok)
                {
                    MessageBox.Show(spSua == null ? "Thêm thành công!" : "Cập nhật thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}