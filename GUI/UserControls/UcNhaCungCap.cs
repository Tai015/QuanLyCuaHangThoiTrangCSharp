using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;
using GUI.Forms.DanhMuc;

namespace GUI.UserControls
{
    public class UcNhaCungCap : UserControl
    {
        private readonly NhaCungCapBUS bus = new NhaCungCapBUS();
        private readonly Color mauChinh = Color.FromArgb(111, 29, 55);

        private TextBox txtTim = null!;
        private DataGridView dgv = null!;

        public UcNhaCungCap()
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
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
                Margin = Padding.Empty, Padding = Padding.Empty
            };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var thanhNut = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(0, 6, 0, 6) };
            var btnThem = TaoNut("Thêm", mauChinh);
            var btnSua = TaoNut("Sửa", Color.FromArgb(40, 116, 166));
            var btnXoa = TaoNut("Xóa", Color.Firebrick);
            var btnLamMoi = TaoNut("Làm mới", Color.DimGray);
            txtTim = new TextBox { Width = 240, PlaceholderText = "Tìm mã hoặc tên NCC...", Margin = new Padding(20, 4, 6, 0) };
            var btnTim = TaoNut("Tìm", mauChinh);

            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => { txtTim.Clear(); TaiDanhSach(bus.LayDanhSach()); };
            btnTim.Click += (s, e) => TaiDanhSach(bus.TimKiem(txtTim.Text));
            txtTim.TextChanged += (s, e) => TaiDanhSach(bus.TimKiem(txtTim.Text));

            thanhNut.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa, btnLamMoi, txtTim, btnTim });
            khung.Controls.Add(thanhNut, 0, 0);

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill, AutoGenerateColumns = false, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle
            };
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã NCC", FillWeight = 15 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tên nhà cung cấp", FillWeight = 28 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "SĐT", FillWeight = 15 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Email", FillWeight = 20 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Địa chỉ", FillWeight = 22 });
            dgv.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) BtnSua_Click(s, e); };
            khung.Controls.Add(dgv, 0, 1);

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
            foreach (NhaCungCapDTO item in ds)
                dgv.Rows.Add(item.MaNCC, item.TenNCC, item.SDT ?? "", item.Email ?? "", item.DiaChi ?? "");
        }

        private NhaCungCapDTO? LayDongDangChon()
        {
            if (dgv.CurrentRow == null) return null;
            return new NhaCungCapDTO
            {
                MaNCC = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "",
                TenNCC = dgv.CurrentRow.Cells[1].Value?.ToString() ?? "",
                SDT = dgv.CurrentRow.Cells[2].Value?.ToString(),
                Email = dgv.CurrentRow.Cells[3].Value?.ToString(),
                DiaChi = dgv.CurrentRow.Cells[4].Value?.ToString()
            };
        }

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            using var frm = new FrmNhaCungCap(bus);
            if (frm.ShowDialog(this) == DialogResult.OK)
                TaiDanhSach(bus.TimKiem(txtTim.Text));
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            NhaCungCapDTO? chon = LayDongDangChon();
            if (chon == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var frm = new FrmNhaCungCap(bus, chon);
            if (frm.ShowDialog(this) == DialogResult.OK)
                TaiDanhSach(bus.TimKiem(txtTim.Text));
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            try
            {
                NhaCungCapDTO? chon = LayDongDangChon();
                if (chon == null)
                {
                    MessageBox.Show("Vui lòng chọn nhà cung cấp cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show($"Bạn muốn xóa '{chon.TenNCC}'?", "Xác nhận", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                if (bus.Xoa(chon.MaNCC))
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSach(bus.TimKiem(txtTim.Text));
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}