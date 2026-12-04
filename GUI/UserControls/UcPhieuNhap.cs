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
    public class UcPhieuNhap : UserControl
    {
        private readonly PhieuNhapBUS bus = new PhieuNhapBUS();
        private readonly string maNV;
        private readonly CultureInfo vi = CultureInfo.GetCultureInfo("vi-VN");
        private readonly Color mauChinh = Color.FromArgb(111, 29, 55);

        private TextBox txtTim = null!;
        private DataGridView dgv = null!;
        private ListView lvChiTiet = null!;
        private Label lblSub = null!;

        public UcPhieuNhap(string maNV)
        {
            this.maNV = maNV;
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
            var btnLap = TaoNut("Lập phiếu nhập", mauChinh, 145);
            var btnLamMoi = TaoNut("Làm mới", Color.DimGray, 95);
            txtTim = new TextBox { Width = 240, PlaceholderText = "Tìm mã PN, mã NV, mã NCC...", Margin = new Padding(16, 4, 6, 0) };
            var btnTim = TaoNut("Tìm", mauChinh, 90);

            btnLap.Click += (s, e) =>
            {
                using var frm = new FrmLapPhieuNhap(bus, maNV);
                if (frm.ShowDialog(this) == DialogResult.OK)
                    TaiDanhSach(bus.TimKiem(txtTim.Text));
            };
            btnLamMoi.Click += (s, e) => { txtTim.Clear(); TaiDanhSach(bus.LayDanhSach()); };
            btnTim.Click += (s, e) => TaiDanhSach(bus.TimKiem(txtTim.Text));
            txtTim.TextChanged += (s, e) => TaiDanhSach(bus.TimKiem(txtTim.Text));

            thanhNut.Controls.AddRange(new Control[] { btnLap, btnLamMoi, txtTim, btnTim });
            khung.Controls.Add(thanhNut, 0, 0);

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill, AutoGenerateColumns = false, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle
            };
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã PN", FillWeight = 18 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ngày nhập", FillWeight = 24 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã NV", FillWeight = 16 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã NCC", FillWeight = 16 });
            var cotTien = new DataGridViewTextBoxColumn { HeaderText = "Tổng tiền (₫)", FillWeight = 26 };
            cotTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.Columns.Add(cotTien);
            dgv.SelectionChanged += (s, e) => HienChiTiet();
            khung.Controls.Add(dgv, 0, 1);

            var pnlSub = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
            lblSub = new Label { Text = "Chi tiết phiếu nhập:", Dock = DockStyle.Top, Height = 26, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = mauChinh };
            lvChiTiet = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, GridLines = true };
            lvChiTiet.Columns.Add("Mã biến thể", 150);
            lvChiTiet.Columns.Add("Số lượng", 110, HorizontalAlignment.Right);
            lvChiTiet.Columns.Add("Đơn giá nhập", 160, HorizontalAlignment.Right);
            lvChiTiet.Columns.Add("Thành tiền", 180, HorizontalAlignment.Right);
            pnlSub.Controls.Add(lvChiTiet);
            pnlSub.Controls.Add(lblSub);
            khung.Controls.Add(pnlSub, 0, 2);

            Controls.Add(khung);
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
            foreach (PhieuNhapDTO pn in ds)
                dgv.Rows.Add(pn.MaPN, pn.NgayNhap.ToString("dd/MM/yyyy HH:mm"), pn.MaNV, pn.MaNCC, pn.TongTien.ToString("N0", vi));
            HienChiTiet();
        }

        private void HienChiTiet()
        {
            lvChiTiet.Items.Clear();
            if (dgv.CurrentRow == null) return;
            string maPN = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
            lblSub.Text = $"Chi tiết phiếu nhập: {maPN}";
            foreach (CTPNDTO ct in bus.LayChiTiet(maPN))
            {
                var item = new ListViewItem(ct.MaBT);
                item.SubItems.Add(ct.SoLuong.ToString("N0", vi));
                item.SubItems.Add(ct.DonGiaNhap.ToString("N0", vi));
                item.SubItems.Add(ct.ThanhTien.ToString("N0", vi));
                lvChiTiet.Items.Add(item);
            }
        }
    }
}