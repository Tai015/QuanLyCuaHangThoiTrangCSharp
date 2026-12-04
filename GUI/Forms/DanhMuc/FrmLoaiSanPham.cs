using System;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI.Forms.DanhMuc
{
    public class FrmLoaiSanPham : Form
    {
        private readonly LoaiSanPhamBUS bus;
        private readonly LoaiSanPhamDTO? loaiSua;
        private readonly Color mauChinh = Color.FromArgb(111, 29, 55);

        private TextBox txtMa = null!;
        private TextBox txtTen = null!;

        public FrmLoaiSanPham(LoaiSanPhamBUS bus, LoaiSanPhamDTO? loaiSua = null)
        {
            this.bus = bus;
            this.loaiSua = loaiSua;

            Text = loaiSua == null ? "Thêm loại sản phẩm" : "Sửa loại sản phẩm";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(420, 185);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            TaoGiaoDien();
            NapDuLieu();
        }

        private void TaoGiaoDien()
        {
            var khung = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Padding = new Padding(18)
            };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            txtMa = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 10 };
            txtTen = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 100 };

            khung.Controls.Add(new Label { Text = "Mã loại:", AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(0, 0, 12, 0) }, 0, 0);
            khung.Controls.Add(txtMa, 1, 0);
            khung.Controls.Add(new Label { Text = "Tên loại:", AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(0, 0, 12, 0) }, 0, 1);
            khung.Controls.Add(txtTen, 1, 1);

            var thanhNut = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 14, 0, 0)
            };
            var btnLuu = new Button
            {
                Text = "Lưu",
                Width = 95,
                Height = 34,
                BackColor = mauChinh,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.Click += BtnLuu_Click;

            var btnHuy = new Button
            {
                Text = "Hủy",
                Width = 95,
                Height = 34,
                BackColor = Color.DimGray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 8, 0)
            };
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.Click += (s, e) => Close();

            thanhNut.Controls.Add(btnLuu);
            thanhNut.Controls.Add(btnHuy);
            khung.Controls.Add(thanhNut, 0, 2);
            khung.SetColumnSpan(thanhNut, 2);

            AcceptButton = btnLuu; // Bấm Enter để Lưu
            CancelButton = btnHuy; // Bấm Esc để Hủy
            Controls.Add(khung);
        }

        private void NapDuLieu()
        {
            if (loaiSua == null) return;
            txtMa.Text = loaiSua.MaLoai;
            txtTen.Text = loaiSua.TenLoai;
            txtMa.Enabled = false; // Khóa mã khi sửa
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            try
            {
                var loai = new LoaiSanPhamDTO
                {
                    MaLoai = txtMa.Text,
                    TenLoai = txtTen.Text
                };

                bool ok = loaiSua == null ? bus.Them(loai) : bus.Sua(loai);
                if (ok)
                {
                    MessageBox.Show(loaiSua == null ? "Thêm thành công!" : "Cập nhật thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}