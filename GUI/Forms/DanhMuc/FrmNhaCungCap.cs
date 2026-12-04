using System;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI.Forms.DanhMuc
{
    public class FrmNhaCungCap : Form
    {
        private readonly NhaCungCapBUS bus;
        private readonly NhaCungCapDTO? nccSua;
        private readonly Color mauChinh = Color.FromArgb(111, 29, 55);

        private TextBox txtMa = null!;
        private TextBox txtTen = null!;
        private TextBox txtSDT = null!;
        private TextBox txtEmail = null!;
        private TextBox txtDiaChi = null!;

        public FrmNhaCungCap(NhaCungCapBUS bus, NhaCungCapDTO? nccSua = null)
        {
            this.bus = bus;
            this.nccSua = nccSua;

            Text = nccSua == null ? "Thêm nhà cung cấp" : "Sửa nhà cung cấp";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(460, 310);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            TaoGiaoDien();
            NapDuLieu();
        }

        private void TaoGiaoDien()
        {
            var khung = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6,
                Padding = new Padding(18)
            };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 5; i++) khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            txtMa = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 10 };
            txtTen = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 100 };
            txtSDT = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 15 };
            txtEmail = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 100 };
            txtDiaChi = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 200 };

            ThemDong(khung, 0, "Mã NCC:", txtMa);
            ThemDong(khung, 1, "Tên NCC:", txtTen);
            ThemDong(khung, 2, "SĐT:", txtSDT);
            ThemDong(khung, 3, "Email:", txtEmail);
            ThemDong(khung, 4, "Địa chỉ:", txtDiaChi);

            var thanhNut = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 14, 0, 0)
            };
            var btnLuu = new Button
            {
                Text = "Lưu", Width = 95, Height = 34,
                BackColor = mauChinh, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.Click += BtnLuu_Click;

            var btnHuy = new Button
            {
                Text = "Hủy", Width = 95, Height = 34,
                BackColor = Color.DimGray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 8, 0)
            };
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.Click += (s, e) => Close();

            thanhNut.Controls.Add(btnLuu);
            thanhNut.Controls.Add(btnHuy);
            khung.Controls.Add(thanhNut, 0, 5);
            khung.SetColumnSpan(thanhNut, 2);

            AcceptButton = btnLuu;
            CancelButton = btnHuy;
            Controls.Add(khung);
        }

        private void ThemDong(TableLayoutPanel khung, int hang, string nhan, TextBox txt)
        {
            khung.Controls.Add(new Label { Text = nhan, AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(0, 0, 12, 0) }, 0, hang);
            khung.Controls.Add(txt, 1, hang);
        }

        private void NapDuLieu()
        {
            if (nccSua == null) return;
            txtMa.Text = nccSua.MaNCC;
            txtTen.Text = nccSua.TenNCC;
            txtSDT.Text = nccSua.SDT ?? "";
            txtEmail.Text = nccSua.Email ?? "";
            txtDiaChi.Text = nccSua.DiaChi ?? "";
            txtMa.Enabled = false;
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            try
            {
                var ncc = new NhaCungCapDTO
                {
                    MaNCC = txtMa.Text,
                    TenNCC = txtTen.Text,
                    SDT = txtSDT.Text,
                    Email = txtEmail.Text,
                    DiaChi = txtDiaChi.Text
                };

                bool ok = nccSua == null ? bus.Them(ncc) : bus.Sua(ncc);
                if (ok)
                {
                    MessageBox.Show(nccSua == null ? "Thêm thành công!" : "Cập nhật thành công!",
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