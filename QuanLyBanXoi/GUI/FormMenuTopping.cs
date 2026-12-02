using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyBanXoi.BUS;

namespace QuanLyBanXoi.GUI
{
    public class FormMenuTopping : Form
    {
        private readonly ToppingBUS _toppingBUS = new ToppingBUS();
        private DataGridView dgvTopping = null!;
        private TextBox txtTimTopping = null!;
        private Label lblTongTopping = null!;

        public FormMenuTopping()
        {
            SetupUI();
            LoadTopping();
        }

        private void SetupUI()
        {
            this.Text = "DANH MỤC TOPPING ĂN KÈM - QUÁN XÔI BÀ BÉO";
            this.Size = new Size(950, 580);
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
                Text = "🍳 BẢNG GIÁ DANH MỤC TOPPING ĂN KÈM",
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(255, 211, 42),
                Font = new Font("Segoe UI", 14.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlTop.Controls.Add(lblHeader);

            // Vùng nội dung chính
            Panel pnlBody = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            // Thanh tìm kiếm Topping
            Panel pnlFilter = new Panel { Dock = DockStyle.Top, Height = 50 };

            Label lblTim = new Label
            {
                Text = "Tìm tên Topping:",
                Location = new Point(0, 14),
                AutoSize = true,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };

            txtTimTopping = new TextBox
            {
                Location = new Point(155, 11),
                Width = 250,
                Font = new Font("Segoe UI", 10f)
            };
            txtTimTopping.TextChanged += (s, e) => LoadTopping();

            lblTongTopping = new Label
            {
                Text = "Tổng: 0 loại",
                Location = new Point(750, 14),
                AutoSize = true,
                ForeColor = Color.FromArgb(39, 174, 96),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };

            pnlFilter.Controls.AddRange(new Control[] { lblTim, txtTimTopping, lblTongTopping });

            // Bảng hiển thị Topping
            dgvTopping = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowTemplate = { Height = 38 },
                Font = new Font("Segoe UI", 10f)
            };
            dgvTopping.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 126, 34);
            dgvTopping.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTopping.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            dgvTopping.EnableHeadersVisualStyles = false;

            pnlBody.Controls.Add(dgvTopping);
            pnlBody.Controls.Add(pnlFilter);

            this.Controls.Add(pnlBody);
            this.Controls.Add(pnlTop);
        }

        private void LoadTopping()
        {
            DataTable dt = _toppingBUS.LayDanhSachTopping();
            DataView dv = new DataView(dt);

            string tuKhoa = txtTimTopping.Text.Trim().Replace("'", "''");
            if (!string.IsNullOrEmpty(tuKhoa))
                dv.RowFilter = $"TenTopping LIKE '%{tuKhoa}%'";

            dgvTopping.DataSource = dv;
            lblTongTopping.Text = $"Hiển thị: {dv.Count} loại";

            if (dgvTopping.Columns["MaTopping"] != null) dgvTopping.Columns["MaTopping"]!.HeaderText = "Mã Topping";
            if (dgvTopping.Columns["TenTopping"] != null) dgvTopping.Columns["TenTopping"]!.HeaderText = "Tên Topping Ăn Kèm";
            if (dgvTopping.Columns["DonGia"] != null)
            {
                dgvTopping.Columns["DonGia"]!.HeaderText = "Giá Bán Thêm (VNĐ)";
                dgvTopping.Columns["DonGia"]!.DefaultCellStyle.Format = "N0";
            }
            if (dgvTopping.Columns["TrangThai"] != null) dgvTopping.Columns["TrangThai"]!.HeaderText = "Tình Trạng";
        }
    }
}