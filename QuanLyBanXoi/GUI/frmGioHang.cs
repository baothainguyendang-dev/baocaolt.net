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

        // Lưu dòng đang được chọn để sửa
        private DataRow _dongDangSua = null;

        public frmGioHang()
        {
            InitializeComponent();
            ThemeHelper.ApplyTheme(this);

            TaoBangGioHang();

            Load += frmGioHang_Load;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnThanhToan.Click += btnThanhToan_Click;

            // Tránh chọn trùng cả xôi và nước cùng lúc
            cboMonXoi.SelectedIndexChanged += cboMonXoi_SelectedIndexChanged;
            cboTopping.SelectedIndexChanged += cboTopping_SelectedIndexChanged;
            cboNuoc.SelectedIndexChanged += cboNuoc_SelectedIndexChanged;
        }

        private void cboMonXoi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMonXoi.SelectedIndex != -1)
                cboNuoc.SelectedIndex = -1;
        }

        private void cboTopping_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTopping.SelectedIndex != -1)
                cboNuoc.SelectedIndex = -1;
        }

        private void cboNuoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboNuoc.SelectedIndex != -1)
            {
                cboMonXoi.SelectedIndex = -1;
                cboTopping.SelectedIndex = -1;
            }
        }

        // Tạo bảng giỏ hàng
        private void TaoBangGioHang()
        {
            dtGioHang = new DataTable();

            dtGioHang.Columns.Add("MaMon", typeof(int));
            dtGioHang.Columns.Add("MaTopping", typeof(int));
            dtGioHang.Columns.Add("LaNuoc", typeof(bool));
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
            dgvGioHang.Columns["LaNuoc"].Visible = false;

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

        // Kiểm tra món có phải nước uống không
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
                return true;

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
                return true;

            return false;
        }

        // Tách danh sách xôi và nước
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

                DataTable dtXoi = LocDanhSachMon(dtMon, false);

                cboMonXoi.DataSource = dtXoi;
                cboMonXoi.DisplayMember = "TenMon";
                cboMonXoi.ValueMember = "MaMon";
                cboMonXoi.SelectedIndex = -1;

                DataTable dtNuoc = LocDanhSachMon(dtMon, true);

                cboNuoc.DataSource = dtNuoc;
                cboNuoc.DisplayMember = "TenMon";
                cboNuoc.ValueMember = "MaMon";
                cboNuoc.SelectedIndex = -1;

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

        // Đưa thông tin món đang chọn lên khu vực gọi món
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn món cần sửa!");
                return;
            }

            DataRowView rowView =
                dgvGioHang.CurrentRow.DataBoundItem as DataRowView;

            if (rowView == null)
                return;

            _dongDangSua = rowView.Row;

            int maMon = Convert.ToInt32(_dongDangSua["MaMon"]);
            int maTopping = Convert.ToInt32(_dongDangSua["MaTopping"]);
            bool laNuoc = Convert.ToBoolean(_dongDangSua["LaNuoc"]);
            int soLuong = Convert.ToInt32(_dongDangSua["SoLuong"]);

            nudSoLuong.Value = soLuong;

            if (laNuoc)
            {
                cboMonXoi.SelectedIndex = -1;
                cboTopping.SelectedIndex = -1;
                cboNuoc.SelectedValue = maMon;
            }
            else
            {
                cboNuoc.SelectedIndex = -1;
                cboMonXoi.SelectedValue = maMon;
                if (maTopping > 0)
                    cboTopping.SelectedValue = maTopping;
                else
                    cboTopping.SelectedIndex = -1;
            }

            // Khóa chọn món khi đang sửa số lượng
            cboMonXoi.Enabled = false;
            cboTopping.Enabled = false;
            cboNuoc.Enabled = false;

            btnThem.Text = "CẬP NHẬT GIỎ";

            MessageBox.Show(
                "Đã đưa món lên phần gọi món. Hãy sửa số lượng rồi bấm CẬP NHẬT GIỎ!");
        }

        // Thêm món hoặc cập nhật món đang sửa
        private void btnThem_Click(object sender, EventArgs e)
        {
            int soLuong = Convert.ToInt32(nudSoLuong.Value);

            // ĐANG SỬA MÓN CŨ
            if (_dongDangSua != null)
            {
                decimal giaMonCu =
                    Convert.ToDecimal(_dongDangSua["DonGiaMon"]);

                decimal giaToppingCu =
                    Convert.ToDecimal(_dongDangSua["DonGiaTopping"]);

                _dongDangSua["SoLuong"] = soLuong;

                _dongDangSua["ThanhTien"] =
                    (giaMonCu + giaToppingCu) * soLuong;

                LamMoiKhuVucGoiMon();
                CapNhatTongTien();

                MessageBox.Show("Cập nhật số lượng thành công!");
                return;
            }

            // THÊM MÓN MỚI
            int maMon;
            int maTopping;
            bool laNuoc;
            string tenMon;
            string tenTopping;
            decimal giaMon;
            decimal giaTopping;

            if (cboNuoc.SelectedIndex != -1)
            {
                DataRowView nuoc =
                    cboNuoc.SelectedItem as DataRowView;

                if (nuoc == null) return;

                maMon = Convert.ToInt32(nuoc["MaMon"]);
                maTopping = 0;
                laNuoc = true;

                tenMon = nuoc["TenMon"].ToString();
                tenTopping = "";

                giaMon = Convert.ToDecimal(nuoc["DonGia"]);
                giaTopping = 0;
            }
            else
            {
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

                DataRowView mon =
                    cboMonXoi.SelectedItem as DataRowView;

                DataRowView topping =
                    cboTopping.SelectedItem as DataRowView;

                if (mon == null || topping == null) return;

                maMon = Convert.ToInt32(mon["MaMon"]);
                maTopping = Convert.ToInt32(topping["MaTopping"]);
                laNuoc = false;

                tenMon = mon["TenMon"].ToString();
                tenTopping = topping["TenTopping"].ToString();

                giaMon = Convert.ToDecimal(mon["DonGia"]);
                giaTopping = Convert.ToDecimal(topping["DonGia"]);
            }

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

                if (soLuongMoi > 100)
                {
                    MessageBox.Show("Số lượng không được vượt quá 100!");
                    return;
                }

                dongCu["SoLuong"] = soLuongMoi;
                dongCu["ThanhTien"] =
                    (giaMon + giaTopping) * soLuongMoi;
            }
            else
            {
                dtGioHang.Rows.Add(
                    maMon,
                    maTopping,
                    laNuoc,
                    tenMon,
                    tenTopping,
                    giaMon,
                    giaTopping,
                    soLuong,
                    (giaMon + giaTopping) * soLuong
                );
            }

            CapNhatTongTien();
            LamMoiKhuVucGoiMon();

            MessageBox.Show("Đã thêm sản phẩm vào giỏ hàng!");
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
                    if (_dongDangSua == row.Row)
                    {
                        LamMoiKhuVucGoiMon();
                    }

                    dtGioHang.Rows.Remove(row.Row);
                }

                CapNhatTongTien();
            }
        }

        // Làm mới khu vực gọi món
        private void LamMoiKhuVucGoiMon()
        {
            _dongDangSua = null;

            btnThem.Text = "THÊM VÀO GIỎ";

            cboMonXoi.Enabled = true;
            cboTopping.Enabled = true;
            cboNuoc.Enabled = true;

            cboMonXoi.SelectedIndex = -1;
            cboTopping.SelectedIndex = -1;
            cboNuoc.SelectedIndex = -1;

            nudSoLuong.Value = 1;
        }

        // Nút làm mới
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiKhuVucGoiMon();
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

        // Mở Form thanh toán
        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (dtGioHang.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!");
                return;
            }

            // Nếu đang sửa dở thì không cho thanh toán
            if (_dongDangSua != null)
            {
                MessageBox.Show("Vui lòng cập nhật món đang sửa trước khi thanh toán!");
                return;
            }

            using (frmThanhToan frm = new frmThanhToan(dtGioHang))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    dtGioHang.Clear();

                    CapNhatTongTien();
                    LamMoiKhuVucGoiMon();

                    MessageBox.Show("Đã hoàn tất đơn hàng!");
                }
            }
        }

        private void lblTieuDe_Click(object sender, EventArgs e)
        {
        }
    }
}