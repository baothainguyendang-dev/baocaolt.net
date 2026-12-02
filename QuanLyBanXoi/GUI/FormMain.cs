using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyBanXoi.DTO;

namespace QuanLyBanXoi.GUI
{
    public class FormMain : Form
    {
        private readonly TaiKhoanDTO _taiKhoan;

        public FormMain(TaiKhoanDTO taiKhoan)
        {
            _taiKhoan = taiKhoan;
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "HỆ THỐNG QUẢN LÝ QUÁN XÔI BÀ BÉO - TRANG CHỦ";
            this.Size = new Size(1250, 750);
            this.MinimumSize = new Size(1050, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 242, 235);

            // ================= 1. HEADER BANNER =================
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 75,
                BackColor = Color.FromArgb(93, 53, 30),
                Padding = new Padding(25, 0, 25, 0)
            };

            Label lblTitle = new Label
            {
                Text = "🍚 QUÁN XÔI BÀ BÉO - HỆ THỐNG QUẢN LÝ BÁN HÀNG",
                Dock = DockStyle.Left,
                AutoSize = false,
                Width = 680,
                ForeColor = Color.FromArgb(255, 211, 42),
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Button btnDangXuat = new Button
            {
                Text = "Đăng xuất",
                Dock = DockStyle.Right,
                Width = 110,
                Height = 38,
                Margin = new Padding(10, 18, 0, 18),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
                ActivateButton(btnThongKe);
                OpenChildForm(new FormThongKe(), "THỐNG KÊ && LỊCH SỬ");
            };
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.Click += (s, e) =>
            {
                this.Hide();
                new FormDangNhap().ShowDialog();
                this.Close();
            };

            Label lblUser = new Label
            {
                Text = $"👤 {_taiKhoan.HoTen} ({_taiKhoan.Quyen})",
                Dock = DockStyle.Right,
                Width = 280,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 15, 0)
            };

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblUser);
            pnlHeader.Controls.Add(btnDangXuat);

            // ================= 2. BỐ CỤC 3 CỘT =================
            TableLayoutPanel tblMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(25, 25, 25, 25),
                BackColor = Color.FromArgb(245, 242, 235)
            };
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            // ---------- CỘT 1: MENU & THỰC ĐƠN (XANH DƯƠNG) ----------
            Panel col1 = CreateColumnCard("PHẦN 1: MENU & THỰC ĐƠN", "Dành cho Khách hàng & Nhân viên", Color.FromArgb(41, 128, 185));
            Button btn1_1 = CreateMenuButton("1. Menu Phân loại Món Xôi\n(Xôi mặn, Xôi ngọt, Đồ uống)", Color.FromArgb(52, 152, 219));
            Button btn1_2 = CreateMenuButton("2. Bảng Giá Topping Kèm Theo\n(Chả lụa, Trứng, Lạp xưởng, Ruốc...)", Color.FromArgb(52, 152, 219));

            btn1_1.Click += (s, e) => new FormMenuThucDon(0).ShowDialog();
            btn1_2.Click += (s, e) => new FormMenuTopping().ShowDialog();

            AddButtonsToCard(col1, btn1_1, btn1_2);

            // ---------- CỘT 2: BÁN HÀNG & THANH TOÁN (XANH LÁ) ----------
            Panel col2 = CreateColumnCard("PHẦN 2: BÁN HÀNG & ĐƠN HÀNG", "Nghiệp vụ Order tại quầy", Color.FromArgb(39, 174, 96));
            Button btn2_1 = CreateMenuButton("1. Tạo Đơn Hàng & Giỏ Hàng\n(Chọn xôi, topping, đồ uống)", Color.FromArgb(46, 204, 113));
            Button btn2_2 = CreateMenuButton("2. Thanh Toán & In Hóa Đơn\n(Tính tiền, áp mã giảm giá, xuất bill)", Color.FromArgb(46, 204, 113));

            btn2_1.Click += (s, e) => new frmGioHang().ShowDialog();
            btn2_2.Click += (s, e) => new frmThanhToan().ShowDialog();

            AddButtonsToCard(col2, btn2_1, btn2_2);

            // ---------- CỘT 3: QUẢN TRỊ & BÁO CÁO (TÍM) ----------
            Panel col3 = CreateColumnCard("PHẦN 3: QUẢN TRỊ & BÁO CÁO", "Quản lý thực đơn & doanh thu", Color.FromArgb(142, 68, 173));
            Button btn3_1 = CreateMenuButton("1. Quản lý Món Xôi & Topping\n(Thêm, sửa, xóa món, cập nhật giá)", Color.FromArgb(155, 89, 182));
            Button btn3_2 = CreateMenuButton("2. Báo Cáo Doanh Thu & Lịch Sử\n(Thống kê đơn hàng theo ngày)", Color.FromArgb(155, 89, 182));

            bool isAdmin = string.Equals(_taiKhoan.Quyen, "Admin", StringComparison.OrdinalIgnoreCase);
            btn3_1.Enabled = isAdmin;
            btn3_2.Enabled = isAdmin;
            if (!isAdmin)
            {
                btn3_1.BackColor = Color.LightGray;
                btn3_2.BackColor = Color.LightGray;
            }

            btn3_1.Click += (s, e) => new FormQuanLyMon().ShowDialog();
            btn3_2.Click += (s, e) => MessageBox.Show("Chức năng Báo cáo doanh thu đang được đồng bộ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            AddButtonsToCard(col3, btn3_1, btn3_2);

            tblMain.Controls.Add(col1, 0, 0);
            tblMain.Controls.Add(col2, 1, 0);
            tblMain.Controls.Add(col3, 2, 0);

            this.Controls.Add(tblMain);
            this.Controls.Add(pnlHeader);
        }

        private Panel CreateColumnCard(string title, string subtitle, Color headerColor)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(12),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel pnlCardHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = headerColor,
                Padding = new Padding(15, 12, 15, 10)
            };

            Label lblCardTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 32,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold)
            };

            Label lblCardSub = new Label
            {
                Text = subtitle,
                Dock = DockStyle.Bottom,
                Height = 24,
                ForeColor = Color.FromArgb(240, 240, 240),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Italic)
            };

            pnlCardHeader.Controls.Add(lblCardSub);
            pnlCardHeader.Controls.Add(lblCardTitle);
            card.Controls.Add(pnlCardHeader);

            return card;
        }

        private Button CreateMenuButton(string text, Color bgColor)
        {
            Button btn = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 95,
                BackColor = bgColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void AddButtonsToCard(Panel card, params Button[] buttons)
        {
            Panel pnlBody = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 25, 20, 20),
                BackColor = Color.White
            };

            for (int i = buttons.Length - 1; i >= 0; i--)
            {
                pnlBody.Controls.Add(buttons[i]);
                if (i > 0)
                {
                    pnlBody.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 18 });
                }
            }

            card.Controls.Add(pnlBody);
            pnlBody.BringToFront();
        }
    }
}