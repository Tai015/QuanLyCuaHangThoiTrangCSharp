using System;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI.Forms.HeThong
{
    public class FrmThamSo : Form
    {
        private readonly ThamSoBUS bus;
        private readonly ThamSoDTO? tsSua;
        private readonly Color mauChinh = Color.FromArgb(111, 29, 55);

        private TextBox txtTen = null!;
        private TextBox txtGiaTri = null!;
        private TextBox txtMoTa = null!;

        public FrmThamSo(ThamSoBUS bus, ThamSoDTO? tsSua = null)
        {
            this.bus = bus;
            this.tsSua = tsSua;

            Text = tsSua == null ? "Thêm tham số" : "Sửa tham số";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(450, 235);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            TaoGiaoDien();
            NapDuLieu();
        }

        private void TaoGiaoDien()
        {
            var khung = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4, Padding = new Padding(18) };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 3; i++) khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            txtTen = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 50 };
            txtGiaTri = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 200 };
            txtMoTa = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 200 };

            khung.Controls.Add(new Label { Text = "Tên tham số:", AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(0, 0, 12, 0) }, 0, 0);
            khung.Controls.Add(txtTen, 1, 0);
            khung.Controls.Add(new Label { Text = "Giá trị:", AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(0, 0, 12, 0) }, 0, 1);
            khung.Controls.Add(txtGiaTri, 1, 1);
            khung.Controls.Add(new Label { Text = "Mô tả:", AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(0, 0, 12, 0) }, 0, 2);
            khung.Controls.Add(txtMoTa, 1, 2);

            var thanhNut = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 14, 0, 0) };
            var btnLuu = new Button { Text = "Lưu", Width = 95, Height = 34, BackColor = mauChinh, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.Click += BtnLuu_Click;

            var btnHuy = new Button { Text = "Hủy", Width = 95, Height = 34, BackColor = Color.DimGray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Margin = new Padding(0, 0, 8, 0) };
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.Click += (s, e) => Close();

            thanhNut.Controls.Add(btnLuu);
            thanhNut.Controls.Add(btnHuy);
            khung.Controls.Add(thanhNut, 0, 3);
            khung.SetColumnSpan(thanhNut, 2);

            AcceptButton = btnLuu;
            CancelButton = btnHuy;
            Controls.Add(khung);
        }

        private void NapDuLieu()
        {
            if (tsSua == null) return;
            txtTen.Text = tsSua.TenThamSo;
            txtGiaTri.Text = tsSua.GiaTri;
            txtMoTa.Text = tsSua.MoTa ?? "";
            txtTen.Enabled = false;
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            try
            {
                var ts = new ThamSoDTO { TenThamSo = txtTen.Text, GiaTri = txtGiaTri.Text, MoTa = txtMoTa.Text };
                bool ok = tsSua == null ? bus.Them(ts) : bus.Sua(ts);
                if (ok)
                {
                    MessageBox.Show(tsSua == null ? "Thêm thành công!" : "Cập nhật thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}