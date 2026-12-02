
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

        // Bảng màu
        private readonly Color clrSidebar = Color.FromArgb(30, 39, 46);
        private readonly Color clrSidebarHover = Color.FromArgb(47, 54, 64);
        private readonly Color clrAccent = Color.FromArgb(230, 126, 34);
        private readonly Color clrHeader = Color.FromArgb(243, 156, 18);

        public FormMain(TaiKhoanDTO tk)
        {
            _taiKhoan = tk;
            SetupLayout();

            if (_taiKhoan.Quyen == "Admin")
            {
                OpenChildForm(
                    new FormQuanLyMon(),
                    "QUẢN LÝ THỰC ĐƠN & TOPPING"
                );
            }
            else
            {
                lblHeaderTitle.Text = "HỆ THỐNG BÁN HÀNG QUÁN XÔI BÀ BÉO";
            }
        }

        private void SetupLayout()
        {
            this.Text = "Hệ Thống Quản Lý - Quán Xôi Bà Béo";
            this.Size = new Size(1260, 760);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 246, 250);

            // 1. Sidebar bên trái (Chỉ giữ Logo và Menu cho gọn)
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Width = 260;
            pnlSidebar.BackColor = clrSidebar;

            Panel pnlLogo = new Panel { Dock = DockStyle.Top, Height = 85, BackColor = Color.FromArgb(24, 30, 36) };
            Label lblLogo = new Label
            {
                Text = "🍚 QUÁN XÔI BÀ BÉO",
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(255, 211, 42),
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlLogo.Controls.Add(lblLogo);

            // Các nút điều hướng
            Button btnThongKe = CreateMenuButton("📊  Thống Kê && Lịch Sử");

            btnThongKe.Click += (s, e) =>
            {
                ActivateButton(btnThongKe);

                MessageBox.Show(
                    "Chức năng của Thành viên 3 (Đang phát triển)!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            };

            // Quản lý thực đơn
            Button btnQuanLyMon = CreateMenuButton("📋  Quản Lý Thực Đơn");

            btnQuanLyMon.Click += (s, e) =>
            {
                ActivateButton(btnQuanLyMon);

                OpenChildForm(
                    new FormQuanLyMon(),
                    "QUẢN LÝ THỰC ĐƠN & TOPPING"
                );
            };

            // Bán hàng và lập đơn
            Button btnBanHang = CreateMenuButton("🛒  Bán Hàng && Lập Đơn");

            btnBanHang.Click += (s, e) =>
            {
                ActivateButton(btnBanHang);
               OpenChildForm(new frmGioHang(), "BÁN HÀNG && LẬP ĐƠN");
            };

            // Phân quyền
            if (_taiKhoan.Quyen != "Admin")
            {
                btnQuanLyMon.Enabled = false;
                btnQuanLyMon.ForeColor = Color.FromArgb(100, 110, 120);
            }
            else
            {
                ActivateButton(btnQuanLyMon);
            }

            // Đăng xuất
            Button btnDangXuat = CreateMenuButton("🔄  Đăng Xuất");
            btnDangXuat.Dock = DockStyle.Bottom;
            btnDangXuat.BackColor = Color.FromArgb(41, 128, 185);

            btnDangXuat.Click += (s, e) =>
            {
                this.Hide();

                FormDangNhap frmLogin = new FormDangNhap();

                frmLogin.FormClosed += (sender, args) => this.Close();

                frmLogin.Show();
            };

            // Thoát
            Button btnThoat = CreateMenuButton("✖  Thoát Ứng Dụng");
            btnThoat.Dock = DockStyle.Bottom;
            btnThoat.BackColor = Color.FromArgb(192, 57, 43);

            btnThoat.Click += (s, e) => Application.Exit();

            // Thêm điều khiển vào Sidebar
            pnlSidebar.Controls.Add(btnThongKe);
            pnlSidebar.Controls.Add(btnQuanLyMon);
            pnlSidebar.Controls.Add(btnBanHang);
            pnlSidebar.Controls.Add(pnlLogo);
            pnlSidebar.Controls.Add(btnDangXuat);
            pnlSidebar.Controls.Add(btnThoat);

            // 2. Header phía trên (Chứa Tiêu đề bên trái + Thông tin User ở góc trên bên phải)
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 68;
            pnlHeader.BackColor = clrHeader;

            // Thẻ thông tin User nằm góc trên bên phải
            Panel pnlUserTopRight = new Panel
            {
                Dock = DockStyle.Right,
                Width = 310,
                BackColor = Color.FromArgb(211, 132, 10), // Nền vàng cam đậm hơn nhẹ để nổi bật
                Padding = new Padding(10, 8, 18, 8)
            };

            Label lblUserName = new Label
            {
                Text = "👤 " + _taiKhoan.HoTen,
                Dock = DockStyle.Top,
                Height = 28,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            };

            Label lblUserRole = new Label
            {
                Text = _taiKhoan.Quyen == "Admin" ? "★ Quản trị viên (Admin)" : "● Nhân viên bán hàng",
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(255, 248, 220),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            };

            pnlUserTopRight.Controls.Add(lblUserRole);
            pnlUserTopRight.Controls.Add(lblUserName);

            // Tiêu đề chức năng bên trái Header
            lblHeaderTitle.Text = "HỆ THỐNG QUẢN LÝ QUÁN XÔI BÀ BÉO";
            lblHeaderTitle.Dock = DockStyle.Fill;
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Font = new Font("Segoe UI", 14.5f, FontStyle.Bold);
            lblHeaderTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblHeaderTitle.Padding = new Padding(22, 0, 0, 0);

            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(pnlUserTopRight);

            // 3. Vùng chứa nội dung chính
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.BackColor = Color.FromArgb(241, 242, 246);
            pnlContent.Padding = new Padding(12);

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlSidebar);
        }

        // Tạo nút menu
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
                Padding = new Padding(16, 0, 0, 0),
                Cursor = Cursors.Hand
            };

            btn.FlatAppearance.BorderSize = 0;

            btn.MouseEnter += (s, e) => {
                if (btn != currentButton && btn.Enabled && btn.Dock == DockStyle.Top)
                    btn.BackColor = clrSidebarHover;
            };

            btn.MouseLeave += (s, e) =>
            {
                if (btn != currentButton && btn.Enabled && btn.Dock == DockStyle.Top)
                    btn.BackColor = clrSidebar;
            };

            return btn;
        }

        // Đổi màu nút được chọn
        private void ActivateButton(Button btnSender)
        {
            if (currentButton != null && currentButton.Enabled)
            {
                currentButton.BackColor = clrSidebar;
            }

            currentButton = btnSender;
            currentButton.BackColor = clrAccent;
        }

        // Mở Form con trong vùng nội dung
        private void OpenChildForm(Form childForm, string title)
        {
            if (activeForm != null)
            {
                activeForm.Close();
                activeForm.Dispose();
            }

            activeForm = childForm;

            lblHeaderTitle.Text = title;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);

            childForm.Show();
            childForm.BringToFront();
        }
    }
}
 