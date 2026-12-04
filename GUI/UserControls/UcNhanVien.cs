using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;
using GUI.Forms.HeThong;

namespace GUI.UserControls
{
    public class UcNhanVien : UserControl
    {
        private readonly NhanVienBUS bus = new NhanVienBUS();
        private readonly string maNVDangNhap;
        private readonly Color mauChinh = Color.FromArgb(111, 29, 55);

        private TextBox txtTim = null!;
        private DataGridView dgv = null!;

        public UcNhanVien(string maNVDangNhap)
        {
            this.maNVDangNhap = maNVDangNhap;
            Dock = DockStyle.Fill;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            TaoGiaoDien();
            Load += (s, e) => TaiDanhSach(bus.LayDanhSach());
        }

        private void TaoGiaoDien()
        {
            var khung = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = Padding.Empty, Padding = Padding.Empty };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var thanhNut = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(0, 6, 0, 6) };
            var btnThem = TaoNut("Thêm", mauChinh);
            var btnSua = TaoNut("Sửa", Color.FromArgb(40, 116, 166));
            var btnXoa = TaoNut("Xóa", Color.Firebrick);
            var btnLamMoi = TaoNut("Làm mới", Color.DimGray);
            txtTim = new TextBox { Width = 240, PlaceholderText = "Tìm mã, tên, tài khoản, vai trò...", Margin = new Padding(20, 4, 6, 0) };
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
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã NV", FillWeight = 10 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Họ tên", FillWeight = 20 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Giới tính", FillWeight = 9 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "SĐT", FillWeight = 13 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Chức vụ", FillWeight = 15 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tên ĐN", FillWeight = 16 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Vai trò", FillWeight = 17 });
            dgv.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) BtnSua_Click(s, e); };
            khung.Controls.Add(dgv, 0, 1);

            Controls.Add(khung);
        }

        private Button TaoNut(string text, Color mau)
        {
            var btn = new Button
            {
                Text = text, Width = 95, Height = 32, BackColor = mau, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Margin = new Padding(0, 0, 8, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void TaiDanhSach(ArrayList ds)
        {
            dgv.Rows.Clear();
            foreach (NhanVienDTO nv in ds)
                dgv.Rows.Add(nv.MaNV, nv.HoTen, nv.GioiTinh, nv.SDT ?? "", nv.ChucVu ?? "", nv.TenDangNhap, nv.VaiTro);
        }

        private NhanVienDTO? LayDongDangChon()
        {
            if (dgv.CurrentRow == null) return null;
            string ma = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
            foreach (NhanVienDTO nv in bus.LayDanhSach())
                if (nv.MaNV == ma) return nv;
            return null;
        }

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            using var frm = new FrmNhanVien(bus);
            if (frm.ShowDialog(this) == DialogResult.OK)
                TaiDanhSach(bus.TimKiem(txtTim.Text));
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            NhanVienDTO? chon = LayDongDangChon();
            if (chon == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var frm = new FrmNhanVien(bus, chon);
            if (frm.ShowDialog(this) == DialogResult.OK)
                TaiDanhSach(bus.TimKiem(txtTim.Text));
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            try
            {
                NhanVienDTO? chon = LayDongDangChon();
                if (chon == null)
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show($"Bạn muốn xóa nhân viên '{chon.HoTen}'?", "Xác nhận", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                if (bus.Xoa(chon.MaNV, maNVDangNhap))
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSach(bus.TimKiem(txtTim.Text));
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}