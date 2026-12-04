using System;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI.Forms.HeThong
{
    public class FrmNhanVien : Form
    {
        private readonly NhanVienBUS bus;
        private readonly NhanVienDTO? nvSua;
        private readonly Color mauChinh = Color.FromArgb(111, 29, 55);

        private TextBox txtMa = null!;
        private TextBox txtHoTen = null!;
        private ComboBox cboGioiTinh = null!;
        private DateTimePicker dtpNgaySinh = null!;
        private TextBox txtSDT = null!;
        private TextBox txtDiaChi = null!;
        private TextBox txtChucVu = null!;
        private TextBox txtTenDN = null!;
        private TextBox txtMatKhau = null!;
        private ComboBox cboVaiTro = null!;

        public FrmNhanVien(NhanVienBUS bus, NhanVienDTO? nvSua = null)
        {
            this.bus = bus;
            this.nvSua = nvSua;

            Text = nvSua == null ? "Thêm nhân viên" : "Sửa nhân viên";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(490, 515);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            TaoGiaoDien();
            NapDuLieu();
        }

        private void TaoGiaoDien()
        {
            var khung = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 11, Padding = new Padding(18) };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 10; i++) khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            txtMa = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 10 };
            txtHoTen = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 100 };
            cboGioiTinh = new ComboBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, DropDownStyle = ComboBoxStyle.DropDownList };
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            cboGioiTinh.SelectedIndex = 0;

            dtpNgaySinh = new DateTimePicker { Anchor = AnchorStyles.Left | AnchorStyles.Right, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", ShowCheckBox = true, Checked = false };
            txtSDT = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 15 };
            txtDiaChi = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 200 };
            txtChucVu = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 50 };
            txtTenDN = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 50 };
            txtMatKhau = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 64, UseSystemPasswordChar = true };
            cboVaiTro = new ComboBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, DropDownStyle = ComboBoxStyle.DropDownList };
            cboVaiTro.Items.AddRange(new object[] { "NhanVien", "QuanLy" });
            cboVaiTro.SelectedIndex = 0;

            ThemDong(khung, 0, "Mã NV:", txtMa);
            ThemDong(khung, 1, "Họ tên:", txtHoTen);
            ThemDong(khung, 2, "Giới tính:", cboGioiTinh);
            ThemDong(khung, 3, "Ngày sinh:", dtpNgaySinh);
            ThemDong(khung, 4, "SĐT:", txtSDT);
            ThemDong(khung, 5, "Địa chỉ:", txtDiaChi);
            ThemDong(khung, 6, "Chức vụ:", txtChucVu);
            ThemDong(khung, 7, "Tên ĐN:", txtTenDN);
            ThemDong(khung, 8, "Mật khẩu:", txtMatKhau);
            ThemDong(khung, 9, "Vai trò:", cboVaiTro);

            var thanhNut = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 14, 0, 0) };
            var btnLuu = new Button { Text = "Lưu", Width = 95, Height = 34, BackColor = mauChinh, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.Click += BtnLuu_Click;

            var btnHuy = new Button { Text = "Hủy", Width = 95, Height = 34, BackColor = Color.DimGray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Margin = new Padding(0, 0, 8, 0) };
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.Click += (s, e) => Close();

            thanhNut.Controls.Add(btnLuu);
            thanhNut.Controls.Add(btnHuy);
            khung.Controls.Add(thanhNut, 0, 10);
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
            if (nvSua == null) return;
            txtMa.Text = nvSua.MaNV;
            txtHoTen.Text = nvSua.HoTen;
            cboGioiTinh.SelectedItem = nvSua.GioiTinh;
            if (nvSua.NgaySinh.HasValue) { dtpNgaySinh.Checked = true; dtpNgaySinh.Value = nvSua.NgaySinh.Value; }
            txtSDT.Text = nvSua.SDT ?? "";
            txtDiaChi.Text = nvSua.DiaChi ?? "";
            txtChucVu.Text = nvSua.ChucVu ?? "";
            txtTenDN.Text = nvSua.TenDangNhap;
            txtMatKhau.Text = nvSua.MatKhau;
            cboVaiTro.SelectedItem = nvSua.VaiTro;
            txtMa.Enabled = false;
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            try
            {
                var nv = new NhanVienDTO
                {
                    MaNV = txtMa.Text,
                    HoTen = txtHoTen.Text,
                    GioiTinh = cboGioiTinh.Text,
                    NgaySinh = dtpNgaySinh.Checked ? dtpNgaySinh.Value.Date : null,
                    SDT = txtSDT.Text,
                    DiaChi = txtDiaChi.Text,
                    ChucVu = txtChucVu.Text,
                    TenDangNhap = txtTenDN.Text,
                    MatKhau = txtMatKhau.Text,
                    VaiTro = cboVaiTro.Text
                };
                bool ok = nvSua == null ? bus.Them(nv) : bus.Sua(nv);
                if (ok)
                {
                    MessageBox.Show(nvSua == null ? "Thêm thành công!" : "Cập nhật thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}