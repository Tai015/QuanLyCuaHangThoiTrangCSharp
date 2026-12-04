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
    public class UcBienTheSanPham : UserControl
    {
        private readonly BienTheSanPhamBUS bus = new BienTheSanPhamBUS();
        private readonly CultureInfo vi = CultureInfo.GetCultureInfo("vi-VN");
        private readonly Color mauChinh = Color.FromArgb(111, 29, 55);

        private TextBox txtTim = null!;
        private ComboBox cboNoi = null!;
        private ComboBox cboTruong = null!;
        private ComboBox cboPhepToan = null!;
        private NumericUpDown numGiaTri = null!;
        private CheckBox chkNot = null!;
        private DataGridView dgv = null!;

        public UcBienTheSanPham()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            TaoGiaoDien();
            Load += (s, e) => TaiDanhSach(bus.LayDanhSach());
        }

        private void TaoGiaoDien()
        {
            var khung = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
                Margin = Padding.Empty, Padding = Padding.Empty
            };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));  // Thanh CRUD + Tìm nhanh
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));  // Thanh Tìm nâng cao
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // Bảng

            // 1. Thanh nút CRUD + Tìm nhanh
            var thanhNut = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(0, 6, 0, 6) };
            var btnThem = TaoNut("Thêm", mauChinh);
            var btnSua = TaoNut("Sửa", Color.FromArgb(40, 116, 166));
            var btnXoa = TaoNut("Xóa", Color.Firebrick);
            var btnLamMoi = TaoNut("Làm mới", Color.DimGray);
            txtTim = new TextBox { Width = 220, PlaceholderText = "Tìm mã BT, mã SP, size, màu...", Margin = new Padding(16, 4, 6, 0) };
            var btnTim = TaoNut("Tìm", mauChinh);

            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => LamMoi();
            btnTim.Click += (s, e) => TaiDanhSach(bus.TimKiem(txtTim.Text));
            txtTim.TextChanged += (s, e) => TaiDanhSach(bus.TimKiem(txtTim.Text));

            thanhNut.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa, btnLamMoi, txtTim, btnTim });
            khung.Controls.Add(thanhNut, 0, 0);

            // 2. Thanh Tìm kiếm nâng cao (AND / OR / NOT / >, >=, <, <=, =, <>)
            var thanhNangCao = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(0, 8, 0, 8), BackColor = Color.FromArgb(249, 245, 247) };
            cboNoi = new ComboBox { Width = 75, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(6, 4, 6, 0) };
            cboNoi.Items.AddRange(new object[] { "AND", "OR" });
            cboNoi.SelectedIndex = 0;

            cboTruong = new ComboBox { Width = 110, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 4, 6, 0) };
            cboTruong.Items.AddRange(new object[] { "Giá bán", "Giá nhập", "Tồn kho" });
            cboTruong.SelectedIndex = 0;

            cboPhepToan = new ComboBox { Width = 65, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 4, 6, 0) };
            cboPhepToan.Items.AddRange(new object[] { ">=", ">", "<=", "<", "=", "<>" });
            cboPhepToan.SelectedIndex = 0;

            numGiaTri = new NumericUpDown { Width = 130, Maximum = 100000000, ThousandsSeparator = true, Margin = new Padding(0, 4, 8, 0) };
            chkNot = new CheckBox { Text = "NOT (Phủ định)", AutoSize = true, Margin = new Padding(0, 7, 10, 0) };
            var btnLocNangCao = TaoNut("Lọc nâng cao", mauChinh, 145);
            btnLocNangCao.Click += (s, e) => TaiDanhSach(bus.TimNangCao(
                txtTim.Text,
                cboNoi.Text,
                cboTruong.Text,
                cboPhepToan.Text,
                numGiaTri.Value,
                chkNot.Checked));

            thanhNangCao.Controls.AddRange(new Control[]
            {
                new Label { Text = "Nâng cao:", AutoSize = true, Margin = new Padding(6, 7, 4, 0), ForeColor = mauChinh, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) },
                cboNoi, cboTruong, cboPhepToan, numGiaTri, chkNot, btnLocNangCao
            });
            khung.Controls.Add(thanhNangCao, 0, 1);

            // 3. Bảng biến thể
            dgv = new DataGridView
            {
                Dock = DockStyle.Fill, AutoGenerateColumns = false, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle
            };
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã BT", FillWeight = 12 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã SP", FillWeight = 12 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Size", FillWeight = 10 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Màu sắc", FillWeight = 18 });
            dgv.Columns.Add(ThemCotSo("Giá nhập", 17));
            dgv.Columns.Add(ThemCotSo("Giá bán", 17));
            dgv.Columns.Add(ThemCotSo("Tồn kho", 14));
            dgv.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) BtnSua_Click(s, e); };
            khung.Controls.Add(dgv, 0, 2);

            Controls.Add(khung);
        }

        private DataGridViewTextBoxColumn ThemCotSo(string tieuDe, float tiLe)
        {
            var cot = new DataGridViewTextBoxColumn { HeaderText = tieuDe, FillWeight = tiLe };
            cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            return cot;
        }

        private Button TaoNut(string text, Color mau, int width = 95)
        {
            var btn = new Button
            {
                Text = text, Width = width, Height = 32,
                BackColor = mau, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand, Margin = new Padding(0, 0, 8, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void TaiDanhSach(ArrayList ds)
        {
            dgv.Rows.Clear();
            foreach (BienTheSanPhamDTO bt in ds)
            {
                dgv.Rows.Add(
                    bt.MaBT,
                    bt.MaSP,
                    bt.Size,
                    bt.MauSac,
                    bt.DonGiaNhap.ToString("N0", vi),
                    bt.DonGiaBan.ToString("N0", vi),
                    bt.SoLuongTon.ToString("N0", vi)
                );
            }
        }

        private void LamMoi()
        {
            txtTim.Clear();
            cboNoi.SelectedIndex = 0;
            cboTruong.SelectedIndex = 0;
            cboPhepToan.SelectedIndex = 0;
            numGiaTri.Value = 0;
            chkNot.Checked = false;
            TaiDanhSach(bus.LayDanhSach());
        }

        private BienTheSanPhamDTO? LayDongDangChon()
        {
            if (dgv.CurrentRow == null) return null;
            string ma = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
            foreach (BienTheSanPhamDTO bt in bus.LayDanhSach())
            {
                if (bt.MaBT == ma) return bt;
            }
            return null;
        }

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            using var frm = new FrmBienTheSanPham(bus);
            if (frm.ShowDialog(this) == DialogResult.OK)
                TaiDanhSach(bus.TimKiem(txtTim.Text));
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            BienTheSanPhamDTO? chon = LayDongDangChon();
            if (chon == null)
            {
                MessageBox.Show("Vui lòng chọn biến thể cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var frm = new FrmBienTheSanPham(bus, chon);
            if (frm.ShowDialog(this) == DialogResult.OK)
                TaiDanhSach(bus.TimKiem(txtTim.Text));
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            try
            {
                BienTheSanPhamDTO? chon = LayDongDangChon();
                if (chon == null)
                {
                    MessageBox.Show("Vui lòng chọn biến thể cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show($"Bạn muốn xóa biến thể '{chon.MaBT}'?", "Xác nhận", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                if (bus.Xoa(chon.MaBT))
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSach(bus.TimKiem(txtTim.Text));
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}