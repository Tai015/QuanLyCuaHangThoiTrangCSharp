using System;
using System.Collections;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI.Forms.DanhMuc
{
    public class FrmLapPhieuNhap : Form
    {
        private readonly PhieuNhapBUS bus;
        private readonly string maNV;
        private readonly ArrayList dsChiTiet = new ArrayList();
        private readonly CultureInfo vi = CultureInfo.GetCultureInfo("vi-VN");
        private readonly Color mauChinh = Color.FromArgb(111, 29, 55);

        private TextBox txtMaPN = null!;
        private TextBox txtMaNCC = null!;
        private TextBox txtMaBT = null!;
        private NumericUpDown numSoLuong = null!;
        private NumericUpDown numDonGia = null!;
        private DataGridView dgv = null!;
        private Label lblTongTien = null!;

        public FrmLapPhieuNhap(PhieuNhapBUS bus, string maNV)
        {
            this.bus = bus;
            this.maNV = maNV;

            Text = "Lập phiếu nhập hàng";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(740, 540);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            TaoGiaoDien();
        }

        private void TaoGiaoDien()
        {
            var khung = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(16) };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));  // Đầu phiếu
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));  // Thêm chi tiết
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // Bảng chi tiết
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));  // Tổng tiền + Lưu

            // 1. Đầu phiếu
            var dauPhieu = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 5, RowCount = 2 };
            dauPhieu.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dauPhieu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            dauPhieu.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dauPhieu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            dauPhieu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 46));

            txtMaPN = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, MaxLength = 10, Text = "PN" + DateTime.Now.ToString("ddHHmmss") };
            var txtNV = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, Text = maNV, ReadOnly = true };
            txtMaNCC = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, ReadOnly = true };
            var btnChonNCC = new Button { Text = "...", Dock = DockStyle.Fill, Margin = new Padding(4, 5, 0, 5), Cursor = Cursors.Hand };
            btnChonNCC.Click += (s, e) =>
            {
                using var frm = new FrmChonNhaCungCap();
                if (frm.ShowDialog(this) == DialogResult.OK)
                    txtMaNCC.Text = FrmChonNhaCungCap.MaNCCChon;
            };

            dauPhieu.Controls.Add(new Label { Text = "Mã PN:", AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(0, 0, 8, 0) }, 0, 0);
            dauPhieu.Controls.Add(txtMaPN, 1, 0);
            dauPhieu.Controls.Add(new Label { Text = "Nhà CC:", AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(12, 0, 8, 0) }, 2, 0);
            dauPhieu.Controls.Add(txtMaNCC, 3, 0);
            dauPhieu.Controls.Add(btnChonNCC, 4, 0);

            dauPhieu.Controls.Add(new Label { Text = "Nhân viên:", AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(0, 0, 8, 0) }, 0, 1);
            dauPhieu.Controls.Add(txtNV, 1, 1);
            dauPhieu.Controls.Add(new Label { Text = "Ngày nhập:", AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(12, 0, 8, 0) }, 2, 1);
            dauPhieu.Controls.Add(new Label { Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm"), AutoSize = true, Anchor = AnchorStyles.Left }, 3, 1);
            khung.Controls.Add(dauPhieu, 0, 0);

            // 2. Chọn biến thể thêm vào phiếu
            var themCT = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(249, 245, 247), Padding = new Padding(8) };
            txtMaBT = new TextBox { Width = 120, ReadOnly = true, Margin = new Padding(0, 6, 4, 0) };
            var btnChonBT = new Button { Text = "...", Width = 40, Height = 28, Margin = new Padding(0, 5, 10, 0), Cursor = Cursors.Hand };
            numSoLuong = new NumericUpDown { Width = 75, Minimum = 1, Maximum = 100000, Value = 1, Margin = new Padding(0, 6, 10, 0) };
            numDonGia = new NumericUpDown { Width = 120, Maximum = 100000000, ThousandsSeparator = true, Margin = new Padding(0, 6, 10, 0) };
            var btnThemDong = TaoNut("Thêm dòng", mauChinh, 105);
            var btnXoaDong = TaoNut("Xóa dòng", Color.Firebrick, 95);

            btnChonBT.Click += (s, e) =>
            {
                using var frm = new FrmChonBienThe();
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    txtMaBT.Text = FrmChonBienThe.MaBTChon;
                    numDonGia.Value = FrmChonBienThe.DonGiaNhapChon;
                }
            };
            btnThemDong.Click += BtnThemDong_Click;
            btnXoaDong.Click += BtnXoaDong_Click;

            themCT.Controls.AddRange(new Control[]
            {
                new Label { Text = "Mã BT:", AutoSize = true, Margin = new Padding(0, 9, 4, 0) }, txtMaBT, btnChonBT,
                new Label { Text = "SL:", AutoSize = true, Margin = new Padding(0, 9, 4, 0) }, numSoLuong,
                new Label { Text = "Giá nhập:", AutoSize = true, Margin = new Padding(0, 9, 4, 0) }, numDonGia,
                btnThemDong, btnXoaDong
            });
            khung.Controls.Add(themCT, 0, 1);

            // 3. Bảng chi tiết
            dgv = new DataGridView
            {
                Dock = DockStyle.Fill, AutoGenerateColumns = false, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle
            };
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã biến thể", FillWeight = 25 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Số lượng", FillWeight = 20 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Đơn giá nhập", FillWeight = 27 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Thành tiền", FillWeight = 28 });
            khung.Controls.Add(dgv, 0, 2);

            // 4. Tổng tiền + Lưu
            var cuoi = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
            lblTongTien = new Label
            {
                Text = "Tổng tiền: 0 ₫", Dock = DockStyle.Left, Width = 320,
                Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = mauChinh, TextAlign = ContentAlignment.MiddleLeft
            };
            var btnLuu = TaoNut("Lưu phiếu nhập", mauChinh, 145);
            btnLuu.Dock = DockStyle.Right;
            btnLuu.Click += BtnLuu_Click;

            cuoi.Controls.Add(lblTongTien);
            cuoi.Controls.Add(btnLuu);
            khung.Controls.Add(cuoi, 0, 3);

            Controls.Add(khung);
        }

        private Button TaoNut(string text, Color mau, int width)
        {
            var btn = new Button
            {
                Text = text, Width = width, Height = 32,
                BackColor = mau, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void BtnThemDong_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaBT.Text))
            {
                MessageBox.Show("Vui lòng chọn biến thể sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            foreach (CTPNDTO item in dsChiTiet)
            {
                if (item.MaBT == txtMaBT.Text)
                {
                    MessageBox.Show("Biến thể này đã có trong phiếu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            int sl = (int)numSoLuong.Value;
            decimal gia = numDonGia.Value;
            dsChiTiet.Add(new CTPNDTO { MaBT = txtMaBT.Text, SoLuong = sl, DonGiaNhap = gia, ThanhTien = sl * gia });
            CapNhatBang();
        }

        private void BtnXoaDong_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            dsChiTiet.RemoveAt(dgv.CurrentRow.Index);
            CapNhatBang();
        }

        private void CapNhatBang()
        {
            dgv.Rows.Clear();
            decimal tong = 0;
            foreach (CTPNDTO ct in dsChiTiet)
            {
                dgv.Rows.Add(ct.MaBT, ct.SoLuong, ct.DonGiaNhap.ToString("N0", vi), ct.ThanhTien.ToString("N0", vi));
                tong += ct.ThanhTien;
            }
            lblTongTien.Text = $"Tổng tiền: {tong.ToString("N0", vi)} ₫";
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            try
            {
                var pn = new PhieuNhapDTO
                {
                    MaPN = txtMaPN.Text,
                    NgayNhap = DateTime.Now,
                    MaNV = maNV,
                    MaNCC = txtMaNCC.Text
                };
                if (bus.ThemPhieuNhap(pn, dsChiTiet))
                {
                    MessageBox.Show("Lưu phiếu nhập và cộng tồn kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}