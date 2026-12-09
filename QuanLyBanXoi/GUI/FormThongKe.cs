using System;
using System.Data;
using System.Windows.Forms;
using QuanLyBanXoi.BUS;

namespace QuanLyBanXoi.GUI
{
    public partial class FormThongKe : Form
    {
        private readonly ThongKeBUS _bus = new ThongKeBUS();

        public FormThongKe()
        {
            InitializeComponent();

            dtTu.Value = DateTime.Today.AddDays(-30);
            dtDen.Value = DateTime.Today;

            // Gắn sự kiện cho các control
            btnXem.Click += (s, e) => TaiDon();
            btnDuyet.Click += (s, e) => DoiTrangThai("Chờ duyệt", "Đã duyệt");
            btnHoanThanh.Click += (s, e) => DoiTrangThai("Đã duyệt", "Hoàn thành");
            btnHuy.Click += (s, e) => DoiTrangThai("Chờ duyệt", "Đã hủy");
            dgvDon.SelectionChanged += (s, e) => TaiChiTiet();
            Load += (s, e) => TaiDon();
        }

        private void TaiDon()
        {
            try
            {
                DataTable bang = _bus.LayHoaDon(dtTu.Value, dtDen.Value);
                dgvDon.DataSource = bang;
                lblTong.Text = $"Doanh thu: {_bus.TinhDoanhThu(bang):N0} đ";
                TaiChiTiet();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi");
            }
        }

        private void TaiChiTiet()
        {
            if (dgvDon.CurrentRow?.DataBoundItem is not DataRowView dong)
            {
                dgvChiTiet.DataSource = null;
                return;
            }
            try
            {
                dgvChiTiet.DataSource = _bus.LayChiTiet(Convert.ToInt32(dong["MaHD"]));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi");
            }
        }

        private void DoiTrangThai(string cu, string moi)
        {
            if (dgvDon.CurrentRow?.DataBoundItem is not DataRowView dong) return;
            try
            {
                if (!_bus.DoiTrangThai(Convert.ToInt32(dong["MaHD"]), cu, moi))
                    MessageBox.Show($"Chỉ áp dụng cho đơn đang '{cu}'.");
                TaiDon();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi");
            }
        }

        private void FormThongKe_Load(object sender, EventArgs e)
        {

        }
    }
}