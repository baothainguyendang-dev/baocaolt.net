using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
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
            this.Size = new Size(1250, 740);
            this.MinimumSize = new Size(1080, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(250, 246, 238);

            // ================= 1. HEADER BANNER =================
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(93, 53, 30),
                Padding = new Padding(25, 0, 25, 0)
            };

            Label lblTitle = new Label
            {
                Text = "🍚 QUÁN XÔI BÀ BÉO - QUẢN LÝ BÁN HÀNG",
                Dock = DockStyle.Left,
                AutoSize = false,
                Width = 650,
                ForeColor = Color.FromArgb(255, 211, 42),
                Font = new Font("Segoe UI", 15.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Button btnDangXuat = new Button
            {
                Text = "Đăng xuất",
                Dock = DockStyle.Right,
                Width = 105,
                Height = 36,
                Margin = new Padding(10, 17, 0, 17),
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
                Width = 300,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 15, 0)
            };

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblUser);
            pnlHeader.Controls.Add(btnDangXuat);

            // ================= 2. BỐ CỤC CHÍNH: TRÁI (ẢNH) - PHẢI (CHỨC NĂNG) =================
            TableLayoutPanel tblWrapper = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(25, 22, 25, 22),
                BackColor = Color.FromArgb(250, 246, 238)
            };
            tblWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43f));
            tblWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57f));
            tblWrapper.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            // ---------- KHUNG TRÁI: POSTER QUÁN XÔI BÀ BÉO ----------
            Panel pnlLeftCard = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 15, 0),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(15)
            };

            Label lblGreeting = new Label
            {
                Text = "XIN CHÀO QUÝ KHÁCH!",
                Dock = DockStyle.Top,
                Height = 42,
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 75, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblSubGreeting = new Label
            {
                Text = "Chúc quý khách một ngày mới ấm bụng & ngon miệng",
                Dock = DockStyle.Top,
                Height = 24,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Italic),
                ForeColor = Color.FromArgb(120, 90, 70),
                TextAlign = ContentAlignment.TopCenter
            };

            Label lblWelcome = new Label
            {
                Text = "✨ HƯƠNG VỊ XÔI TRUYỀN THỐNG VIỆT ✨",
                Dock = DockStyle.Bottom,
                Height = 36,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(93, 53, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            PictureBox picBanner = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };
            string imgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "banner.png");
            if (File.Exists(imgPath))
            {
                picBanner.Image = Image.FromFile(imgPath);
            }

            pnlLeftCard.Controls.Add(picBanner);
            pnlLeftCard.Controls.Add(lblWelcome);
            pnlLeftCard.Controls.Add(lblSubGreeting);
            pnlLeftCard.Controls.Add(lblGreeting);

            // ---------- KHUNG PHẢI: 3 NHÓM CHỨC NĂNG ----------
            TableLayoutPanel tblRightMenu = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Margin = new Padding(0),
                BackColor = Color.Transparent
            };
            tblRightMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tblRightMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
            tblRightMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
            tblRightMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34f));

            // Nhóm 1: Menu & Thực đơn (3 nút chia đều)
            Button btn1_1 = CreateActionButton("1. Menu Phân Loại Món Xôi\n(Xôi mặn, Xôi ngọt, Đồ uống)", Color.FromArgb(52, 152, 219));
            Button btn1_2 = CreateActionButton("2. Bảng Giá Topping Kèm Theo\n(Chả lụa, Trứng, Lạp xưởng...)", Color.FromArgb(52, 152, 219));
            Button btn1_3 = CreateActionButton("3. Chi Tiết Hộp Xôi & Chọn Topping\n(Tùy chỉnh hộp xôi theo sở thích)", Color.FromArgb(52, 152, 219));
            btn1_1.Click += (s, e) => new FormMenuThucDon(0).ShowDialog();
            btn1_2.Click += (s, e) => new FormMenuTopping().ShowDialog();
            btn1_3.Click += (s, e) => new FormChiTietHopXoi().ShowDialog();
            Panel grp1 = CreateSectionCard("PHẦN 1: MENU & THỰC ĐƠN (Khách hàng & Nhân viên)", Color.FromArgb(41, 128, 185), btn1_1, btn1_2, btn1_3);

            // Nhóm 2: Bán hàng & Đơn hàng
            Button btn2_1 = CreateActionButton("1. Tạo Đơn Hàng & Giỏ Hàng\n(Chọn xôi, topping, đồ uống)", Color.FromArgb(46, 204, 113));
            Button btn2_2 = CreateActionButton("2. Thanh Toán & In Hóa Đơn\n(Tính tiền, giảm giá, xuất bill)", Color.FromArgb(46, 204, 113));
            btn2_1.Click += (s, e) => new frmGioHang().ShowDialog();
            btn2_2.Click += (s, e) => new frmThanhToan().ShowDialog();
            Panel grp2 = CreateSectionCard("PHẦN 2: BÁN HÀNG & ĐƠN HÀNG (Nghiệp vụ tại quầy)", Color.FromArgb(39, 174, 96), btn2_1, btn2_2);

            // Nhóm 3: Quản trị & Báo cáo
            Button btn3_1 = CreateActionButton("1. Quản Lý Món Xôi & Topping\n(Thêm, sửa, xóa món, cập nhật giá)", Color.FromArgb(155, 89, 182));
            Button btn3_2 = CreateActionButton("2. Báo Cáo Doanh Thu & Lịch Sử\n(Thống kê đơn hàng theo ngày)", Color.FromArgb(155, 89, 182));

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
            Panel grp3 = CreateSectionCard("PHẦN 3: QUẢN TRỊ & BÁO CÁO (Quản lý & Doanh thu)", Color.FromArgb(142, 68, 173), btn3_1, btn3_2);

            tblRightMenu.Controls.Add(grp1, 0, 0);
            tblRightMenu.Controls.Add(grp2, 0, 1);
            tblRightMenu.Controls.Add(grp3, 0, 2);

            tblWrapper.Controls.Add(pnlLeftCard, 0, 0);
            tblWrapper.Controls.Add(tblRightMenu, 1, 0);

            this.Controls.Add(tblWrapper);
            this.Controls.Add(pnlHeader);
        }

        private Panel CreateSectionCard(string title, Color headerColor, params Button[] buttons)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 12),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 38,
                BackColor = headerColor,
                Padding = new Padding(14, 0, 14, 0)
            };

            Label lblTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlTop.Controls.Add(lblTitle);

            TableLayoutPanel tblButtons = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = buttons.Length,
                RowCount = 1,
                Padding = new Padding(12, 12, 12, 12),
                BackColor = Color.White
            };
            tblButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            float colPercent = 100f / buttons.Length;
            for (int i = 0; i < buttons.Length; i++)
            {
                tblButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, colPercent));
                int leftMargin = i == 0 ? 0 : 5;
                int rightMargin = i == buttons.Length - 1 ? 0 : 5;
                buttons[i].Margin = new Padding(leftMargin, 0, rightMargin, 0);
                tblButtons.Controls.Add(buttons[i], i, 0);
            }

            card.Controls.Add(tblButtons);
            card.Controls.Add(pnlTop);
            return card;
        }

        private Button CreateActionButton(string text, Color bgColor)
        {
            Button btn = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                BackColor = bgColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}