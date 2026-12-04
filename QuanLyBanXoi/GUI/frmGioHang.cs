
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
            dgvGioHang.Columns["DonGiaMon"].HeaderText = "Giá món";
            dgvGioHang.Columns["DonGiaTopping"].HeaderText = "Giá topping";
            dgvGioHang.Columns["SoLuong"].HeaderText = "Số lượng";
            dgvGioHang.Columns["ThanhTien"].HeaderText = "Thành tiền";

            dgvGioHang.Columns["DonGiaMon"].DefaultCellStyle.Format = "N0";
            dgvGioHang.Columns["DonGiaTopping"].DefaultCellStyle.Format = "N0";
            dgvGioHang.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
        }

        // Kiểm tra một món có phải nước uống không
        private bool LaNuocUong(DataRow row)
        {
            string loai = row["LoaiMon"].ToString().ToLower();
            string ten = row["TenMon"].ToString().ToLower();

            if (loai.Contains("nước") ||
                loai.Contains("nuoc") ||
                loai.Contains("uống") ||
                loai.Contains("uong") ||
                loai.Contains("drink") ||
                loai.Contains("beverage"))
            {
                return true;
            }

            if (ten.Contains("nước") ||
                ten.Contains("nuoc") ||
                ten.Contains("sữa") ||
                ten.Contains("sua") ||
                ten.Contains("trà") ||
                ten.Contains("tra") ||
                ten.Contains("cà phê") ||
                ten.Contains("ca phe") ||
                ten.Contains("cafe") ||
                ten.Contains("sinh tố") ||
                ten.Contains("sinh to") ||
                ten.Contains("cacao"))
            {
                return true;
            }

            return false;
        }

        // Tách danh sách xôi và nước uống
        private DataTable LocDanhSachMon(DataTable bang, bool layNuoc)
        {
            DataTable ketQua = bang.Clone();

            foreach (DataRow row in bang.Rows)
            {
                bool laNuoc = LaNuocUong(row);

                if (laNuoc == layNuoc &&
                    row["TrangThai"].ToString() == "Còn hàng")
                {
                    ketQua.ImportRow(row);
                }
            }

            return ketQua;
        }

        // Tải dữ liệu
        private void frmGioHang_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable dtMon = _monBUS.LayDanhSachMon();
                DataTable dtTopping = _toppingBUS.LayDanhSachTopping();

                // Danh sách xôi
                DataTable dtXoi = LocDanhSachMon(dtMon, false);

                cboMonXoi.DataSource = dtXoi;
                cboMonXoi.DisplayMember = "TenMon";
                cboMonXoi.ValueMember = "MaMon";
                cboMonXoi.SelectedIndex = -1;

                // Danh sách nước
                DataTable dtNuoc = LocDanhSachMon(dtMon, true);

                cboNuoc.DataSource = dtNuoc;
                cboNuoc.DisplayMember = "TenMon";
                cboNuoc.ValueMember = "MaMon";
                cboNuoc.SelectedIndex = -1;

                // Danh sách topping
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

                if (dtXoi.Rows.Count == 0)
                    MessageBox.Show("Không tìm thấy món xôi còn hàng!");

                if (dtNuoc.Rows.Count == 0)
                    MessageBox.Show("Không tìm thấy nước uống. Kiểm tra lại LoaiMon trong SQL!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // Thêm món vào giỏ hàng
        private void btnThem_Click(object sender, EventArgs e)
        {
            int maMon;
            int maTopping;
            string tenMon;
            string tenTopping;
            decimal giaMon;
            decimal giaTopping;

            int soLuong = Convert.ToInt32(nudSoLuong.Value);

            // Nếu đã chọn nước thì thêm nước, không cần topping
            if (cboNuoc.SelectedIndex != -1)
            {
                DataRowView nuoc = cboNuoc.SelectedItem as DataRowView;

                if (nuoc == null) return;

                maMon = Convert.ToInt32(nuoc["MaMon"]);
                maTopping = 0;

                tenMon = nuoc["TenMon"].ToString();
                tenTopping = "";

                giaMon = Convert.ToDecimal(nuoc["DonGia"]);
                giaTopping = 0;
            }
            else
            {
                // Nếu không chọn nước thì thêm xôi
                if (cboMonXoi.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui lòng chọn món xôi hoặc nước uống!");
                    return;
                }

                if (cboTopping.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui lòng chọn topping cho món xôi!");
                    return;
                }

                DataRowView mon = cboMonXoi.SelectedItem as DataRowView;
                DataRowView topping = cboTopping.SelectedItem as DataRowView;

                if (mon == null || topping == null) return;

                maMon = Convert.ToInt32(mon["MaMon"]);
                maTopping = Convert.ToInt32(topping["MaTopping"]);

                tenMon = mon["TenMon"].ToString();
                tenTopping = topping["TenTopping"].ToString();

                giaMon = Convert.ToDecimal(mon["DonGia"]);
                giaTopping = Convert.ToDecimal(topping["DonGia"]);
            }

            // Kiểm tra món đã tồn tại trong giỏ chưa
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
                decimal thanhTien =
                    (giaMon + giaTopping) * soLuong;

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

            // Làm mới lựa chọn
            cboMonXoi.SelectedIndex = -1;
            cboTopping.SelectedIndex = -1;
            cboNuoc.SelectedIndex = -1;
            nudSoLuong.Value = 1;

            MessageBox.Show("Đã thêm sản phẩm vào giỏ hàng!");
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
                    dtGioHang.Rows.Remove(row.Row);

                CapNhatTongTien();
            }
        }

        // Làm mới
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            cboMonXoi.SelectedIndex = -1;
            cboTopping.SelectedIndex = -1;
            cboNuoc.SelectedIndex = -1;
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

            lblSoMon.Text = "SỐ MÓN: " + tongSoLuong;
        }

        // Mở Form thanh toán riêng
        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (dtGioHang.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!");
                return;
            }

            using (frmThanhToan frm = new frmThanhToan(dtGioHang))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    dtGioHang.Clear();

                    CapNhatTongTien();

                    cboMonXoi.SelectedIndex = -1;
                    cboTopping.SelectedIndex = -1;
                    cboNuoc.SelectedIndex = -1;
                    nudSoLuong.Value = 1;

                    MessageBox.Show("Đã hoàn tất đơn hàng!");
                }
            }
        }

        private void lblTieuDe_Click(object sender, EventArgs e)
        {
        }
    }
}
