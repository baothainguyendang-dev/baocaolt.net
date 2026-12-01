using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyBanXoi.BUS;
using QuanLyBanXoi.DTO;

namespace QuanLyBanXoi.GUI
{
    public class FormDangNhap : Form
    {
        private readonly TaiKhoanBUS _bus = new TaiKhoanBUS();
        private TextBox txtUser = new TextBox();
        private TextBox txtPass = new TextBox();
        private Button btnLogin = new Button();
        private Button btnExit = new Button();

        public FormDangNhap()
        {
            SetupLayout();
        }

        private void SetupLayout()
        {
            this.Text = "Đăng Nhập Hệ Thống - Quán Xôi Bà Béo";
            this.Size = new Size(420, 310);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Color.FromArgb(45, 52, 54) };
            Label lblTitle = new Label
            {
                Text = "QUÁN XÔI BÀ BÉO - ĐĂNG NHẬP",
                Dock = DockStyle.Fill,
                ForeColor = Color.Gold,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlHeader.Controls.Add(lblTitle);

            Label lblUser = new Label { Text = "Tên đăng nhập:", Location = new Point(45, 90), AutoSize = true, Font = new Font("Segoe UI", 10f) };
            txtUser.Location = new Point(45, 115);
            txtUser.Width = 310;
            txtUser.Font = new Font("Segoe UI", 11f);
            txtUser.Text = "admin"; // Điền sẵn để tiện test

            Label lblPass = new Label { Text = "Mật khẩu:", Location = new Point(45, 155), AutoSize = true, Font = new Font("Segoe UI", 10f) };
            txtPass.Location = new Point(45, 180);
            txtPass.Width = 310;
            txtPass.Font = new Font("Segoe UI", 11f);
            txtPass.PasswordChar = '●';
            txtPass.Text = "123";

            btnLogin.Text = "Đăng Nhập";
            btnLogin.Location = new Point(45, 225);
            btnLogin.Size = new Size(150, 38);
            btnLogin.BackColor = Color.FromArgb(243, 156, 18);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnLogin.Click += BtnLogin_Click;

            btnExit.Text = "Thoát";
            btnExit.Location = new Point(205, 225);
            btnExit.Size = new Size(150, 38);
            btnExit.BackColor = Color.FromArgb(149, 165, 166);
            btnExit.ForeColor = Color.White;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnExit.Click += (s, e) => Application.Exit();

            this.AcceptButton = btnLogin; // Cho phép nhấn Enter để đăng nhập
            this.Controls.AddRange(new Control[] { pnlHeader, lblUser, txtUser, lblPass, txtPass, btnLogin, btnExit });
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            try
            {
                TaiKhoanDTO? tk = _bus.DangNhap(txtUser.Text, txtPass.Text);
                if (tk != null)
                {
                    this.Hide();
                    FormMain frm = new FormMain(tk);
                    frm.FormClosed += (s, args) => this.Close();
                    frm.Show();
                }
                else
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}