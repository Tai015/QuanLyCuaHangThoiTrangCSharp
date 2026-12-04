using System;
using System.Collections;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using BUS;
using DTO;
using GUI.Forms.DanhMuc;

namespace GUI.UserControls
{
    public class UcBanHang : UserControl
    {
        private readonly HoaDonBUS bus = new HoaDonBUS();
        private readonly string maNV;
        private readonly ArrayList dsChiTiet = new ArrayList();
        private readonly CultureInfo vi = CultureInfo.GetCultureInfo("vi-VN");
        private readonly Color mauChinh = Color.FromArgb(111, 29, 55);

        private TextBox txtMaHD = null!;
        private TextBox txtMaKH = null!;
        private TextBox txtMaBT = null!;
        private NumericUpDown numSoLuong = null!;
        private NumericUpDown numDonGia = null!;
        private NumericUpDown numGiam = null!;
        private Label lblTon = null!;
        private Label lblTongTien = null!;
        private Label lblThanhTien = null!;
        private DataGridView dgv = null!;
        private int tonHienTai = 0;

        public UcBanHang(string maNV)
        {
            this.maNV = maNV;
            Dock = DockStyle.Fill;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            TaoGiaoDien();
        }

        private void TaoGiaoDien()
        {
            var khung = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Margin = Padding.Empty, Padding = Padding.Empty };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));  // Đầu hóa đơn
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));  // Chọn sản phẩm
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // Giỏ hàng
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));  // Giảm giá + Thanh toán

            // 1. Đầu hóa đơn
            var dauHD = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 5, RowCount = 2 };
            dauHD.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dauHD.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            dauHD.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dauHD.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            dauHD.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 46));

            txtMaHD = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 10, Text = "HD" + DateTime.Now.ToString("ddHHmmss") };
            var txtNV = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, Text = maNV, ReadOnly = true };
            txtMaKH = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, ReadOnly = true };
            var btnChonKH = new Button { Text = "...", Dock = DockStyle.Fill, Margin = new Padding(4, 5, 0, 5), Cursor = Cursors.Hand };
            btnChonKH.Click += (s, e) =>
            {
                using var frm = new FrmChonKhachHang();
                if (frm.ShowDialog(this) == DialogResult.OK)
                    txtMaKH.Text = FrmChonKhachHang.MaKHChon;
            };

            dauHD.Controls.Add(new Label { Text = "Mã HĐ:", AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(0, 0, 8, 0) }, 0, 0);
            dauHD.Controls.Add(txtMaHD, 1, 0);
            dauHD.Controls.Add(new Label { Text = "Khách hàng:", AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(12, 0, 8, 0) }, 2, 0);
            dauHD.Controls.Add(txtMaKH, 3, 0);
            dauHD.Controls.Add(btnChonKH, 4, 0);

            dauHD.Controls.Add(new Label { Text = "Nhân viên:", AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(0, 0, 8, 0) }, 0, 1);
            dauHD.Controls.Add(txtNV, 1, 1);
            dauHD.Controls.Add(new Label { Text = "Ngày lập:", AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(12, 0, 8, 0) }, 2, 1);
            dauHD.Controls.Add(new Label { Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm"), AutoSize = true, Anchor = AnchorStyles.Left }, 3, 1);
            khung.Controls.Add(dauHD, 0, 0);

            // 2. Chọn biến thể vào giỏ
            var themSP = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(249, 245, 247), Padding = new Padding(8) };
            txtMaBT = new TextBox { Width = 110, ReadOnly = true, Margin = new Padding(0, 6, 4, 0) };
            var btnChonBT = new Button { Text = "...", Width = 40, Height = 28, Margin = new Padding(0, 5, 8, 0), Cursor = Cursors.Hand };
            lblTon = new Label { Text = "Tồn: 0", AutoSize = true, Margin = new Padding(0, 9, 10, 0), ForeColor = Color.DimGray };
            numSoLuong = new NumericUpDown { Width = 70, Minimum = 1, Maximum = 100000, Value = 1, Margin = new Padding(0, 6, 10, 0) };
            numDonGia = new NumericUpDown { Width = 120, Maximum = 100000000, ThousandsSeparator = true, ReadOnly = true, Enabled = false, Margin = new Padding(0, 6, 10, 0) };
            var btnThem = TaoNut("Thêm giỏ", mauChinh, 120);
            var btnXoa = TaoNut("Xóa dòng", Color.Firebrick, 115);

            btnChonBT.Click += (s, e) =>
            {
                using var frm = new FrmChonBienThe();
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    txtMaBT.Text = FrmChonBienThe.MaBTChon;
                    numDonGia.Value = FrmChonBienThe.DonGiaBanChon;
                    tonHienTai = FrmChonBienThe.TonKhoChon;
                    lblTon.Text = $"Tồn: {tonHienTai}";
                }
            };
            btnThem.Click += BtnThem_Click;
            btnXoa.Click += BtnXoa_Click;

            themSP.Controls.AddRange(new Control[]
            {
                new Label { Text = "Mã BT:", AutoSize = true, Margin = new Padding(0, 9, 4, 0) }, txtMaBT, btnChonBT, lblTon,
                new Label { Text = "SL:", AutoSize = true, Margin = new Padding(0, 9, 4, 0) }, numSoLuong,
                new Label { Text = "Giá bán:", AutoSize = true, Margin = new Padding(0, 9, 4, 0) }, numDonGia,
                btnThem, btnXoa
            });
            khung.Controls.Add(themSP, 0, 1);

            // 3. Bảng giỏ hàng
            dgv = new DataGridView
            {
                Dock = DockStyle.Fill, AutoGenerateColumns = false, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle
            };
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã biến thể", FillWeight = 25 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Số lượng", FillWeight = 20 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Đơn giá bán", FillWeight = 27 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Thành tiền", FillWeight = 28 });
            khung.Controls.Add(dgv, 0, 2);

            // 4. Giảm giá + Thanh toán
            var cuoi = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(0, 10, 0, 0) };
            numGiam = new NumericUpDown { Width = 65, Minimum = 0, Maximum = 100, Value = 0, Margin = new Padding(0, 4, 18, 0) };
            numGiam.ValueChanged += (s, e) => CapNhatBang();

            lblTongTien = new Label { Text = "Tổng: 0 ₫", AutoSize = true, Margin = new Padding(0, 7, 18, 0), Font = new Font("Segoe UI", 10.5f, FontStyle.Bold) };
            lblThanhTien = new Label { Text = "Thanh toán: 0 ₫", AutoSize = true, Margin = new Padding(0, 6, 20, 0), Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = mauChinh };
            var btnLuu = TaoNut("Lưu && Thanh toán", mauChinh, 180);
            btnLuu.Click += BtnLuu_Click;

            cuoi.Controls.AddRange(new Control[]
            {
                new Label { Text = "Giảm (%):", AutoSize = true, Margin = new Padding(0, 7, 6, 0) }, numGiam,
                lblTongTien, lblThanhTien, btnLuu
            });
            khung.Controls.Add(cuoi, 0, 3);

            Controls.Add(khung);
        }

        private Button TaoNut(string text, Color mau, int width)
        {
            var btn = new Button { Text = text, Width = width, Height = 32, BackColor = mau, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaBT.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần bán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int sl = (int)numSoLuong.Value;
            if (sl > tonHienTai)
            {
                MessageBox.Show($"Số lượng bán ({sl}) vượt quá tồn kho hiện tại ({tonHienTai})!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            foreach (CTHDDTO item in dsChiTiet)
            {
                if (item.MaBT == txtMaBT.Text)
                {
                    MessageBox.Show("Biến thể này đã có trong giỏ hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            decimal gia = numDonGia.Value;
            dsChiTiet.Add(new CTHDDTO { MaBT = txtMaBT.Text, SoLuong = sl, DonGia = gia, ThanhTien = sl * gia });
            CapNhatBang();
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            dsChiTiet.RemoveAt(dgv.CurrentRow.Index);
            CapNhatBang();
        }

        private void CapNhatBang()
        {
            dgv.Rows.Clear();
            decimal tong = 0;
            foreach (CTHDDTO ct in dsChiTiet)
            {
                dgv.Rows.Add(ct.MaBT, ct.SoLuong, ct.DonGia.ToString("N0", vi), ct.ThanhTien.ToString("N0", vi));
                tong += ct.ThanhTien;
            }
            int giam = (int)numGiam.Value;
            decimal thanhTien = tong - (tong * giam / 100m);
            lblTongTien.Text = $"Tổng: {tong.ToString("N0", vi)} ₫";
            lblThanhTien.Text = $"Thanh toán: {thanhTien.ToString("N0", vi)} ₫";
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            try
            {
                var hd = new HoaDonDTO
                {
                    MaHD = txtMaHD.Text,
                    NgayLap = DateTime.Now,
                    MaNV = maNV,
                    MaKH = txtMaKH.Text,
                    PhanTramGiam = (int)numGiam.Value
                };
                if (bus.ThemHoaDon(hd, dsChiTiet))
                {
                    MessageBox.Show("Thanh toán thành công và đã trừ tồn kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dsChiTiet.Clear();
                    txtMaHD.Text = "HD" + DateTime.Now.ToString("ddHHmmss");
                    txtMaKH.Clear();
                    txtMaBT.Clear();
                    lblTon.Text = "Tồn: 0";
                    numGiam.Value = 0;
                    CapNhatBang();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}