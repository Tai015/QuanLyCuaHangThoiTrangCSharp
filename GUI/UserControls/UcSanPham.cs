using System;
using System.Collections;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using BUS;
using DTO;
using ClosedXML.Excel;
using GUI.Forms.DanhMuc;

namespace GUI.UserControls
{
    public class UcSanPham : UserControl
    {
        private readonly SanPhamBUS spBUS = new SanPhamBUS();
        private readonly BienTheSanPhamBUS btBUS = new BienTheSanPhamBUS();
        private readonly CultureInfo vi = CultureInfo.GetCultureInfo("vi-VN");
        private readonly Color mauChinh = Color.FromArgb(111, 29, 55);

        private TextBox txtTim = null!;
        private DataGridView dgv = null!;
        private ListView lvBienThe = null!;
        private Label lblSub = null!;
        private PictureBox picAnh = null!;

        public UcSanPham()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            TaoGiaoDien();
            Load += (s, e) => TaiDanhSach(spBUS.LayDanhSach());
        }

        private void TaoGiaoDien()
        {
            var khung = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
                Margin = Padding.Empty, Padding = Padding.Empty
            };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));   // Thanh nút
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 67));    // Main: 2/3
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 33));    // Sub: 1/3

            // 1. Thanh nút
            var thanhNut = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(0, 6, 0, 6) };
            var btnThem = TaoNut("Thêm", mauChinh);
            var btnSua = TaoNut("Sửa", Color.FromArgb(40, 116, 166));
            var btnXoa = TaoNut("Xóa", Color.Firebrick);
            var btnLamMoi = TaoNut("Làm mới", Color.DimGray);
            txtTim = new TextBox { Width = 240, PlaceholderText = "Tìm mã, tên, loại, thương hiệu...", Margin = new Padding(20, 4, 6, 0) };
            var btnTim = TaoNut("Tìm", mauChinh);

            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => { txtTim.Clear(); TaiDanhSach(spBUS.LayDanhSach()); };
            btnTim.Click += (s, e) => TaiDanhSach(spBUS.TimKiem(txtTim.Text));
            txtTim.TextChanged += (s, e) => TaiDanhSach(spBUS.TimKiem(txtTim.Text));
            var btnXuatExcel = TaoNut("Xuất Excel", Color.SeaGreen);
            var btnNhapExcel = TaoNut("Nhập Excel", Color.DarkOrange);
            btnXuatExcel.Click += BtnXuatExcel_Click;
            btnNhapExcel.Click += BtnNhapExcel_Click;
            thanhNut.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa, btnLamMoi, txtTim, btnTim,btnXuatExcel,btnNhapExcel });
            khung.Controls.Add(thanhNut, 0, 0);

            // 2. Main (2/3): DataGridView Sản phẩm
            dgv = new DataGridView
            {
                Dock = DockStyle.Fill, AutoGenerateColumns = false, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle
            };
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã SP", FillWeight = 14 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tên sản phẩm", FillWeight = 32 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã loại", FillWeight = 14 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Thương hiệu", FillWeight = 18 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Hình ảnh", FillWeight = 22 });
            var cotTon = new DataGridViewTextBoxColumn { HeaderText = "Tổng tồn", FillWeight = 12 };
            cotTon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.Columns.Add(cotTon);
            dgv.SelectionChanged += (s, e) => HienBienTheCuaDongChon();
            dgv.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) BtnSua_Click(s, e); };
            khung.Controls.Add(dgv, 0, 1);

            // 3. Sub (1/3): ListView Biến thể sản phẩm
            var pnlSub = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
            lblSub = new Label
            {
                Text = "Biến thể của sản phẩm đang chọn:",
                Dock = DockStyle.Top, Height = 26,
                Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = mauChinh
            };
            lvBienThe = new ListView
            {
                Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, GridLines = true
            };
            lvBienThe.Columns.Add("Mã BT", 110);
            lvBienThe.Columns.Add("Size", 90);
            lvBienThe.Columns.Add("Màu sắc", 150);
            lvBienThe.Columns.Add("Giá nhập", 130, HorizontalAlignment.Right);
            lvBienThe.Columns.Add("Giá bán", 130, HorizontalAlignment.Right);
            lvBienThe.Columns.Add("Tồn kho", 90, HorizontalAlignment.Right);

            picAnh = new PictureBox
            {
                Dock = DockStyle.Right, Width = 180,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(249, 245, 247),
                Margin = new Padding(8, 0, 0, 0)
            };

            pnlSub.Controls.Add(lvBienThe);
            pnlSub.Controls.Add(picAnh);
            pnlSub.Controls.Add(lblSub);
            khung.Controls.Add(pnlSub, 0, 2);

            Controls.Add(khung);
        }

        private Button TaoNut(string text, Color mau)
        {
            var btn = new Button
            {
                Text = text, Width = 95, Height = 32,
                BackColor = mau, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand, Margin = new Padding(0, 0, 8, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void TaiDanhSach(ArrayList ds)
        {
            dgv.Rows.Clear();
            foreach (SanPhamDTO sp in ds)
            {
                int tongTon = btBUS.TinhTongTonTheoMaSP(sp.MaSP);
                dgv.Rows.Add(sp.MaSP, sp.TenSP, sp.MaLoai, sp.ThuongHieu ?? "", sp.HinhAnh ?? "", tongTon.ToString("N0", vi));
            }
            HienBienTheCuaDongChon();
        }

        private SanPhamDTO? LayDongDangChon()
        {
            if (dgv.CurrentRow == null) return null;
            string ma = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
            foreach (SanPhamDTO sp in spBUS.LayDanhSach())
            {
                if (sp.MaSP == ma) return sp;
            }
            return null;
        }

        private void HienBienTheCuaDongChon()
        {
            lvBienThe.Items.Clear();
            SanPhamDTO? sp = LayDongDangChon();
            if (sp == null)
            {
                lblSub.Text = "Biến thể của sản phẩm đang chọn:";
                HienAnh(null);
                return;
            }

            lblSub.Text = $"Biến thể của: {sp.TenSP} ({sp.MaSP})";
            HienAnh(sp.HinhAnh);
            foreach (BienTheSanPhamDTO bt in btBUS.LayTheoMaSP(sp.MaSP))
            {
                var item = new ListViewItem(bt.MaBT);
                item.SubItems.Add(bt.Size);
                item.SubItems.Add(bt.MauSac);
                item.SubItems.Add(bt.DonGiaNhap.ToString("N0", vi));
                item.SubItems.Add(bt.DonGiaBan.ToString("N0", vi));
                item.SubItems.Add(bt.SoLuongTon.ToString("N0", vi));
                lvBienThe.Items.Add(item);
            }
        }

        private void HienAnh(string? duongDan)
        {
            Image? anhCu = picAnh.Image;
            picAnh.Image = null;
            anhCu?.Dispose();

            if (string.IsNullOrWhiteSpace(duongDan)) return;
            string? fullPath = TimDuongDanAnh(duongDan);
            if (fullPath == null) return;

            try
            {
                using var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
                picAnh.Image = new Bitmap(fs);
            }
            catch { }
        }

        private string? TimDuongDanAnh(string duongDan)
        {
            string chuan = duongDan.Replace('/', Path.DirectorySeparatorChar);
            if (Path.IsPathRooted(chuan) && File.Exists(chuan)) return chuan;

            string? dir = Application.StartupPath;
            for (int i = 0; i < 6 && dir != null; i++)
            {
                string thu = Path.Combine(dir, chuan);
                if (File.Exists(thu)) return thu;
                dir = Directory.GetParent(dir)?.FullName;
            }
            return null;
        }

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            using var frm = new FrmSanPham(spBUS);
            if (frm.ShowDialog(this) == DialogResult.OK)
                TaiDanhSach(spBUS.TimKiem(txtTim.Text));
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            SanPhamDTO? chon = LayDongDangChon();
            if (chon == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var frm = new FrmSanPham(spBUS, chon);
            if (frm.ShowDialog(this) == DialogResult.OK)
                TaiDanhSach(spBUS.TimKiem(txtTim.Text));
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            try
            {
                SanPhamDTO? chon = LayDongDangChon();
                if (chon == null)
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show($"Bạn muốn xóa '{chon.TenSP}'?", "Xác nhận", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                if (spBUS.Xoa(chon.MaSP))
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSach(spBUS.TimKiem(txtTim.Text));
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void BtnXuatExcel_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = "DanhSachSanPham.xlsx" };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("SanPham");
            ws.Cell(1, 1).Value = "MaSP";
            ws.Cell(1, 2).Value = "TenSP";
            ws.Cell(1, 3).Value = "MaLoai";
            ws.Cell(1, 4).Value = "ThuongHieu";
            ws.Cell(1, 5).Value = "HinhAnh";

            int dong = 2;
            foreach (SanPhamDTO sp in spBUS.LayDanhSach())
            {
                ws.Cell(dong, 1).Value = sp.MaSP;
                ws.Cell(dong, 2).Value = sp.TenSP;
                ws.Cell(dong, 3).Value = sp.MaLoai;
                ws.Cell(dong, 4).Value = sp.ThuongHieu ?? "";
                ws.Cell(dong, 5).Value = sp.HinhAnh ?? "";
                dong++;
            }
            ws.Columns().AdjustToContents();
            wb.SaveAs(sfd.FileName);
            MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnNhapExcel_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog { Filter = "Excel (*.xlsx)|*.xlsx" };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            int thanhCong = 0, loi = 0;
            using var wb = new XLWorkbook(ofd.FileName);
            var ws = wb.Worksheet(1);
            int lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;

            for (int r = 2; r <= lastRow; r++)
            {
                try
                {
                    var sp = new SanPhamDTO
                    {
                        MaSP = ws.Cell(r, 1).GetString(),
                        TenSP = ws.Cell(r, 2).GetString(),
                        MaLoai = ws.Cell(r, 3).GetString(),
                        ThuongHieu = ws.Cell(r, 4).GetString(),
                        HinhAnh = ws.Cell(r, 5).GetString()
                    };
                    if (spBUS.Them(sp)) thanhCong++;
                }
                catch { loi++; }
            }

            TaiDanhSach(spBUS.LayDanhSach());
            MessageBox.Show($"Nhập xong: {thanhCong} dòng thành công, {loi} dòng lỗi/trùng.",
                "Kết quả nhập Excel", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}