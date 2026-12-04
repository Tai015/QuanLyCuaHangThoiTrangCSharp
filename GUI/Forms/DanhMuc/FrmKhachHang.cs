using System;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI.Forms.DanhMuc
{
    public class FrmKhachHang : Form
    {
        private readonly KhachHangBUS bus;
        private readonly KhachHangDTO? khSua;
        private readonly Color mauChinh = Color.FromArgb(111, 29, 55);

        private TextBox txtMa = null!;
        private TextBox txtHoTen = null!;
        private ComboBox cboGioiTinh = null!;
        private DateTimePicker dtpNgaySinh = null!;
        private TextBox txtSDT = null!;
        private TextBox txtEmail = null!;
        private TextBox txtDiaChi = null!;

        public FrmKhachHang(KhachHangBUS bus, KhachHangDTO? khSua = null)
        {
            this.bus = bus;
            this.khSua = khSua;

            Text = khSua == null ? "Thêm khách hàng" : "Sửa khách hàng";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(470, 395);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            TaoGiaoDien();
            NapDuLieu();
        }

        private void TaoGiaoDien()
        {
            var khung = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 8,
                Padding = new Padding(18)
            };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 7; i++) khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            txtMa = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 10 };
            txtHoTen = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 100 };
            cboGioiTinh = new ComboBox
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboGioiTinh.Items.AddRange(new object[] { "", "Nam", "Nữ" });
            cboGioiTinh.SelectedIndex = 0;

            dtpNgaySinh = new DateTimePicker
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                ShowCheckBox = true,
                Checked = false
            };
            txtSDT = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 15 };
            txtEmail = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 100 };
            txtDiaChi = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 200 };

            ThemDong(khung, 0, "Mã KH:", txtMa);
            ThemDong(khung, 1, "Họ tên:", txtHoTen);
            ThemDong(khung, 2, "Giới tính:", cboGioiTinh);
            ThemDong(khung, 3, "Ngày sinh:", dtpNgaySinh);
            ThemDong(khung, 4, "SĐT:", txtSDT);
            ThemDong(khung, 5, "Email:", txtEmail);
            ThemDong(khung, 6, "Địa chỉ:", txtDiaChi);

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
            khung.Controls.Add(thanhNut, 0, 7);
            khung.SetColumnSpan(thanhNut, 2);

            AcceptButton = btnLuu;
            CancelButton = btnHuy;
            Controls.Add(khung);
        }

        private void ThemDong(TableLayoutPanel khung, int hang, string nhan, Control ctrl)
        {
            khung.Controls.Add(new Label { Text = nhan, AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(0, 0, 12, 0) }, 0, hang);
            khung.Controls.Add(ctrl, 1, hang);
        }

        private void NapDuLieu()
        {
            if (khSua == null) return;
            txtMa.Text = khSua.MaKH;
            txtHoTen.Text = khSua.HoTen;
            cboGioiTinh.SelectedItem = khSua.GioiTinh ?? "";
            if (khSua.NgaySinh.HasValue)
            {
                dtpNgaySinh.Checked = true;
                dtpNgaySinh.Value = khSua.NgaySinh.Value;
            }
            else
            {
                dtpNgaySinh.Checked = false;
            }
            txtSDT.Text = khSua.SDT;
            txtEmail.Text = khSua.Email ?? "";
            txtDiaChi.Text = khSua.DiaChi ?? "";
            txtMa.Enabled = false;
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            try
            {
                var kh = new KhachHangDTO
                {
                    MaKH = txtMa.Text,
                    HoTen = txtHoTen.Text,
                    GioiTinh = cboGioiTinh.SelectedItem?.ToString(),
                    NgaySinh = dtpNgaySinh.Checked ? dtpNgaySinh.Value.Date : null,
                    SDT = txtSDT.Text,
                    Email = txtEmail.Text,
                    DiaChi = txtDiaChi.Text
                };

                bool ok = khSua == null ? bus.Them(kh) : bus.Sua(kh);
                if (ok)
                {
                    MessageBox.Show(khSua == null ? "Thêm thành công!" : "Cập nhật thành công!",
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