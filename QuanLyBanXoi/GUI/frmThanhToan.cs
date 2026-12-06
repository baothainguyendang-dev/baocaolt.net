using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using QuanLyBanXoi.BUS;

namespace QuanLyBanXoi.GUI
{
    public partial class frmThanhToan : Form
    {
        private readonly HoaDonBUS _hoaDonBUS = new HoaDonBUS();
        private DataTable _chiTiet;
        private decimal _tongTien = 0;

        public frmThanhToan()
        {
            InitializeComponent();
            ThemeHelper.ApplyTheme(this);

            btnXacNhan.Click += btnXacNhan_Click;
            btnHuy.Click += btnHuy_Click;
            txtTienKhachDua.TextChanged += txtTienKhachDua_TextChanged;

            dtpNgayThanhToan.Value = DateTime.Now;
        }

        public frmThanhToan(DataTable chiTiet) : this()
        {
            _chiTiet = chiTiet.Copy();

            TinhTongTien();

            lblTongTienValue.Text = _tongTien.ToString("N0") + " VNĐ";
        }

        private void TinhTongTien()
        {
            _tongTien = 0;

            if (_chiTiet == null)
                return;

            foreach (DataRow row in _chiTiet.Rows)
            {
                _tongTien += Convert.ToDecimal(row["ThanhTien"]);
            }
        }

        private void txtTienKhachDua_TextChanged(object sender, EventArgs e)
        {
            decimal tienKhachDua;

            if (decimal.TryParse(
                txtTienKhachDua.Text,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out tienKhachDua))
            {
                decimal tienThua = tienKhachDua - _tongTien;

                if (tienThua >= 0)
                {
                    lblTienThuaValue.Text =
                        tienThua.ToString("N0") + " VNĐ";
                }
                else
                {
                    lblTienThuaValue.Text =
                        "Thiếu " + Math.Abs(tienThua).ToString("N0") + " VNĐ";
                }
            }
            else
            {
                lblTienThuaValue.Text = "0 VNĐ";
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (_chiTiet == null || _chiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!");
                return;
            }

            string tenKhach = txtTenKhach.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenKhach))
                tenKhach = "Khách lẻ";

            decimal tienKhachDua;

            if (!decimal.TryParse(
                txtTienKhachDua.Text,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out tienKhachDua))
            {
                MessageBox.Show("Vui lòng nhập tiền khách đưa bằng số!");
                txtTienKhachDua.Focus();
                return;
            }

            if (tienKhachDua < _tongTien)
            {
                MessageBox.Show("Tiền khách đưa chưa đủ!");
                txtTienKhachDua.Focus();
                return;
            }

            string ghiChu = txtGhiChu.Text.Trim();

            DialogResult xacNhan = MessageBox.Show(
                "Tổng tiền: " + _tongTien.ToString("N0") + " VNĐ\n" +
                "Tiền khách đưa: " + tienKhachDua.ToString("N0") + " VNĐ\n" +
                "Tiền thừa: " + (tienKhachDua - _tongTien).ToString("N0") + " VNĐ\n\n" +
                "Bạn có chắc chắn muốn thanh toán?",
                "Xác nhận thanh toán",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
                return;

            var ketQua = _hoaDonBUS.ThanhToan(
                tenKhach,
                ghiChu,
                _chiTiet);

            if (ketQua.Success)
            {
                // Tạo mã vận đơn từ mã hóa đơn vừa được SQL tạo
                string maVanDon = "XOI" + ketQua.MaHD.ToString("D8");

                MessageBox.Show(
                    ketQua.Message +
                    "\n\nMÃ VẬN ĐƠN CỦA BẠN:\n" + maVanDon,
                    "Thanh toán thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Mở Form tra cứu và truyền mã vận đơn sang
                using (frmTraCuuDonHang frm =
                    new frmTraCuuDonHang(maVanDon))
                {
                    frm.ShowDialog(this);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(
                    ketQua.Message,
                    "Lỗi thanh toán",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}