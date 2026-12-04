using System;
using System.Collections;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI.Forms.DanhMuc
{
    public class FrmChonBienThe : Form
    {
        public static string MaBTChon { get; private set; } = string.Empty;
        public static string MoTaChon { get; private set; } = string.Empty;
        public static decimal DonGiaNhapChon { get; private set; }
        public static decimal DonGiaBanChon { get; private set; }
        public static int TonKhoChon { get; private set; }

        private readonly BienTheSanPhamBUS bus = new BienTheSanPhamBUS();
        private readonly CultureInfo vi = CultureInfo.GetCultureInfo("vi-VN");
        private readonly Color mauChinh = Color.FromArgb(111, 29, 55);
        private TextBox txtTim = null!;
        private DataGridView dgv = null!;

        public FrmChonBienThe()
        {
            MaBTChon = string.Empty;
            MoTaChon = string.Empty;
            DonGiaNhapChon = 0;
            DonGiaBanChon = 0;
            TonKhoChon = 0;

            Text = "Chọn biến thể sản phẩm";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(700, 420);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            TaoGiaoDien();
            TaiDanhSach(bus.LayDanhSach());
        }

        private void TaoGiaoDien()
        {
            var khung = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(14) };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

            txtTim = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Tìm mã BT, mã SP, size, màu..." };
            txtTim.TextChanged += (s, e) => TaiDanhSach(bus.TimKiem(txtTim.Text));
            khung.Controls.Add(txtTim, 0, 0);

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill, AutoGenerateColumns = false, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle
            };
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã BT", FillWeight = 15 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã SP", FillWeight = 15 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Size", FillWeight = 10 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Màu sắc", FillWeight = 20 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Giá nhập", FillWeight = 15 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Giá bán", FillWeight = 15 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tồn", FillWeight = 10 });
            dgv.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) ChonVaDong(); };
            khung.Controls.Add(dgv, 0, 1);

            var thanhNut = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 8, 0, 0) };
            var btnChon = new Button { Text = "Chọn", Width = 90, Height = 32, BackColor = mauChinh, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnChon.FlatAppearance.BorderSize = 0;
            btnChon.Click += (s, e) => ChonVaDong();

            var btnHuy = new Button { Text = "Hủy", Width = 90, Height = 32, BackColor = Color.DimGray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Margin = new Padding(0, 0, 8, 0) };
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.Click += (s, e) => Close();

            thanhNut.Controls.Add(btnChon);
            thanhNut.Controls.Add(btnHuy);
            khung.Controls.Add(thanhNut, 0, 2);

            Controls.Add(khung);
        }

        private void TaiDanhSach(ArrayList ds)
        {
            dgv.Rows.Clear();
            foreach (BienTheSanPhamDTO bt in ds)
                dgv.Rows.Add(bt.MaBT, bt.MaSP, bt.Size, bt.MauSac, bt.DonGiaNhap.ToString("N0", vi), bt.DonGiaBan.ToString("N0", vi), bt.SoLuongTon);
        }

        private void ChonVaDong()
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một biến thể!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string ma = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
            foreach (BienTheSanPhamDTO bt in bus.LayDanhSach())
            {
                if (bt.MaBT == ma)
                {
                    MaBTChon = bt.MaBT;
                    MoTaChon = $"{bt.MaSP} - {bt.Size} - {bt.MauSac}";
                    DonGiaNhapChon = bt.DonGiaNhap;
                    DonGiaBanChon = bt.DonGiaBan;
                    TonKhoChon = bt.SoLuongTon;
                    break;
                }
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}