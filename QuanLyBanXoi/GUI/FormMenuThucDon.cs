using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyBanXoi.BUS;

namespace QuanLyBanXoi.GUI
{
    public class FormMenuThucDon : Form
    {
        private readonly MonXoiBUS _monBUS = new MonXoiBUS();
        private readonly int _tabMacDinh;

        private DataGridView dgvMenuMon = null!;
        private DataGridView dgvMenuDoUong = null!;
        private ComboBox cboLocLoai = null!;
        private TextBox txtTimKiem = null!;
        private Label lblTongMon = null!;

        public FormMenuThucDon(int tabIndex = 0)
        {
            _tabMacDinh = tabIndex > 1 ? 0 : tabIndex;
            SetupUI();
            LoadDuLieu();
        }

        private void SetupUI()
        {
            this.Text = "BẢNG MENU PHÂN LOẠI MÓN XÔI VÀ ĐỒ UỐNG";
            this.Size = new Size(1000, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(248, 245, 240);

            // Header Banner
            Panel pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.FromArgb(93, 53, 30),
                Padding = new Padding(20, 0, 20, 0)
            };

            Label lblHeader = new Label
            {
                Text = "🍚 BẢNG MENU PHÂN LOẠI MÓN XÔI VÀ ĐỒ UỐNG",
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(255, 211, 42),
                Font = new Font("Segoe UI", 14.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlTop.Controls.Add(lblHeader);

            // TabControl chỉ có 2 tab: Món Xôi & Đồ Uống
            TabControl tabMenu = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
            };

            // ================= TAB 1: MENU PHÂN LOẠI MÓN XÔI =================
            TabPage tabMon = new TabPage("  1. Menu Phân Loại Món Xôi  ")
            {
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            Panel pnlFilter = new Panel { Dock = DockStyle.Top, Height = 55 };

            Label lblLoc = new Label { Text = "Phân loại:", Location = new Point(5, 16), AutoSize = true, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            cboLocLoai = new ComboBox
            {
                Location = new Point(105, 13),
                Width = 175,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10f)
            };
            cboLocLoai.Items.AddRange(new object[] { "Tất cả món xôi", "Xôi mặn", "Xôi ngọt" });
            cboLocLoai.SelectedIndex = 0;
            cboLocLoai.SelectedIndexChanged += (s, e) => LocMonXoi();

            Label lblTim = new Label { Text = "Tìm tên món:", Location = new Point(305, 16), AutoSize = true, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            txtTimKiem = new TextBox { Location = new Point(425, 13), Width = 230, Font = new Font("Segoe UI", 10f) };
            txtTimKiem.TextChanged += (s, e) => LocMonXoi();

            lblTongMon = new Label
            {
                Text = "Tổng: 0 món",
                Location = new Point(780, 16),
                AutoSize = true,
                ForeColor = Color.FromArgb(39, 174, 96),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };

            pnlFilter.Controls.AddRange(new Control[] { lblLoc, cboLocLoai, lblTim, txtTimKiem, lblTongMon });

            dgvMenuMon = CreateStyledGrid();
            tabMon.Controls.Add(dgvMenuMon);
            tabMon.Controls.Add(pnlFilter);

            // ================= TAB 2: DANH MỤC ĐỒ UỐNG =================
            TabPage tabDoUong = new TabPage("  2. Bảng Giá Đồ Uống  ")
            {
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            Label lblNoteDoUong = new Label
            {
                Text = "🥤 Danh sách các loại Đồ uống giải khát phục vụ kèm tại Quán Xôi Bà Béo:",
                Dock = DockStyle.Top,
                Height = 40,
                ForeColor = Color.FromArgb(93, 53, 30),
                Font = new Font("Segoe UI", 10f, FontStyle.Italic)
            };

            dgvMenuDoUong = CreateStyledGrid();
            tabDoUong.Controls.Add(dgvMenuDoUong);
            tabDoUong.Controls.Add(lblNoteDoUong);

            tabMenu.TabPages.Add(tabMon);
            tabMenu.TabPages.Add(tabDoUong);
            tabMenu.SelectedIndex = _tabMacDinh;

            this.Controls.Add(tabMenu);
            this.Controls.Add(pnlTop);
        }

        private DataGridView CreateStyledGrid()
        {
            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowTemplate = { Height = 36 },
                Font = new Font("Segoe UI", 10f)
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 126, 34);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            return dgv;
        }

        private void LoadDuLieu()
        {
            LocMonXoi();

            // Tạo bảng hiển thị Đồ uống với số thứ tự bắt đầu từ 1
            DataTable dtAll = _monBUS.LayDanhSachMon();
            DataTable dtDoUong = new DataTable();
            dtDoUong.Columns.Add("STT", typeof(int));
            dtDoUong.Columns.Add("TenMon", typeof(string));
            dtDoUong.Columns.Add("LoaiMon", typeof(string));
            dtDoUong.Columns.Add("DonGia", typeof(decimal));
            dtDoUong.Columns.Add("TrangThai", typeof(string));

            int stt = 1;
            foreach (DataRow row in dtAll.Rows)
            {
                if (row["LoaiMon"]?.ToString() == "Đồ uống")
                {
                    dtDoUong.Rows.Add(
                        stt++,
                        row["TenMon"],
                        row["LoaiMon"],
                        row["DonGia"],
                        row["TrangThai"]
                    );
                }
            }

            dgvMenuDoUong.DataSource = dtDoUong;

            if (dgvMenuDoUong.Columns["STT"] != null)
            {
                dgvMenuDoUong.Columns["STT"]!.HeaderText = "STT";
                dgvMenuDoUong.Columns["STT"]!.FillWeight = 40;
            }
            if (dgvMenuDoUong.Columns["TenMon"] != null) dgvMenuDoUong.Columns["TenMon"]!.HeaderText = "Tên Đồ Uống";
            if (dgvMenuDoUong.Columns["LoaiMon"] != null) dgvMenuDoUong.Columns["LoaiMon"]!.HeaderText = "Phân Loại";
            if (dgvMenuDoUong.Columns["DonGia"] != null)
            {
                dgvMenuDoUong.Columns["DonGia"]!.HeaderText = "Đơn Giá (VNĐ)";
                dgvMenuDoUong.Columns["DonGia"]!.DefaultCellStyle.Format = "N0";
            }
            if (dgvMenuDoUong.Columns["TrangThai"] != null) dgvMenuDoUong.Columns["TrangThai"]!.HeaderText = "Tình Trạng";
        }

        private void LocMonXoi()
        {
            DataTable dtMon = _monBUS.LayDanhSachMon();
            DataView dv = new DataView(dtMon);

            string loai = cboLocLoai.SelectedItem?.ToString() ?? "Tất cả món xôi";
            string tuKhoa = txtTimKiem.Text.Trim().Replace("'", "''");

            string filter = "LoaiMon <> 'Đồ uống'";
            if (loai != "Tất cả món xôi")
                filter += $" AND LoaiMon = '{loai}'";

            if (!string.IsNullOrEmpty(tuKhoa))
                filter += $" AND TenMon LIKE '%{tuKhoa}%'";

            dv.RowFilter = filter;
            dgvMenuMon.DataSource = dv;
            lblTongMon.Text = $"Hiển thị: {dv.Count} món";

            if (dgvMenuMon.Columns["MaMon"] != null) dgvMenuMon.Columns["MaMon"]!.HeaderText = "Mã Món";
            if (dgvMenuMon.Columns["TenMon"] != null) dgvMenuMon.Columns["TenMon"]!.HeaderText = "Tên Món Xôi";
            if (dgvMenuMon.Columns["LoaiMon"] != null) dgvMenuMon.Columns["LoaiMon"]!.HeaderText = "Phân Loại";
            if (dgvMenuMon.Columns["DonGia"] != null)
            {
                dgvMenuMon.Columns["DonGia"]!.HeaderText = "Đơn Giá (VNĐ)";
                dgvMenuMon.Columns["DonGia"]!.DefaultCellStyle.Format = "N0";
            }
            if (dgvMenuMon.Columns["TrangThai"] != null) dgvMenuMon.Columns["TrangThai"]!.HeaderText = "Trạng Thái";
        }
    }
}