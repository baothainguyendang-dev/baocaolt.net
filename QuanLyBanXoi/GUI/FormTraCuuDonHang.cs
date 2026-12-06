using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyBanXoi.GUI
{
    public class FormTraCuuDonHang : Form
    {
        public FormTraCuuDonHang()
        {
            this.Text = "Tra Cứu & Đánh Giá Đơn Hàng";
            this.Size = new Size(760, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(250, 246, 238);

            Label lbl = new Label
            {
                Text = "CHỨC NĂNG TRA CỨU & ĐÁNH GIÁ ĐƠN HÀNG\n(Đang được thành viên nhóm phát triển)",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.FromArgb(139, 69, 19),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lbl);
        }
    }
}