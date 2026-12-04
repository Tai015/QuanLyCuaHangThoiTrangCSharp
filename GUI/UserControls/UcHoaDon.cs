using System;
using System.Collections;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Drawing.Printing;
using BUS;
using DTO;

namespace GUI.UserControls
{
    public class UcHoaDon : UserControl
    {
        private readonly HoaDonBUS bus = new HoaDonBUS();
        private readonly CultureInfo vi = CultureInfo.GetCultureInfo("vi-VN");
        private readonly Color mauChinh = Color.FromArgb(111, 29, 55);

        private TextBox txtTim = null!;
        private DataGridView dgv = null!;
        private ListView lvChiTiet = null!;
        private Label lblSub = null!;

        public UcHoaDon()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            TaoGiaoDien();
            Load += (s, e) => TaiDanhSach(bus.LayDanhSach());
        }

        private void TaoGiaoDien()
        {
            var khung = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Margin = Padding.Empty, Padding = Padding.Empty };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 67)); // Main 2/3
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 33)); // Sub  1/3

            var thanhNut = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(0, 6, 0, 6) };
            var btnLamMoi = TaoNut("Làm mới", Color.DimGray, 95);
            txtTim = new TextBox { Width = 260, PlaceholderText = "Tìm mã HĐ, mã NV, mã KH...", Margin = new Padding(0, 4, 6, 0) };
            var btnTim = TaoNut("Tìm", mauChinh, 90);

            btnLamMoi.Click += (s, e) => { txtTim.Clear(); TaiDanhSach(bus.LayDanhSach()); };
            btnTim.Click += (s, e) => TaiDanhSach(bus.TimKiem(txtTim.Text));
            txtTim.TextChanged += (s, e) => TaiDanhSach(bus.TimKiem(txtTim.Text));

            var btnInPDF = TaoNut("In PDF", Color.FromArgb(40, 116, 166), 100);
btnInPDF.Click += BtnInPDF_Click;
thanhNut.Controls.AddRange(new Control[] { btnLamMoi, btnInPDF, txtTim, btnTim });
            khung.Controls.Add(thanhNut, 0, 0);

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill, AutoGenerateColumns = false, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle
            };
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã HĐ", FillWeight = 13 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ngày lập", FillWeight = 20 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã NV", FillWeight = 12 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã KH", FillWeight = 12 });
            dgv.Columns.Add(ThemCotSo("Tổng tiền (₫)", 16));
            dgv.Columns.Add(ThemCotSo("Giảm (%)", 10));
            dgv.Columns.Add(ThemCotSo("Thành tiền (₫)", 17));
            dgv.SelectionChanged += (s, e) => HienChiTiet();
            khung.Controls.Add(dgv, 0, 1);

            var pnlSub = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
            lblSub = new Label { Text = "Chi tiết hóa đơn:", Dock = DockStyle.Top, Height = 26, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = mauChinh };
            lvChiTiet = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, GridLines = true };
            lvChiTiet.Columns.Add("Mã biến thể", 150);
            lvChiTiet.Columns.Add("Số lượng", 110, HorizontalAlignment.Right);
            lvChiTiet.Columns.Add("Đơn giá", 160, HorizontalAlignment.Right);
            lvChiTiet.Columns.Add("Thành tiền", 180, HorizontalAlignment.Right);
            pnlSub.Controls.Add(lvChiTiet);
            pnlSub.Controls.Add(lblSub);
            khung.Controls.Add(pnlSub, 0, 2);

            Controls.Add(khung);
        }

        private DataGridViewTextBoxColumn ThemCotSo(string tieuDe, float tiLe)
        {
            var cot = new DataGridViewTextBoxColumn { HeaderText = tieuDe, FillWeight = tiLe };
            cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            return cot;
        }

        private Button TaoNut(string text, Color mau, int width)
        {
            var btn = new Button { Text = text, Width = width, Height = 32, BackColor = mau, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Margin = new Padding(0, 0, 8, 0) };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void TaiDanhSach(ArrayList ds)
        {
            dgv.Rows.Clear();
            foreach (HoaDonDTO hd in ds)
                dgv.Rows.Add(hd.MaHD, hd.NgayLap.ToString("dd/MM/yyyy HH:mm"), hd.MaNV, hd.MaKH,
                    hd.TongTien.ToString("N0", vi), hd.PhanTramGiam, hd.ThanhTien.ToString("N0", vi));
            HienChiTiet();
        }

        private void HienChiTiet()
        {
            lvChiTiet.Items.Clear();
            if (dgv.CurrentRow == null) return;
            string maHD = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
            lblSub.Text = $"Chi tiết hóa đơn: {maHD}";
            foreach (CTHDDTO ct in bus.LayChiTiet(maHD))
            {
                var item = new ListViewItem(ct.MaBT);
                item.SubItems.Add(ct.SoLuong.ToString("N0", vi));
                item.SubItems.Add(ct.DonGia.ToString("N0", vi));
                item.SubItems.Add(ct.ThanhTien.ToString("N0", vi));
                lvChiTiet.Items.Add(item);
            }
        }
        private void BtnInPDF_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHD = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
            string ngayLap = dgv.CurrentRow.Cells[1].Value?.ToString() ?? "";
            string maNV = dgv.CurrentRow.Cells[2].Value?.ToString() ?? "";
            string maKH = dgv.CurrentRow.Cells[3].Value?.ToString() ?? "";
            string tongTien = dgv.CurrentRow.Cells[4].Value?.ToString() ?? "0";
            string giam = dgv.CurrentRow.Cells[5].Value?.ToString() ?? "0";
            string thanhTien = dgv.CurrentRow.Cells[6].Value?.ToString() ?? "0";
            ArrayList dsCT = bus.LayChiTiet(maHD);

            using var sfd = new SaveFileDialog
            {
                Filter = "PDF (*.pdf)|*.pdf",
                FileName = $"HoaDon_{maHD}.pdf"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            var doc = new PrintDocument();
            doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
            doc.PrinterSettings.PrintToFile = true;
            doc.PrinterSettings.PrintFileName = sfd.FileName;

            var tsBUS = new ThamSoBUS();
            string tenCuaHang = tsBUS.LayGiaTri("TenCuaHang", "TaiFashion").ToUpper();
            string diaChiCH = tsBUS.LayGiaTri("DiaChiCuaHang", "");
            string sdtCH = tsBUS.LayGiaTri("SoDienThoai", "");

            int chiSo = 0;
            bool daVeDauPhieu = false;

            doc.PrintPage += (s, ev) =>
            {
                Graphics g = ev.Graphics!;
                using var fTieuDe = new Font("Segoe UI", 18, FontStyle.Bold);
                using var fDam = new Font("Segoe UI", 11, FontStyle.Bold);
                using var fThuong = new Font("Segoe UI", 10);

                float y = 50;
                float gioiHanDuoi = ev.MarginBounds.Bottom;

                if (!daVeDauPhieu)
                {
                    g.DrawString($"{tenCuaHang} - HÓA ĐƠN BÁN HÀNG", fTieuDe, Brushes.Maroon, 60, y); y += 36;
                    if (!string.IsNullOrEmpty(diaChiCH) || !string.IsNullOrEmpty(sdtCH))
                    {
                        g.DrawString($"Địa chỉ: {diaChiCH}   |   SĐT: {sdtCH}", fThuong, Brushes.DimGray, 60, y);
                        y += 26;
                    }
                    y += 8;
                    g.DrawString($"Mã hóa đơn: {maHD}", fDam, Brushes.Black, 60, y);
                    g.DrawString($"Ngày lập: {ngayLap}", fThuong, Brushes.Black, 360, y); y += 26;
                    g.DrawString($"Nhân viên: {maNV}", fThuong, Brushes.Black, 60, y);
                    g.DrawString($"Khách hàng: {maKH}", fThuong, Brushes.Black, 360, y); y += 36;
                    daVeDauPhieu = true;
                }

                g.DrawLine(Pens.Gray, 60, y, 740, y); y += 10;
                g.DrawString("Mã BT", fDam, Brushes.Black, 60, y);
                g.DrawString("SL", fDam, Brushes.Black, 260, y);
                g.DrawString("Đơn giá", fDam, Brushes.Black, 380, y);
                g.DrawString("Thành tiền", fDam, Brushes.Black, 560, y); y += 28;
                g.DrawLine(Pens.Gray, 60, y, 740, y); y += 10;

                while (chiSo < dsCT.Count)
                {
                    if (y + 24 > gioiHanDuoi)
                    {
                        ev.HasMorePages = true;
                        return;
                    }

                    CTHDDTO ct = (CTHDDTO)dsCT[chiSo]!;
                    g.DrawString(ct.MaBT, fThuong, Brushes.Black, 60, y);
                    g.DrawString(ct.SoLuong.ToString("N0", vi), fThuong, Brushes.Black, 260, y);
                    g.DrawString(ct.DonGia.ToString("N0", vi), fThuong, Brushes.Black, 380, y);
                    g.DrawString(ct.ThanhTien.ToString("N0", vi), fThuong, Brushes.Black, 560, y);
                    y += 24;
                    chiSo++;
                }

                if (y + 90 > gioiHanDuoi)
                {
                    ev.HasMorePages = true;
                    return;
                }

                y += 12;
                g.DrawLine(Pens.Gray, 60, y, 740, y); y += 14;
                g.DrawString($"Tổng tiền: {tongTien} ₫", fThuong, Brushes.Black, 480, y); y += 24;
                g.DrawString($"Giảm giá: {giam}%", fThuong, Brushes.Black, 480, y); y += 26;
                g.DrawString($"THANH TOÁN: {thanhTien} ₫", fDam, Brushes.Maroon, 480, y);
                ev.HasMorePages = false;
            };

            doc.Print();
            MessageBox.Show("Xuất PDF hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}