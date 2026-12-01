using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyBanXoi.DTO;

namespace QuanLyBanXoi.GUI
{
    public class FormMain : Form
    {
        private readonly TaiKhoanDTO _taiKhoan;
        private Panel pnlSidebar = new Panel();
        private Panel pnlHeader = new Panel();
        private Panel pnlContent = new Panel();
        private Label lblHeaderTitle = new Label();
        private Form? activeForm = null;
        private Button? currentButton = null;

        // Bảng màu hiện đại
        private readonly Color clrSidebar = Color.FromArgb(30, 39, 46);
        private readonly Color clrSidebarHover = Color.FromArgb(47, 54, 64);
        private readonly Color clrAccent = Color.FromArgb(230, 126, 34); // Cam ấm áp
        private readonly Color clrHeader = Color.FromArgb(243, 156, 18); // Vàng nghệ

        public FormMain(TaiKhoanDTO tk)
        {
            _taiKhoan = tk;
            SetupLayout();

            if (_taiKhoan.Quyen == "Admin")
            {
                OpenChildForm(new FormQuanLyMon(), "QUẢN LÝ THỰC ĐƠN && TOPPING");
            }
            else
            {
                lblHeaderTitle.Text = "XIN CHÀO, " + _taiKhoan.HoTen.ToUpper();
            }
        }

        private void SetupLayout()
        {
            this.Text = "Hệ Thống Quản Lý - Quán Xôi Bà Béo";
            this.Size = new Size(1240, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 246, 250);

            // 1. Sidebar bên trái
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Width = 250;
            pnlSidebar.BackColor = clrSidebar;

            // Logo thương hiệu
            Panel pnlLogo = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.FromArgb(24, 30, 36) };
            Label lblLogo = new Label
            {
                Text = "🍚 QUÁN XÔI BÀ BÉO",
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(255, 211, 42),
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlLogo.Controls.Add(lblLogo);

            // Thẻ thông tin người dùng (Có Padding để không bị dính sát viền)
            Panel pnlUserCard = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = Color.FromArgb(39, 49, 58),
                Padding = new Padding(15, 10, 15, 10)
            };
            Label lblUserName = new Label
            {
                Text = "👤 " + _taiKhoan.HoTen,
                Dock = DockStyle.Top,
                Height = 28,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            Label lblUserRole = new Label
            {
                Text = _taiKhoan.Quyen == "Admin" ? "★ Quản trị viên (Admin)" : "● Nhân viên bán hàng",
                Dock = DockStyle.Fill,
                ForeColor = _taiKhoan.Quyen == "Admin" ? Color.FromArgb(46, 204, 113) : Color.FromArgb(52, 152, 219),
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlUserCard.Controls.Add(lblUserRole);
            pnlUserCard.Controls.Add(lblUserName);

            // Các nút điều hướng (Dùng && để WinForms hiển thị đúng dấu &)
            Button btnThongKe = CreateMenuButton("📊  Thống Kê && Lịch Sử");
            btnThongKe.Click += (s, e) => {
                ActivateButton(btnThongKe);
                MessageBox.Show("Chức năng của Thành viên 3 (Đang phát triển)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            Button btnQuanLyMon = CreateMenuButton("📋  Quản Lý Thực Đơn");
            btnQuanLyMon.Click += (s, e) => {
                ActivateButton(btnQuanLyMon);
                OpenChildForm(new FormQuanLyMon(), "QUẢN LÝ THỰC ĐƠN && TOPPING");
            };

            Button btnBanHang = CreateMenuButton("🛒  Bán Hàng && Lập Đơn");
            btnBanHang.Click += (s, e) => {
                ActivateButton(btnBanHang);
                MessageBox.Show("Chức năng của Thành viên 2 (Đang phát triển)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            if (_taiKhoan.Quyen != "Admin")
            {
                btnQuanLyMon.Enabled = false;
                btnQuanLyMon.ForeColor = Color.FromArgb(100, 110, 120);
            }
            else
            {
                ActivateButton(btnQuanLyMon);
            }

            // Nút dưới đáy
            Button btnDangXuat = CreateMenuButton("🔄  Đăng Xuất");
            btnDangXuat.Dock = DockStyle.Bottom;
            btnDangXuat.BackColor = Color.FromArgb(41, 128, 185);
            btnDangXuat.Click += (s, e) => {
                this.Hide();
                FormDangNhap frmLogin = new FormDangNhap();
                frmLogin.FormClosed += (sender, args) => this.Close();
                frmLogin.Show();
            };

            Button btnThoat = CreateMenuButton("✖  Thoát Ứng Dụng");
            btnThoat.Dock = DockStyle.Bottom;
            btnThoat.BackColor = Color.FromArgb(192, 57, 43);
            btnThoat.Click += (s, e) => Application.Exit();

            pnlSidebar.Controls.Add(btnThongKe);
            pnlSidebar.Controls.Add(btnQuanLyMon);
            pnlSidebar.Controls.Add(btnBanHang);
            pnlSidebar.Controls.Add(pnlUserCard);
            pnlSidebar.Controls.Add(pnlLogo);
            pnlSidebar.Controls.Add(btnDangXuat);
            pnlSidebar.Controls.Add(btnThoat);

            // 2. Header phía trên
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 62;
            pnlHeader.BackColor = clrHeader;

            lblHeaderTitle.Text = "HỆ THỐNG QUẢN LÝ QUÁN XÔI BÀ BÉO";
            lblHeaderTitle.Dock = DockStyle.Fill;
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Font = new Font("Segoe UI", 14.5f, FontStyle.Bold);
            lblHeaderTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblHeaderTitle.Padding = new Padding(25, 0, 0, 0);
            pnlHeader.Controls.Add(lblHeaderTitle);

            // 3. Vùng chứa nội dung chính (Có viền đệm xung quanh tạo cảm giác thoáng)
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.BackColor = Color.FromArgb(241, 242, 246);
            pnlContent.Padding = new Padding(12);

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlSidebar);
        }

        private Button CreateMenuButton(string text)
        {
            Button btn = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 54,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(236, 240, 241),
                BackColor = clrSidebar,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;

            // Hiệu ứng đổi màu khi di chuột qua
            btn.MouseEnter += (s, e) => {
                if (btn != currentButton && btn.Enabled && btn.Dock == DockStyle.Top)
                    btn.BackColor = clrSidebarHover;
            };
            btn.MouseLeave += (s, e) => {
                if (btn != currentButton && btn.Enabled && btn.Dock == DockStyle.Top)
                    btn.BackColor = clrSidebar;
            };

            return btn;
        }

        private void ActivateButton(Button btnSender)
        {
            if (currentButton != null && currentButton.Enabled)
            {
                currentButton.BackColor = clrSidebar;
            }
            currentButton = btnSender;
            currentButton.BackColor = clrAccent;
        }

        private void OpenChildForm(Form childForm, string title)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }
            activeForm = childForm;
            lblHeaderTitle.Text = title;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);
            childForm.Show();
        }
    }
}