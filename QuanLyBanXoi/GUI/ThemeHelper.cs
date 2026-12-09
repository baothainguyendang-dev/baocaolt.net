using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyBanXoi.GUI
{
    public static class ThemeHelper
    {
        // Bảng màu đồng bộ theo Trang Chủ Quán Xôi Bà Béo
        public static readonly Color BgCream = Color.FromArgb(253, 248, 242);      // Nền kem ấm
        public static readonly Color BrandBrown = Color.FromArgb(139, 69, 19);    // Nâu chủ đạo
        public static readonly Color ActionGreen = Color.FromArgb(39, 174, 96);   // Xanh lá (Đặt món / Thanh toán)
        public static readonly Color ActionBlue = Color.FromArgb(36, 132, 198);   // Xanh dương (Thêm / Tìm / Sửa)
        public static readonly Color ActionRed = Color.FromArgb(231, 76, 60);     // Đỏ cam (Xóa / Hủy)
        public static readonly Color BrickRed = Color.FromArgb(192, 57, 43);      // Đỏ gạch (Tiêu đề / Tổng tiền)
        public static readonly Color TextDark = Color.FromArgb(45, 35, 30);       // Chữ tối màu

        public static void ApplyTheme(Form form)
        {
            form.BackColor = BgCream;
            StyleControls(form.Controls);
        }

        private static void StyleControls(Control.ControlCollection controls)
        {
            foreach (Control ctrl in controls)
            {
                if (ctrl is GroupBox)
                {
                    GroupBox gb = (GroupBox)ctrl;
                    gb.ForeColor = BrandBrown;
                    gb.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    StyleControls(gb.Controls);
                }
                else if (ctrl is Panel)
                {
                    StyleControls(ctrl.Controls);
                }
                else if (ctrl is Label)
                {
                    Label lbl = (Label)ctrl;
                    string textUpper = lbl.Text.ToUpper();

                    // Tiêu đề lớn ở đầu form (GIỎ HÀNG BÁN XÔI, THANH TOÁN HÓA ĐƠN)
                    if (lbl.Font.Size >= 11.5F)
                    {
                        lbl.ForeColor = BrandBrown;
                        lbl.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
                    }
                    // Các nhãn hiển thị Tổng tiền nổi bật
                    else if (textUpper.Contains("TỔNG TIỀN"))
                    {
                        lbl.ForeColor = BrickRed;
                        lbl.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                    }
                    else
                    {
                        lbl.ForeColor = TextDark;
                        lbl.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
                    }
                }
                else if (ctrl is Button)
                {
                    StyleButton((Button)ctrl);
                }
                else if (ctrl is DataGridView)
                {
                    StyleDataGridView((DataGridView)ctrl);
                }
                else if (ctrl is TextBox || ctrl is ComboBox || ctrl is NumericUpDown || ctrl is DateTimePicker)
                {
                    ctrl.ForeColor = Color.Black;
                    ctrl.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
                }
            }
        }

        private static void StyleButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            string text = btn.Text.ToUpper();

            if (text.Contains("XÓA") || text.Contains("HỦY"))
            {
                btn.BackColor = ActionRed;
            }
            else if (text.Contains("THANH TOÁN") || text.Contains("XÁC NHẬN") || text.Contains("GỬI"))
            {
                btn.BackColor = ActionGreen;
            }
            else if (text.Contains("THÊM") || text.Contains("TÌM") || text.Contains("SỬA"))
            {
                btn.BackColor = ActionBlue;
            }
            else
            {
                btn.BackColor = BrandBrown;
            }
        }

        private static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.GridColor = Color.FromArgb(230, 220, 210);
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = BrandBrown;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersHeight = 35;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(253, 235, 208);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = BgCream;

            dgv.RowTemplate.Height = 30;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}