using System;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI.Forms.DanhMuc
{
    public class FrmBienTheSanPham : Form
    {
        private readonly BienTheSanPhamBUS bus;
        private readonly BienTheSanPhamDTO? btSua;
        private readonly Color mauChinh = Color.FromArgb(111, 29, 55);

        private TextBox txtMaBT = null!;
        private TextBox txtMaSP = null!;
        private TextBox txtSize = null!;
        private TextBox txtMau = null!;
        private NumericUpDown numGiaNhap = null!;
        private NumericUpDown numGiaBan = null!;
        private NumericUpDown numTon = null!;

        public FrmBienTheSanPham(BienTheSanPhamBUS bus, BienTheSanPhamDTO? btSua = null)
        {
            this.bus = bus;
            this.btSua = btSua;

            Text = btSua == null ? "Thêm biến thể sản phẩm" : "Sửa biến thể sản phẩm";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(480, 400);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            TaoGiaoDien();
            NapDuLieu();
        }

        private void TaoGiaoDien()
        {
            var khung = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 8, Padding = new Padding(18) };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50));
            for (int i = 0; i < 7; i++) khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            txtMaBT = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 10 };
            txtMaSP = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, ReadOnly = true };
            txtSize = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 10 };
            txtMau = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 30 };

            numGiaNhap = new NumericUpDown { Anchor = AnchorStyles.Left | AnchorStyles.Right, Maximum = 100000000, ThousandsSeparator = true };
            numGiaBan = new NumericUpDown { Anchor = AnchorStyles.Left | AnchorStyles.Right, Maximum = 100000000, ThousandsSeparator = true };
            numTon = new NumericUpDown { Anchor = AnchorStyles.Left | AnchorStyles.Right, Maximum = 1000000, Enabled = false }; // Khóa tồn kho, chỉ tăng/giảm qua Nhập/Bán

            var btnChonSP = new Button { Text = "...", Dock = DockStyle.Fill, Margin = new Padding(6, 5, 0, 5), Cursor = Cursors.Hand };
            btnChonSP.Click += (s, e) =>
            {
                using var frm = new FrmChonSanPham();
                if (frm.ShowDialog(this) == DialogResult.OK)
                    txtMaSP.Text = FrmChonSanPham.MaSPChon;
            };

            ThemDong(khung, 0, "Mã biến thể:", txtMaBT, true);
            ThemDong(khung, 1, "Mã sản phẩm:", txtMaSP, false);
            khung.Controls.Add(btnChonSP, 2, 1);
            ThemDong(khung, 2, "Size:", txtSize, true);
            ThemDong(khung, 3, "Màu sắc:", txtMau, true);
            ThemDong(khung, 4, "Giá nhập:", numGiaNhap, true);
            ThemDong(khung, 5, "Giá bán:", numGiaBan, true);
            ThemDong(khung, 6, "Tồn kho:", numTon, true);

            var thanhNut = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 14, 0, 0) };
            var btnLuu = new Button { Text = "Lưu", Width = 95, Height = 34, BackColor = mauChinh, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.Click += BtnLuu_Click;

            var btnHuy = new Button { Text = "Hủy", Width = 95, Height = 34, BackColor = Color.DimGray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Margin = new Padding(0, 0, 8, 0) };
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.Click += (s, e) => Close();

            thanhNut.Controls.Add(btnLuu);
            thanhNut.Controls.Add(btnHuy);
            khung.Controls.Add(thanhNut, 0, 7);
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
            if (btSua == null) return;
            txtMaBT.Text = btSua.MaBT;
            txtMaSP.Text = btSua.MaSP;
            txtSize.Text = btSua.Size;
            txtMau.Text = btSua.MauSac;
            numGiaNhap.Value = btSua.DonGiaNhap;
            numGiaBan.Value = btSua.DonGiaBan;
            numTon.Value = btSua.SoLuongTon;
            txtMaBT.Enabled = false;
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            try
            {
                var bt = new BienTheSanPhamDTO
                {
                    MaBT = txtMaBT.Text,
                    MaSP = txtMaSP.Text,
                    Size = txtSize.Text,
                    MauSac = txtMau.Text,
                    DonGiaNhap = numGiaNhap.Value,
                    DonGiaBan = numGiaBan.Value,
                    SoLuongTon = (int)numTon.Value
                };

                bool ok = btSua == null ? bus.Them(bt) : bus.Sua(bt);
                if (ok)
                {
                    MessageBox.Show(btSua == null ? "Thêm thành công!" : "Cập nhật thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}