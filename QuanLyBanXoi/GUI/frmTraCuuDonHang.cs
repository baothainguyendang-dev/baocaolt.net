using System;
using System.Data;
using System.Windows.Forms;
using QuanLyBanXoi.BUS;

namespace QuanLyBanXoi.GUI
{
    public partial class frmTraCuuDonHang : Form
    {
        private readonly DonHangBUS _donHangBUS = new DonHangBUS();
        private readonly DanhGiaBUS _danhGiaBUS = new DanhGiaBUS();

        private int maHDHienTai = 0;

        // Constructor mặc định
        public frmTraCuuDonHang()
        {
            InitializeComponent();
            ThemeHelper.ApplyTheme(this);

            cboSoSao.Items.Clear();
            cboSoSao.Items.Add("1 sao - Rất không hài lòng");
            cboSoSao.Items.Add("2 sao - Không hài lòng");
            cboSoSao.Items.Add("3 sao - Bình thường");
            cboSoSao.Items.Add("4 sao - Hài lòng");
            cboSoSao.Items.Add("5 sao - Rất hài lòng");
            cboSoSao.SelectedIndex = 4;

            btnTimKiem.Click += btnTimKiem_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnGuiDanhGia.Click += btnGuiDanhGia_Click;
        }

        // Constructor nhận mã vận đơn từ Form thanh toán
        public frmTraCuuDonHang(string maVanDon) : this()
        {
            txtMaHD.Text = maVanDon;
            TimKiemDonHang(maVanDon);
        }

        // Tìm kiếm đơn hàng
        private void TimKiemDonHang(string maVanDon)
        {
            try
            {
                DataTable dt = _donHangBUS.TraCuuDonHang(maVanDon);

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy đơn hàng!");
                    return;
                }

                DataRow row = dt.Rows[0];

                maHDHienTai = Convert.ToInt32(row["MaHD"]);

                // Giữ lại chữ tiêu đề trước khi nối dữ liệu từ SQL
                lblMaHDValue.Text = "Mã hóa đơn: " + row["MaVanDon"].ToString();
                lblTenKhach.Text = "Khách hàng: " + row["TenKhach"].ToString();

                lblNgayLap.Text = "Ngày lập: " +
                    Convert.ToDateTime(row["NgayLap"])
                    .ToString("dd/MM/yyyy HH:mm");

                lblTongTien.Text = "Tổng tiền: " +
                    Convert.ToDecimal(row["TongTien"])
                    .ToString("N0") + " VNĐ";

                lblGhiChu.Text = "Ghi chú: " +
                    (row["GhiChu"] == DBNull.Value || string.IsNullOrWhiteSpace(row["GhiChu"].ToString())
                    ? "Không có"
                    : row["GhiChu"].ToString());

                dgvChiTiet.DataSource =
                    _donHangBUS.LayChiTietDonHang(maHDHienTai);

                // Việt hóa tên cột và định dạng tiền bảng chi tiết
                if (dgvChiTiet.Columns.Count > 0)
                {
                    if (dgvChiTiet.Columns.Contains("MaMon"))
                        dgvChiTiet.Columns["MaMon"].HeaderText = "Mã món";
                    if (dgvChiTiet.Columns.Contains("TenMon"))
                        dgvChiTiet.Columns["TenMon"].HeaderText = "Tên món";
                    if (dgvChiTiet.Columns.Contains("SoLuong"))
                        dgvChiTiet.Columns["SoLuong"].HeaderText = "Số lượng";
                    if (dgvChiTiet.Columns.Contains("Topping"))
                        dgvChiTiet.Columns["Topping"].HeaderText = "Topping";
                    if (dgvChiTiet.Columns.Contains("ThanhTien"))
                    {
                        dgvChiTiet.Columns["ThanhTien"].HeaderText = "Thành tiền";
                        dgvChiTiet.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                    }
                }

                btnGuiDanhGia.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tra cứu đơn hàng: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Nút tìm kiếm
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string maVanDon = txtMaHD.Text.Trim();

            if (string.IsNullOrWhiteSpace(maVanDon))
            {
                MessageBox.Show("Vui lòng nhập mã vận đơn!");
                txtMaHD.Focus();
                return;
            }

            TimKiemDonHang(maVanDon);
        }

        // Nút gửi đánh giá
        private void btnGuiDanhGia_Click(object sender, EventArgs e)
        {
            if (maHDHienTai <= 0)
            {
                MessageBox.Show("Vui lòng tìm kiếm đơn hàng trước!");
                return;
            }

            if (cboSoSao.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn số sao!");
                return;
            }

            int soSao = cboSoSao.SelectedIndex + 1;
            string nhanXet = txtNhanXet.Text.Trim();

            try
            {
                var ketQua = _danhGiaBUS.GuiDanhGia(
                    maHDHienTai,
                    soSao,
                    nhanXet);

                MessageBox.Show(
                    ketQua.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    ketQua.Success
                        ? MessageBoxIcon.Information
                        : MessageBoxIcon.Warning);

                if (ketQua.Success)
                {
                    btnGuiDanhGia.Enabled = false;
                    txtNhanXet.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi đánh giá: " + ex.Message);
            }
        }

        // Nút làm mới (giữ nguyên tiêu đề thay vì xóa trắng)
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            maHDHienTai = 0;

            txtMaHD.Clear();
            txtNhanXet.Clear();

            lblMaHDValue.Text = "Mã hóa đơn:";
            lblTenKhach.Text = "Khách hàng:";
            lblNgayLap.Text = "Ngày lập:";
            lblTongTien.Text = "Tổng tiền:";
            lblGhiChu.Text = "Ghi chú:";

            dgvChiTiet.DataSource = null;

            cboSoSao.SelectedIndex = 4;
            btnGuiDanhGia.Enabled = true;

            txtMaHD.Focus();
        }
    }
}