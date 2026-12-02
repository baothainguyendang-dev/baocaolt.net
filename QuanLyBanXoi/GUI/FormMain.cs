using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyBanXoi.DTO;

namespace QuanLyBanXoi.GUI
{
    public class FormMain : Form
    {
        private readonly TaiKhoanDTO _taiKhoan;

        // Bảng màu chủ đề Quán Xôi
        private readonly Color clrHeader = Color.FromArgb(93, 53, 30);      // Nâu trầm
        private readonly Color clrBg = Color.FromArgb(245, 241, 235);       // Nền kem nhẹ
        private readonly Color clrCol1 = Color.FromArgb(41, 128, 185);      // Xanh dương (Người 1)
        private readonly Color clrCol2 = Color.FromArgb(39, 174, 96);       // Xanh lá (Người 2)
        private readonly Color clrCol3 = Color.FromArgb(142, 68, 173);      // Tím (Người 3)

        public FormMain(TaiKhoanDTO tk)
        {
            _taiKhoan = tk;
            SetupDashboardLayout();
        }

        private void SetupDashboardLayout()
        {
            this.Text = "HỆ THỐNG QUẢN LÝ QUÁN XÔI BÀ BÉO (TRANG CHỦ)";
            this.Size = new Size(1240, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = clrBg;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // 1. THANH HEADER PHÍA TRÊN
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 72,
                BackColor = clrHeader,
                Padding = new Padding(25, 0, 25, 0)
            };

            Label lblTitle = new Label
            {
                Text = "🍚 QUẢN LÝ QUÁN XÔI BÀ BÉO",
                Dock = DockStyle.Left,
                AutoSize = false,
                Width = 480,
                ForeColor = Color.FromArgb(255, 211, 42),
                Font = new Font("Segoe UI", 17f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Button btnDangXuat = new Button
            {
                Text = "Đăng xuất",
                Width = 105,
                Height = 36,
                Location = new Point(1095, 18),
                BackColor = Color.FromArgb(192, 57, 43),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.Click += (s, e) =>
            {
                this.Hide();
                FormDangNhap frmLogin = new FormDangNhap();
                frmLogin.FormClosed += (sender, args) => this.Close();
                frmLogin.Show();
            };

            string tenQuyen = _taiKhoan.Quyen == "Admin" ? "Quản lý" : "Nhân viên";
            Label lblUser = new Label
            {
                Text = $"Xin chào: {_taiKhoan.HoTen} ({tenQuyen})",
                AutoSize = false,
                Width = 530,
                Height = 36,
                Location = new Point(550, 18),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            };

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblUser);
            pnlHeader.Controls.Add(btnDangXuat);

            // 2. KHU VỰC 3 CỘT CHỨC NĂNG (CHIA THEO BẢNG PHÂN CÔNG 3 NGƯỜI)
            TableLayoutPanel tblCards = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(25, 35, 25, 45),
                BackColor = clrBg
            };
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));

            // --- CỘT 1: NGƯỜI 1 (NHÓM TRƯỞNG) ---
            Panel card1 = CreateGroupCard("PHẦN 1: THỰC ĐƠN && TOPPING\n(Người 1 - Nhóm trưởng)");
            Button btn1_1 = CreateActionButton("1. Menu Phân loại Món Xôi", clrCol1);
            Button btn1_2 = CreateActionButton("2. Danh mục Topping Ăn kèm", clrCol1);
            Button btn1_3 = CreateActionButton("3. Cấu hình && Thông tin Quán", clrCol1);

            btn1_1.Click += (s, e) => OpenModule(new FormMenuThucDon(0), "BẢNG MENU PHÂN LOẠI MÓN XÔI VÀ ĐỒ UỐNG");
            btn1_2.Click += (s, e) => OpenModule(new FormMenuTopping(), "DANH MỤC TOPPING ĂN KÈM");
            btn1_3.Click += (s, e) => MessageBox.Show(
                "HỆ THỐNG QUẢN LÝ BÁN XÔI BÀ BÉO\n" +
                "- Kiến trúc: 3-Tier (DTO - DAL - BUS - GUI)\n" +
                "- Công nghệ: C# WinForms (.NET) & SQL Server\n" +
                "- Nhóm thực hiện: Đỗ Quang Toàn, Nguyễn Công Tuấn Anh, Nguyễn Đặng Bảo Thái",
                "Thông tin Hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Information);

            AddButtonsToCard(card1, btn1_1, btn1_2, btn1_3);

            // --- CỘT 2: NGƯỜI 2 (GIỎ HÀNG & THANH TOÁN) ---
            Panel card2 = CreateGroupCard("PHẦN 2: BÁN HÀNG && ĐƠN HÀNG\n(Người 2)");
            Button btn2_1 = CreateActionButton("1. Giỏ hàng (Chọn Xôi + Topping)", clrCol2);
            Button btn2_2 = CreateActionButton("2. Thanh toán (Checkout) Lập đơn", clrCol2);
            Button btn2_3 = CreateActionButton("3. Tra cứu Đơn hàng đã bán", clrCol2);

            btn2_1.Click += (s, e) => OpenModule(new frmGioHang(), "GIỎ HÀNG & LẬP ĐƠN BÁN XÔI");
            btn2_2.Click += (s, e) => OpenModule(new frmGioHang(), "THANH TOÁN HÓA ĐƠN (CHECKOUT)");
            btn2_3.Click += (s, e) => OpenModule(new frmGioHang(), "TRA CỨU ĐƠN HÀNG");

            AddButtonsToCard(card2, btn2_1, btn2_2, btn2_3);

            // --- CỘT 3: NGƯỜI 3 (ADMIN & THỐNG KÊ) ---
            Panel card3 = CreateGroupCard("PHẦN 3: QUẢN TRỊ && BÁO CÁO\n(Người 3)");
            Button btn3_1 = CreateActionButton("1. Quản lý Món Xôi && Topping", clrCol3);
            Button btn3_2 = CreateActionButton("2. Duyệt Trạng thái Đơn hàng", clrCol3);
            Button btn3_3 = CreateActionButton("3. Báo cáo Thống kê Doanh thu", clrCol3);

            if (_taiKhoan.Quyen != "Admin")
            {
                btn3_1.Enabled = false;
                btn3_1.BackColor = Color.Gray;
            }

            btn3_1.Click += (s, e) => OpenModule(new FormQuanLyMon(), "QUẢN LÝ MÓN XÔI & TOPPING (ADMIN)");
            btn3_2.Click += (s, e) => MessageBox.Show("Chức năng Duyệt trạng thái đơn hàng (Người 3 đang hoàn thiện)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btn3_3.Click += (s, e) => MessageBox.Show("Chức năng Thống kê doanh thu (Người 3 đang hoàn thiện)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            AddButtonsToCard(card3, btn3_1, btn3_2, btn3_3);

            tblCards.Controls.Add(card1, 0, 0);
            tblCards.Controls.Add(card2, 1, 0);
            tblCards.Controls.Add(card3, 2, 0);

            this.Controls.Add(tblCards);
            this.Controls.Add(pnlHeader);
        }

        private Panel CreateGroupCard(string headerText)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(12, 0, 12, 0),
                Padding = new Padding(22, 20, 22, 20)
            };

            Label lblCardHeader = new Label
            {
                Text = headerText,
                Dock = DockStyle.Top,
                Height = 62,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                TextAlign = ContentAlignment.TopLeft
            };

            card.Controls.Add(lblCardHeader);
            return card;
        }

        private Button CreateActionButton(string text, Color bgColor)
        {
            Button btn = new Button
            {
                Text = text,
                Height = 56,
                Dock = DockStyle.Top,
                BackColor = bgColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void AddButtonsToCard(Panel card, Button b1, Button b2, Button b3)
        {
            Control lblHeader = card.Controls[0];
            card.Controls.Clear();

            Panel spacer1 = new Panel { Dock = DockStyle.Top, Height = 22 };
            Panel spacer2 = new Panel { Dock = DockStyle.Top, Height = 22 };
            Panel spacerTop = new Panel { Dock = DockStyle.Top, Height = 12 };

            card.Controls.Add(b3);
            card.Controls.Add(spacer2);
            card.Controls.Add(b2);
            card.Controls.Add(spacer1);
            card.Controls.Add(b1);
            card.Controls.Add(spacerTop);
            card.Controls.Add(lblHeader);
        }

        private void OpenModule(Form frm, string title)
        {
            frm.Text = title;
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.FormBorderStyle = FormBorderStyle.FixedDialog;
            frm.MaximizeBox = false;
            frm.Size = new Size(1050, 640);
            frm.ShowDialog(this);
        }
    }
<<<<<<< HEAD
}
=======
}
 
>>>>>>> e4a5affc22c28e6d8129256711656f31db5dd4db
