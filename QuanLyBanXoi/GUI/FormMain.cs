
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QuanLyBanXoi.DTO;

namespace QuanLyBanXoi.GUI
{
    public partial class FormMain : Form
    {
        private readonly string _hoTen;
        private readonly string _quyen;

        public FormMain() : this("Đỗ Quang Toàn (Chủ Quán)", "Admin")
        {
        }

        public FormMain(TaiKhoanDTO tk) : this(
            tk?.HoTen ?? tk?.TenDangNhap ?? "Nhân viên",
            tk?.Quyen ?? "NhanVien")
        {
        }

        public FormMain(string hoTen, string quyen)
        {
            _hoTen = string.IsNullOrWhiteSpace(hoTen) ? "Nhân viên" : hoTen;
            _quyen = string.IsNullOrWhiteSpace(quyen) ? "NhanVien" : quyen;

            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "HỆ THỐNG QUẢN LÝ QUÁN XÔI BÀ BÉO - TRANG CHỦ";
            this.Size = new Size(1220, 730);
            this.MinimumSize = new Size(1080, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(250, 246, 238);

            // HEADER
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.FromArgb(139, 69, 19),
                Padding = new Padding(24, 0, 24, 0)
            };

            Label lblBrand = new Label
            {
                Text = "🌼 QUÁN XÔI BÀ BÉO - QUẢN LÝ BÁN HÀNG",
                Dock = DockStyle.Left,
                Width = 560,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Button btnDangXuat = new Button
            {
                Text = "Đăng xuất",
                Dock = DockStyle.Right,
                Width = 110,
                Margin = new Padding(12, 16, 0, 16),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
               
             
                OpenChildForm(new FormThongKe(), "THỐNG KÊ && LỊCH SỬ");
            };

            btnDangXuat.FlatAppearance.BorderSize = 0;

            btnDangXuat.Click += (s, e) =>
            {
                if (MessageBox.Show(
                    "Bạn có chắc muốn đăng xuất khỏi hệ thống?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this.Hide();

                    using (FormDangNhap frmLogin = new FormDangNhap())
                    {
                        frmLogin.ShowDialog();
                    }

                    if (!this.IsDisposed)
                    {
                        this.Close();
                    }
                }
            };

            Label lblUser = new Label
            {
                Text = $"👤 {_hoTen}\n({_quyen})",
                Dock = DockStyle.Right,
                Width = 260,
                ForeColor = Color.FromArgb(255, 243, 205),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 12, 0)
            };

            pnlHeader.Controls.Add(lblBrand);
            pnlHeader.Controls.Add(lblUser);
            pnlHeader.Controls.Add(btnDangXuat);

            // MAIN CONTENT
            TableLayoutPanel tblBody = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(22, 18, 22, 18),
                BackColor = Color.FromArgb(250, 246, 238)
            };

            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66f));
            tblBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            // POSTER
            Panel pnlPoster = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 14, 0),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(18)
            };

            Label lblWelcome = new Label
            {
                Text = "XIN CHÀO QUÝ KHÁCH!",
                Dock = DockStyle.Top,
                Height = 36,
                Font = new Font("Segoe UI", 14.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(192, 57, 43),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblSubWelcome = new Label
            {
                Text = "Chúc quý khách một ngày mới ấm bụng, ngon miệng",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Italic),
                ForeColor = Color.DimGray,
                TextAlign = ContentAlignment.TopCenter
            };

            Label lblSlogan = new Label
            {
                Text = "✦ HƯƠNG VỊ XÔI TRUYỀN THỐNG VIỆT ✦",
                Dock = DockStyle.Bottom,
                Height = 34,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(139, 69, 19),
                TextAlign = ContentAlignment.MiddleCenter
            };

            PictureBox picBanner = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Padding = new Padding(6)
            };

            string bannerPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Images",
                "banner.png");

            if (!File.Exists(bannerPath))
            {
                bannerPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "Images",
                    "banner.png");
            }

            if (File.Exists(bannerPath))
            {
                picBanner.Image = Image.FromFile(bannerPath);
            }

            pnlPoster.Controls.Add(picBanner);
            pnlPoster.Controls.Add(lblSlogan);
            pnlPoster.Controls.Add(lblSubWelcome);
            pnlPoster.Controls.Add(lblWelcome);

            // MENU
            TableLayoutPanel tblMenu = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.FromArgb(250, 246, 238)
            };

            tblMenu.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100f));

            tblMenu.RowStyles.Add(
                new RowStyle(SizeType.Percent, 33.33f));

            tblMenu.RowStyles.Add(
                new RowStyle(SizeType.Percent, 33.33f));

            tblMenu.RowStyles.Add(
                new RowStyle(SizeType.Percent, 33.34f));

            // PHẦN 1
            Panel grp1 = CreateSectionGroup(
                "PHẦN 1: MENU THỰC ĐƠN (Khách hàng / Nhân viên)",
                Color.FromArgb(41, 128, 185));

            TableLayoutPanel grid1 = CreateButtonGrid(3);

            grid1.Controls.Add(CreateMenuButton(
                "1. Menu Phân Loại Món Xôi\n(Xôi mặn, Xôi ngọt, Đồ uống)",
                Color.FromArgb(52, 152, 219),
                () => MoFormCon(() => new FormMenuThucDon())), 0, 0);

            grid1.Controls.Add(CreateMenuButton(
                "2. Bảng Giá Topping Kèm Theo\n(Chả lụa, Trứng, Lạp xưởng...)",
                Color.FromArgb(52, 152, 219),
                () => MoFormCon(() => new FormMenuTopping())), 1, 0);

            grid1.Controls.Add(CreateMenuButton(
                "3. Chi Tiết Hộp Xôi Chọn Topping\n(Tùy chỉnh hộp xôi theo sở thích)",
                Color.FromArgb(41, 128, 185),
                () => MoFormCon(() => new FormChiTietHopXoi())), 2, 0);

            grp1.Controls.Add(grid1);
            grid1.BringToFront();

            // PHẦN 2
            Panel grp2 = CreateSectionGroup(
                "PHẦN 2: ĐẶT MÓN & THANH TOÁN (Phục vụ tại quầy)",
                Color.FromArgb(39, 174, 96));

            TableLayoutPanel grid2 = CreateButtonGrid(3);

            grid2.Controls.Add(CreateMenuButton(
                "1. Giỏ Hàng & Tùy Chỉnh Đơn Hàng\n(Xem món đã chọn, thêm/bớt số lượng)",
                Color.FromArgb(46, 204, 113),
                () => MoFormCon(() => new frmGioHang())), 0, 0);

            grid2.Controls.Add(CreateMenuButton(
                "2. Thanh Toán In Hóa Đơn\n(Tính tiền, giảm giá, xuất bill)",
                Color.FromArgb(39, 174, 96),
                () => MoFormCon(() => new frmThanhToan())), 1, 0);

            // ĐÃ SỬA: GỌI ĐÚNG frmTraCuuDonHang
            grid2.Controls.Add(CreateMenuButton(
                "3. Tra Cứu & Đánh Giá Đơn Hàng\n(Xem lịch sử đơn, gửi phản hồi)",
                Color.FromArgb(22, 160, 133),
                () => MoFormCon(() => new frmTraCuuDonHang())), 2, 0);

            grp2.Controls.Add(grid2);
            grid2.BringToFront();

            // PHẦN 3
            Panel grp3 = CreateSectionGroup(
                "PHẦN 3: QUẢN LÝ & BÁO CÁO (Quản trị / Doanh thu)",
                Color.FromArgb(142, 68, 173));

            TableLayoutPanel grid3 = CreateButtonGrid(2);

            Button btnQLMon = CreateMenuButton(
                "1. Quản Lý Món Xôi Topping\n(Thêm, sửa, xóa món, cập nhật giá)",
                Color.FromArgb(155, 89, 182),
                () => MoFormCon(() => new FormQuanLyMon()));

            Button btnThongKe = CreateMenuButton(
                "2. Báo Cáo Doanh Thu Lịch Sử\n(Thống kê đơn hàng theo ngày)",
                Color.FromArgb(142, 68, 173),
                () => MoFormCon(() => new FormThongKe()));

            if (!_quyen.Equals(
                "Admin",
                StringComparison.OrdinalIgnoreCase))
            {
                btnQLMon.Enabled = false;
                btnQLMon.BackColor = Color.Silver;

                btnThongKe.Enabled = false;
                btnThongKe.BackColor = Color.Silver;
            }
            grid3.Controls.Add(btnQLMon, 0, 0);
            grid3.Controls.Add(btnThongKe, 1, 0);

            grp3.Controls.Add(grid3);
            grid3.BringToFront();

            tblMenu.Controls.Add(grp1, 0, 0);
            tblMenu.Controls.Add(grp2, 0, 1);
            tblMenu.Controls.Add(grp3, 0, 2);
            AddButtonsToCard(col3, btn3_1, btn3_2);

            tblBody.Controls.Add(pnlPoster, 0, 0);
            tblBody.Controls.Add(tblMenu, 1, 0);

            this.Controls.Add(tblBody);
            this.Controls.Add(pnlHeader);

            this.FormClosed += (s, e) =>
            {
                if (Application.OpenForms.Count == 0)
                {
                    Application.Exit();
                }
            };
        }

        private Panel CreateSectionGroup(
            string title,
            Color titleColor)
        {
            Panel pnl = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 12),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(12, 8, 12, 12)
            };

            Label lblTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = titleColor,
                TextAlign = ContentAlignment.MiddleLeft
            };

            pnl.Controls.Add(lblTitle);

            return pnl;
        }

        private TableLayoutPanel CreateButtonGrid(int columnCount)
        {
            TableLayoutPanel grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = columnCount,
                RowCount = 1,
                Padding = new Padding(0, 4, 0, 0)
            };

            float pct = 100f / columnCount;

            for (int i = 0; i < columnCount; i++)
            {
                grid.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, pct));
            }

            grid.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100f));

            return grid;
        }

        private Button CreateMenuButton(
            string text,
            Color bgColor,
            Action onClick)
        {
            Button btn = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                Margin = new Padding(6),
                BackColor = bgColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => onClick();

            return btn;
        }

        private void MoFormCon(Func<Form> formFactory)
        {
            try
            {
                using (Form frm = formFactory())
                {
                    frm.StartPosition = FormStartPosition.CenterParent;
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể mở chức năng này:\n" + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
