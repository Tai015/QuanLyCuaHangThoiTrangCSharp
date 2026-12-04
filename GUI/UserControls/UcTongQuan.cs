using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using BUS;

namespace GUI.UserControls
{
    public class UcTongQuan : UserControl
    {
        private readonly ThongKeBUS thongKeBUS = new ThongKeBUS();
        private readonly HoaDonBUS hoaDonBUS = new HoaDonBUS();
        private readonly CultureInfo vi = CultureInfo.GetCultureInfo("vi-VN");
        private readonly Color mauChinh = Color.FromArgb(111, 29, 55);

        private DateTimePicker dtpTuNgay = null!;
        private DateTimePicker dtpDenNgay = null!;
        private Button btnTai = null!;
        private Label lblDoanhThu = null!;
        private Label lblSoHoaDon = null!;
        private Label lblSoSanPham = null!;
        private Label lblTongTon = null!;
        private Label lblTrangThai = null!;
        private DataGridView dgvHoaDon = null!;

        public UcTongQuan()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            TaoGiaoDien();
            Load += (s, e) => TaiDuLieu();
        }

        private void TaoGiaoDien()
        {
            var khung = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5,
                Margin = Padding.Empty, Padding = Padding.Empty
            };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 205));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));

            // 1. Thanh lọc ngày
            var boLoc = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 5, RowCount = 1 };
            boLoc.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize, 80));
            boLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            boLoc.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize, 90));
            boLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            boLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 135));

            dtpTuNgay = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy",
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
            };
            dtpDenNgay = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy",
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Value = DateTime.Today
            };
            btnTai = new Button
            {
                Text = "Tải dữ liệu", Dock = DockStyle.Fill, Margin = new Padding(6, 6, 0, 6),
                BackColor = mauChinh, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnTai.FlatAppearance.BorderSize = 0;
            btnTai.Click += (s, e) => TaiDuLieu();

            boLoc.Controls.Add(new Label { Text = "Từ ngày", AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(0, 0, 8, 0) }, 0, 0);
            boLoc.Controls.Add(dtpTuNgay, 1, 0);
            boLoc.Controls.Add(new Label { Text = "Đến ngày", AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(8, 0, 8, 0) }, 2, 0);
            boLoc.Controls.Add(dtpDenNgay, 3, 0);
            boLoc.Controls.Add(btnTai, 4, 0);
            khung.Controls.Add(boLoc, 0, 0);

            // 2. 4 ô KPI
            var cacThe = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
            cacThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            cacThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            cacThe.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            cacThe.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            cacThe.Controls.Add(TaoThe("Doanh thu", out lblDoanhThu), 0, 0);
            cacThe.Controls.Add(TaoThe("Hóa đơn bán", out lblSoHoaDon), 1, 0);
            cacThe.Controls.Add(TaoThe("Sản phẩm", out lblSoSanPham), 0, 1);
            cacThe.Controls.Add(TaoThe("Tồn kho", out lblTongTon), 1, 1);
            khung.Controls.Add(cacThe, 0, 1);

            // 3. Tiêu đề bảng
            khung.Controls.Add(new Label
            {
                Text = "10 hóa đơn gần nhất trong khoảng ngày",
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = mauChinh
            }, 0, 2);

            // 4. Bảng hóa đơn
            dgvHoaDon = new DataGridView
            {
                Dock = DockStyle.Fill, AutoGenerateColumns = false, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle
            };
            dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaHD", HeaderText = "Mã HĐ", FillWeight = 14 });
            var cotNgay = new DataGridViewTextBoxColumn { DataPropertyName = "NgayLap", HeaderText = "Ngày lập", FillWeight = 22 };
            cotNgay.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvHoaDon.Columns.Add(cotNgay);
            dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenNhanVien", HeaderText = "Nhân viên", FillWeight = 22 });
            dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenKhachHang", HeaderText = "Khách hàng", FillWeight = 22 });
            var cotTien = new DataGridViewTextBoxColumn { DataPropertyName = "ThanhTien", HeaderText = "Thành tiền (₫)", FillWeight = 20 };
            cotTien.DefaultCellStyle.Format = "N0";
            cotTien.DefaultCellStyle.FormatProvider = vi;
            cotTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvHoaDon.Columns.Add(cotTien);
            khung.Controls.Add(dgvHoaDon, 0, 3);

            // 5. Trạng thái
            lblTrangThai = new Label
            {
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 8.5f), ForeColor = Color.DimGray
            };
            khung.Controls.Add(lblTrangThai, 0, 4);

            Controls.Add(khung);
        }

        private Panel TaoThe(string tieuDe, out Label lblGiaTri)
        {
            var p = new Panel
            {
                Dock = DockStyle.Fill, BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 4, 8, 4), Padding = new Padding(10)
            };
            var lblTen = new Label { Text = tieuDe, Dock = DockStyle.Top, Height = 20, ForeColor = Color.DimGray, Font = new Font("Segoe UI", 9) };
            lblGiaTri = new Label { Text = "—", Dock = DockStyle.Fill, ForeColor = mauChinh, Font = new Font("Segoe UI", 18, FontStyle.Bold), TextAlign = ContentAlignment.TopLeft };
            p.Controls.Add(lblGiaTri);
            p.Controls.Add(lblTen);
            return p;
        }

        private void TaiDuLieu()
        {
            try
            {
                DateTime tu = dtpTuNgay.Value;
                DateTime den = dtpDenNgay.Value;

                lblDoanhThu.Text = thongKeBUS.TinhDoanhThu(tu, den).ToString("N0", vi) + " ₫";
                lblSoHoaDon.Text = thongKeBUS.DemSoHoaDon(tu, den).ToString("N0", vi);
                lblSoSanPham.Text = thongKeBUS.DemSoSanPham().ToString("N0", vi);
                lblTongTon.Text = thongKeBUS.TinhTongTonKho().ToString("N0", vi);

                DataTable dt = hoaDonBUS.LayHoaDonGanDay(tu, den);
                dgvHoaDon.DataSource = dt;
                lblTrangThai.ForeColor = Color.DimGray;
                lblTrangThai.Text = $"Đã tải {dt.Rows.Count} hóa đơn gần nhất.";
            }
            catch (Exception ex)
            {
                lblTrangThai.ForeColor = Color.Firebrick;
                lblTrangThai.Text = ex.Message;
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}