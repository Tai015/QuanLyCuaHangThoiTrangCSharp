using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI.Forms.DanhMuc
{
    public class FrmChonNhaCungCap : Form
    {
        public static string MaNCCChon { get; private set; } = string.Empty;
        public static string TenNCCChon { get; private set; } = string.Empty;

        private readonly NhaCungCapBUS bus = new NhaCungCapBUS();
        private readonly Color mauChinh = Color.FromArgb(111, 29, 55);
        private TextBox txtTim = null!;
        private DataGridView dgv = null!;

        public FrmChonNhaCungCap()
        {
            MaNCCChon = string.Empty;
            TenNCCChon = string.Empty;

            Text = "Chọn nhà cung cấp";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(560, 400);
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

            txtTim = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Tìm mã hoặc tên NCC..." };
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
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã NCC", FillWeight = 20 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tên nhà cung cấp", FillWeight = 50 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "SĐT", FillWeight = 30 });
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
            foreach (NhaCungCapDTO ncc in ds)
                dgv.Rows.Add(ncc.MaNCC, ncc.TenNCC, ncc.SDT ?? "");
        }

        private void ChonVaDong()
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MaNCCChon = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
            TenNCCChon = dgv.CurrentRow.Cells[1].Value?.ToString() ?? "";
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}