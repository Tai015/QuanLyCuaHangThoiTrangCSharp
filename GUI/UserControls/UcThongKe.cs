using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using BUS;

namespace GUI.UserControls
{
    public class UcThongKe : UserControl
    {
        private readonly ThongKeBUS bus = new ThongKeBUS();
        private readonly CultureInfo vi = CultureInfo.GetCultureInfo("vi-VN");
        private readonly Color mauChinh = Color.FromArgb(111, 29, 55);

        private ComboBox cboKieuLoc = null!;
        private ComboBox cboDoiTuong = null!;
        private DateTimePicker dtpTu = null!;
        private DateTimePicker dtpDen = null!;
        private NumericUpDown numKy = null!; // Tháng (1-12) hoặc Quý (1-4)
        private NumericUpDown numNam = null!;
        private Label lblKy = null!;
        private Label lblNam = null!;
        private Label lblTongThu = null!;
        private Label lblTongChi = null!;
        private Label lblLoiNhuan = null!;
        private Label lblTieuDeBang = null!;
        private DataGridView dgv = null!;

        public UcThongKe()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            TaoGiaoDien();
            Load += (s, e) => TaiThongKe();
        }

        private void TaoGiaoDien()
        {
            var khung = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Margin = Padding.Empty, Padding = Padding.Empty };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));   // Thanh lọc
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));  // 3 ô Thu / Chi / Lợi nhuận
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // Bảng chi tiết

            // 1. Thanh lọc
            var boLoc = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(0, 8, 0, 8) };

            cboKieuLoc = new ComboBox { Width = 130, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 4, 8, 0) };
            cboKieuLoc.Items.AddRange(new object[] { "Khoảng ngày", "Theo tháng", "Theo quý", "Theo năm" });
            cboKieuLoc.SelectedIndex = 0;
            cboKieuLoc.SelectedIndexChanged += (s, e) => CapNhatDieuKhienLoc();

            dtpTu = new DateTimePicker { Width = 125, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), Margin = new Padding(0, 4, 6, 0) };
            dtpDen = new DateTimePicker { Width = 125, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Value = DateTime.Today, Margin = new Padding(0, 4, 10, 0) };

            lblKy = new Label { Text = "Tháng:", AutoSize = true, Margin = new Padding(0, 8, 4, 0), Visible = false };
            numKy = new NumericUpDown { Width = 55, Minimum = 1, Maximum = 12, Value = DateTime.Today.Month, Margin = new Padding(0, 4, 8, 0), Visible = false };

            lblNam = new Label { Text = "Năm:", AutoSize = true, Margin = new Padding(0, 8, 4, 0), Visible = false };
            numNam = new NumericUpDown { Width = 75, Minimum = 2000, Maximum = 2100, Value = DateTime.Today.Year, Margin = new Padding(0, 4, 10, 0), Visible = false };

            cboDoiTuong = new ComboBox { Width = 155, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 4, 10, 0) };
            cboDoiTuong.Items.AddRange(new object[] { "Theo nhân viên", "Theo khách hàng", "Theo sản phẩm" });
            cboDoiTuong.SelectedIndex = 0;
            cboDoiTuong.SelectedIndexChanged += (s, e) => TaiThongKe();

            var btnXem = new Button { Text = "Thống kê", Width = 105, Height = 32, BackColor = mauChinh, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnXem.FlatAppearance.BorderSize = 0;
            btnXem.Click += (s, e) => TaiThongKe();

            boLoc.Controls.AddRange(new Control[] { cboKieuLoc, dtpTu, dtpDen, lblKy, numKy, lblNam, numNam, cboDoiTuong, btnXem });
            khung.Controls.Add(boLoc, 0, 0);

            // 2. 3 thẻ Thu - Chi - Lợi nhuận
            var cacThe = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
            cacThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            cacThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            cacThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));
            cacThe.Controls.Add(TaoThe("Tổng thu (Bán hàng)", mauChinh, out lblTongThu), 0, 0);
            cacThe.Controls.Add(TaoThe("Tổng chi (Nhập hàng)", Color.FromArgb(40, 116, 166), out lblTongChi), 1, 0);
            cacThe.Controls.Add(TaoThe("Lợi nhuận (Thu - Chi)", Color.SeaGreen, out lblLoiNhuan), 2, 0);
            khung.Controls.Add(cacThe, 0, 1);

            // 3. Bảng thống kê
            var pnlBang = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 4, 0, 0) };
            lblTieuDeBang = new Label
            {
                Text = "Bảng tổng hợp 4 quý",
                Dock = DockStyle.Top, Height = 28,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = mauChinh,
                TextAlign = ContentAlignment.MiddleLeft
            };
            dgv = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle
            };
            pnlBang.Controls.Add(dgv);
            pnlBang.Controls.Add(lblTieuDeBang);
            khung.Controls.Add(pnlBang, 0, 2);

            Controls.Add(khung);
        }

        private Panel TaoThe(string tieuDe, Color mau, out Label lblGiaTri)
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 4, 8, 8), Padding = new Padding(12, 8, 12, 8) };
            var lblTen = new Label { Text = tieuDe, Dock = DockStyle.Top, Height = 22, ForeColor = Color.DimGray, Font = new Font("Segoe UI", 9.5f) };
            lblGiaTri = new Label { Text = "0 ₫", Dock = DockStyle.Fill, ForeColor = mau, Font = new Font("Segoe UI", 16, FontStyle.Bold), TextAlign = ContentAlignment.TopLeft, Padding = new Padding(0, 4, 0, 0) };
            p.Controls.Add(lblGiaTri);
            p.Controls.Add(lblTen);
            return p;
        }

        private void CapNhatDieuKhienLoc()
        {
            string kieu = cboKieuLoc.Text;
            bool theoNgay = kieu == "Khoảng ngày";
            dtpTu.Visible = theoNgay;
            dtpDen.Visible = theoNgay;

            bool theoThang = kieu == "Theo tháng";
            bool theoQuy = kieu == "Theo quý";
            lblKy.Visible = theoThang || theoQuy;
            numKy.Visible = theoThang || theoQuy;
            lblNam.Visible = !theoNgay;
            numNam.Visible = !theoNgay;

            if (theoThang)
            {
                lblKy.Text = "Tháng:";
                numKy.Maximum = 12;
            }
            else if (theoQuy)
            {
                lblKy.Text = "Quý:";
                numKy.Maximum = 4;
                if (numKy.Value > 4) numKy.Value = 1;
            }
        }

        private void LayKhoangNgay(out DateTime tu, out DateTime den)
        {
            int nam = (int)numNam.Value;
            int ky = (int)numKy.Value;
            switch (cboKieuLoc.Text)
            {
                case "Theo tháng":
                    tu = new DateTime(nam, ky, 1);
                    den = tu.AddMonths(1).AddDays(-1);
                    break;
                case "Theo quý":
                    int thangDau = (ky - 1) * 3 + 1;
                    tu = new DateTime(nam, thangDau, 1);
                    den = tu.AddMonths(3).AddDays(-1);
                    break;
                case "Theo năm":
                    tu = new DateTime(nam, 1, 1);
                    den = new DateTime(nam, 12, 31);
                    break;
                default:
                    tu = dtpTu.Value;
                    den = dtpDen.Value;
                    break;
            }
        }

        private void TaiThongKe()
        {
            try
            {
                LayKhoangNgay(out DateTime tu, out DateTime den);

                lblTongThu.Text = bus.TinhDoanhThu(tu, den).ToString("N0", vi) + " ₫";
                lblTongChi.Text = bus.TinhTongChi(tu, den).ToString("N0", vi) + " ₫";
                lblLoiNhuan.Text = bus.TinhLoiNhuan(tu, den).ToString("N0", vi) + " ₫";

                int namQuy = cboKieuLoc.Text == "Khoảng ngày" ? dtpDen.Value.Year : (int)numNam.Value;
                lblTieuDeBang.Text = $"Bảng tổng hợp 4 quý năm {namQuy} ({cboDoiTuong.Text} — tiền sau giảm giá)";
                DataTable dt = cboDoiTuong.SelectedIndex switch
                {
                    1 => bus.ThongKeQuyTheoKhachHang(namQuy),
                    2 => bus.ThongKeQuyTheoSanPham(namQuy),
                    _ => bus.ThongKeQuyTheoNhanVien(namQuy)
                };

                dgv.DataSource = dt;
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    if (col.ValueType == typeof(decimal) || col.ValueType == typeof(int))
                    {
                        col.DefaultCellStyle.Format = "N0";
                        col.DefaultCellStyle.FormatProvider = vi;
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }
                // Tô đậm dòng TC cuối bảng
                if (dgv.Rows.Count > 0)
                    dgv.Rows[dgv.Rows.Count - 1].DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}