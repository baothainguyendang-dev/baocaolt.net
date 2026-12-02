
using System;
using System.Data;
using System.Windows.Forms;
using QuanLyBanXoi.BUS;

namespace QuanLyBanXoi.GUI
{
    public partial class frmGioHang : Form
    {
        private readonly MonXoiBUS _monBUS = new MonXoiBUS();
        private readonly ToppingBUS _toppingBUS = new ToppingBUS();
        private readonly HoaDonBUS _hoaDonBUS = new HoaDonBUS();

        private DataTable dtGioHang = new DataTable();

        public frmGioHang()
        {
            InitializeComponent();

            TaoBangGioHang();

            Load += frmGioHang_Load;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnThanhToan.Click += btnThanhToan_Click;
        }

        // Tạo bảng giỏ hàng
        private void TaoBangGioHang()
        {
            dtGioHang = new DataTable();

            dtGioHang.Columns.Add("MaMon", typeof(int));
            dtGioHang.Columns.Add("MaTopping", typeof(int));
            dtGioHang.Columns.Add("TenMon", typeof(string));
            dtGioHang.Columns.Add("TenTopping", typeof(string));
            dtGioHang.Columns.Add("DonGiaMon", typeof(decimal));
            dtGioHang.Columns.Add("DonGiaTopping", typeof(decimal));
            dtGioHang.Columns.Add("SoLuong", typeof(int));
            dtGioHang.Columns.Add("ThanhTien", typeof(decimal));

            dgvGioHang.AutoGenerateColumns = true;
            dgvGioHang.DataSource = dtGioHang;

            dgvGioHang.Columns["MaMon"].Visible = false;
            dgvGioHang.Columns["MaTopping"].Visible = false;

            dgvGioHang.Columns["TenMon"].HeaderText = "Tên món";
            dgvGioHang.Columns["TenTopping"].HeaderText = "Topping";
            dgvGioHang.Columns["DonGiaMon"].HeaderText = "Giá xôi";
            dgvGioHang.Columns["DonGiaTopping"].HeaderText = "Giá topping";
            dgvGioHang.Columns["SoLuong"].HeaderText = "Số lượng";
            dgvGioHang.Columns["ThanhTien"].HeaderText = "Thành tiền";

            dgvGioHang.Columns["DonGiaMon"].DefaultCellStyle.Format = "N0";
            dgvGioHang.Columns["DonGiaTopping"].DefaultCellStyle.Format = "N0";
            dgvGioHang.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
        }

        // Tải dữ liệu món xôi và topping
        private void frmGioHang_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable dtMon = _monBUS.LayDanhSachMon();
                DataTable dtTopping = _toppingBUS.LayDanhSachTopping();

                DataView viewMon = dtMon.DefaultView;
                viewMon.RowFilter = "[TrangThai] = 'Còn hàng'";

                cboMonXoi.DataSource = viewMon;
                cboMonXoi.DisplayMember = "TenMon";
                cboMonXoi.ValueMember = "MaMon";
                cboMonXoi.SelectedIndex = -1;

                DataView viewTopping = dtTopping.DefaultView;
                viewTopping.RowFilter = "[TrangThai] = 'Còn hàng'";

                cboTopping.DataSource = viewTopping;
                cboTopping.DisplayMember = "TenTopping";
                cboTopping.ValueMember = "MaTopping";
                cboTopping.SelectedIndex = -1;

                nudSoLuong.Minimum = 1;
                nudSoLuong.Maximum = 100;
                nudSoLuong.Value = 1;

                CapNhatTongTien();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải dữ liệu: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Thêm món vào giỏ hàng
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboMonXoi.SelectedIndex == -1 ||
                cboTopping.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn món xôi và topping!");
                return;
            }

            int maMon = Convert.ToInt32(cboMonXoi.SelectedValue);
            int maTopping = Convert.ToInt32(cboTopping.SelectedValue);

            DataRowView mon = (DataRowView)cboMonXoi.SelectedItem;
            DataRowView topping = (DataRowView)cboTopping.SelectedItem;

            string tenMon = mon["TenMon"].ToString();
            string tenTopping = topping["TenTopping"].ToString();

            decimal giaMon = Convert.ToDecimal(mon["DonGia"]);
            decimal giaTopping = Convert.ToDecimal(topping["DonGia"]);

            int soLuong = Convert.ToInt32(nudSoLuong.Value);

            DataRow dongCu = null;

            foreach (DataRow row in dtGioHang.Rows)
            {
                if (Convert.ToInt32(row["MaMon"]) == maMon &&
                    Convert.ToInt32(row["MaTopping"]) == maTopping)
                {
                    dongCu = row;
                    break;
                }
            }

            if (dongCu != null)
            {
                int soLuongMoi =
                    Convert.ToInt32(dongCu["SoLuong"]) + soLuong;

                dongCu["SoLuong"] = soLuongMoi;
                dongCu["ThanhTien"] =
                    (giaMon + giaTopping) * soLuongMoi;
            }
            else
            {
                decimal thanhTien = (giaMon + giaTopping) * soLuong;

                dtGioHang.Rows.Add(
                    maMon,
                    maTopping,
                    tenMon,
                    tenTopping,
                    giaMon,
                    giaTopping,
                    soLuong,
                    thanhTien);
            }

            CapNhatTongTien();

            MessageBox.Show("Đã thêm món vào giỏ hàng!");
        }

        // Sửa số lượng
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn món cần sửa!");
                return;
            }

            DataRowView row =
                dgvGioHang.CurrentRow.DataBoundItem as DataRowView;

            if (row == null) return;

            int soLuong = Convert.ToInt32(nudSoLuong.Value);

            decimal giaMon = Convert.ToDecimal(row["DonGiaMon"]);
            decimal giaTopping = Convert.ToDecimal(row["DonGiaTopping"]);

            row["SoLuong"] = soLuong;
            row["ThanhTien"] = (giaMon + giaTopping) * soLuong;

            CapNhatTongTien();

            MessageBox.Show("Đã cập nhật số lượng!");
        }

        // Xóa món
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn món cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn xóa món này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                DataRowView row =
                    dgvGioHang.CurrentRow.DataBoundItem as DataRowView;

                if (row != null)
                {
                    dtGioHang.Rows.Remove(row.Row);
                }

                CapNhatTongTien();
            }
        }

        // Làm mới lựa chọn
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            cboMonXoi.SelectedIndex = -1;
            cboTopping.SelectedIndex = -1;
            nudSoLuong.Value = 1;
        }

        // Cập nhật tổng tiền
        private void CapNhatTongTien()
        {
            decimal tongTien = 0;
            int tongSoLuong = 0;

            foreach (DataRow row in dtGioHang.Rows)
            {
                tongTien += Convert.ToDecimal(row["ThanhTien"]);
                tongSoLuong += Convert.ToInt32(row["SoLuong"]);
            }

            lblTongTien.Text =
                "TỔNG TIỀN: " + tongTien.ToString("N0") + " VNĐ";

            lblSoMon.Text =
                "SỐ MÓN: " + tongSoLuong;
        }

        // Thanh toán và lưu hóa đơn
        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (dtGioHang.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!");
                return;
            }

            string tenKhach =
                Microsoft.VisualBasic.Interaction.InputBox(
                    "Nhập tên khách hàng:",
                    "Thông tin khách hàng",
                    "Khách lẻ");

            if (string.IsNullOrWhiteSpace(tenKhach))
            {
                tenKhach = "Khách lẻ";
            }

            string ghiChu =
                Microsoft.VisualBasic.Interaction.InputBox(
                    "Nhập ghi chú:",
                    "Ghi chú hóa đơn",
                    "");

            var ketQua = _hoaDonBUS.ThanhToan(
                tenKhach,
                ghiChu,
                dtGioHang);

            if (ketQua.Success)
            {
                MessageBox.Show(
                    ketQua.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                dtGioHang.Clear();

                CapNhatTongTien();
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

        // Sự kiện tiêu đề
        private void lblTieuDe_Click(object sender, EventArgs e)
        {
        }
    }
}
