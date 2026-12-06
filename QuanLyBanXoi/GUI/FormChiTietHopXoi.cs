using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyBanXoi.GUI
{
    public class FormChiTietHopXoi : Form
    {
        private readonly string _connStr = @"Server=.\SQLEXPRESS;Database=QuanLyBanXoi;Integrated Security=True;TrustServerCertificate=True";

        private ComboBox cboMonXoi = null!;
        private Label lblLoaiMon = null!;
        private Label lblGiaXoiGoc = null!;
        private NumericUpDown numSoLuong = null!;
        private CheckedListBox clbTopping = null!;
        private TextBox txtTenKhach = null!;
        private TextBox txtGhiChu = null!;
        private Label lblTomTat = null!;
        private Label lblTongTien = null!;

        private readonly List<MonItem> _dsMonXoi = new List<MonItem>();
        private readonly List<MonKemItem> _dsMonKem = new List<MonKemItem>();

        public FormChiTietHopXoi()
        {
            SetupUI();
            LoadDuLieuTuDB();
        }

        private void SetupUI()
        {
            this.Text = "CHI TIẾT HỘP XÔI & CHỌN TOPPING";
            this.Size = new Size(920, 650);
            this.MinimumSize = new Size(860, 580);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(250, 246, 238);

            // ================= 1. HEADER =================
            Panel pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = Color.FromArgb(41, 128, 185),
                Padding = new Padding(20, 0, 20, 0)
            };

            Label lblHeader = new Label
            {
                Text = "🍱 CHI TIẾT HỘP XÔI & TÙY CHỌN TOPPING",
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlTop.Controls.Add(lblHeader);

            // ================= 2. FOOTER TỔNG TIỀN & ĐẶT MÓN =================
            Panel pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 72,
                BackColor = Color.White,
                Padding = new Padding(20, 12, 20, 12)
            };

            lblTongTien = new Label
            {
                Text = "Tổng thanh toán: 0 đ",
                Dock = DockStyle.Left,
                Width = 420,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.FromArgb(192, 57, 43),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Button btnDatNgay = new Button
            {
                Text = "✔ Xác Nhận Lưu Đơn",
                Dock = DockStyle.Right,
                Width = 220,
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDatNgay.FlatAppearance.BorderSize = 0;
            btnDatNgay.Click += BtnDatNgay_Click;

            Button btnDong = new Button
            {
                Text = "Đóng",
                Dock = DockStyle.Right,
                Width = 95,
                Margin = new Padding(0, 0, 10, 0),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.Click += (s, e) => this.Close();

            pnlBottom.Controls.Add(lblTongTien);
            pnlBottom.Controls.Add(btnDong);
            pnlBottom.Controls.Add(btnDatNgay);

            // ================= 3. NỘI DUNG CHÍNH (CHIA 2 CỘT) =================
            TableLayoutPanel tblMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(20, 16, 20, 16),
                BackColor = Color.FromArgb(250, 246, 238)
            };
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46f));
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54f));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            // ---------- CỘT TRÁI: THÔNG TIN HỘP XÔI & KHÁCH HÀNG ----------
            Panel pnlLeft = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 10, 0),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(18)
            };

            Label lblSec1 = new Label
            {
                Text = "1. CHỌN MÓN XÔI CHÍNH",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(41, 128, 185)
            };

            cboMonXoi = new ComboBox
            {
                Dock = DockStyle.Top,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10.5f)
            };
            cboMonXoi.SelectedIndexChanged += (s, e) => CapNhatThongTinMonVaTien();

            lblLoaiMon = new Label
            {
                Text = "Phân loại: ---",
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.BottomLeft,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Italic),
                ForeColor = Color.DimGray
            };

            lblGiaXoiGoc = new Label
            {
                Text = "Đơn giá xôi gốc: 0 đ",
                Dock = DockStyle.Top,
                Height = 32,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(93, 53, 30)
            };

            Label lblSL = new Label
            {
                Text = "Số lượng hộp:",
                Dock = DockStyle.Top,
                Height = 36,
                Padding = new Padding(0, 0, 0, 4),
                TextAlign = ContentAlignment.BottomLeft,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };

            numSoLuong = new NumericUpDown
            {
                Dock = DockStyle.Top,
                Minimum = 1,
                Maximum = 100,
                Value = 1,
                Font = new Font("Segoe UI", 11f)
            };
            numSoLuong.ValueChanged += (s, e) => TinhTongTien();

            Label lblKhach = new Label
            {
                Text = "Tên khách hàng:",
                Dock = DockStyle.Top,
                Height = 38,
                Padding = new Padding(0, 0, 0, 4),
                TextAlign = ContentAlignment.BottomLeft,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };

            txtTenKhach = new TextBox
            {
                Dock = DockStyle.Top,
                Text = "Khách lẻ",
                Font = new Font("Segoe UI", 10.5f)
            };

            Label lblNote = new Label
            {
                Text = "Ghi chú chế biến (ít hành, thêm nước thịt...):",
                Dock = DockStyle.Top,
                Height = 46,
                Padding = new Padding(0, 0, 0, 4),
                TextAlign = ContentAlignment.BottomLeft,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };

            txtGhiChu = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                Font = new Font("Segoe UI", 10f)
            };

            pnlLeft.Controls.Add(txtGhiChu);
            pnlLeft.Controls.Add(lblNote);
            pnlLeft.Controls.Add(txtTenKhach);
            pnlLeft.Controls.Add(lblKhach);
            pnlLeft.Controls.Add(numSoLuong);
            pnlLeft.Controls.Add(lblSL);
            pnlLeft.Controls.Add(lblGiaXoiGoc);
            pnlLeft.Controls.Add(lblLoaiMon);
            pnlLeft.Controls.Add(cboMonXoi);
            pnlLeft.Controls.Add(lblSec1);

            // ---------- CỘT PHẢI: CHỌN TOPPING + NƯỚC UỐNG & TÓM TẮT ----------
            Panel pnlRight = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10, 0, 0, 0),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(18)
            };

            Label lblSec2 = new Label
            {
                Text = "2. TICK CHỌN TOPPING ĂN KÈM VÀ NƯỚC UỐNG",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(39, 174, 96)
            };

            clbTopping = new CheckedListBox
            {
                Dock = DockStyle.Top,
                Height = 250,
                CheckOnClick = true,
                Font = new Font("Segoe UI", 10f),
                BorderStyle = BorderStyle.FixedSingle
            };
            clbTopping.ItemCheck += (s, e) =>
            {
                this.BeginInvoke((MethodInvoker)(() => TinhTongTien()));
            };

            Label lblSec3 = new Label
            {
                Text = "3. TÓM TẮT HỘP XÔI ĐÃ CHỌN",
                Dock = DockStyle.Top,
                Height = 36,
                Padding = new Padding(0, 10, 0, 0),
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(142, 68, 173)
            };

            lblTomTat = new Label
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 249, 250),
                Padding = new Padding(10),
                Font = new Font("Segoe UI", 9.8f),
                ForeColor = Color.FromArgb(44, 62, 80),
                Text = "Chưa chọn món..."
            };

            pnlRight.Controls.Add(lblTomTat);
            pnlRight.Controls.Add(lblSec3);
            pnlRight.Controls.Add(clbTopping);
            pnlRight.Controls.Add(lblSec2);

            tblMain.Controls.Add(pnlLeft, 0, 0);
            tblMain.Controls.Add(pnlRight, 1, 0);

            this.Controls.Add(tblMain);
            this.Controls.Add(pnlBottom);
            this.Controls.Add(pnlTop);
        }

        private void LoadDuLieuTuDB()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connStr))
                {
                    conn.Open();
                    _dsMonXoi.Clear();
                    _dsMonKem.Clear();
                    clbTopping.Items.Clear();

                    // 1. Lấy tất cả món ăn chính (Loại trừ Đồ uống) cho ComboBox bên trái
                    string sqlXoi = "SELECT MaMon, TenMon, LoaiMon, DonGia FROM MonXoi WHERE TrangThai = N'Còn hàng' AND LoaiMon <> N'Đồ uống'";
                    using (SqlCommand cmd = new SqlCommand(sqlXoi, conn))
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            _dsMonXoi.Add(new MonItem
                            {
                                MaMon = rd.GetInt32(0),
                                TenMon = rd.GetString(1),
                                LoaiMon = rd.GetString(2),
                                DonGia = rd.GetDecimal(3)
                            });
                        }
                    }

                    // 2. Lấy danh sách Topping đưa vào CheckedListBox bên phải trước
                    string sqlTop = "SELECT MaTopping, TenTopping, DonGia FROM Topping WHERE TrangThai = N'Còn hàng'";
                    using (SqlCommand cmd = new SqlCommand(sqlTop, conn))
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            var top = new MonKemItem
                            {
                                Id = rd.GetInt32(0),
                                Ten = rd.GetString(1),
                                DonGia = rd.GetDecimal(2),
                                LaNuocUong = false
                            };
                            _dsMonKem.Add(top);
                            clbTopping.Items.Add(top);
                        }
                    }

                    // 3. Lấy tiếp các loại Đồ uống từ bảng MonXoi nối tiếp vào sau Topping
                    string sqlNuoc = "SELECT MaMon, TenMon, DonGia FROM MonXoi WHERE TrangThai = N'Còn hàng' AND LoaiMon = N'Đồ uống'";
                    using (SqlCommand cmd = new SqlCommand(sqlNuoc, conn))
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            var nuoc = new MonKemItem
                            {
                                Id = rd.GetInt32(0),
                                Ten = rd.GetString(1),
                                DonGia = rd.GetDecimal(2),
                                LaNuocUong = true
                            };
                            _dsMonKem.Add(nuoc);
                            clbTopping.Items.Add(nuoc);
                        }
                    }
                }

                cboMonXoi.DataSource = null;
                cboMonXoi.DataSource = _dsMonXoi;
                cboMonXoi.DisplayMember = "TenMon";
                cboMonXoi.ValueMember = "MaMon";

                if (_dsMonXoi.Count > 0)
                {
                    cboMonXoi.SelectedIndex = 0;
                    CapNhatThongTinMonVaTien();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không kết nối được SQL Server để tải thực đơn.\nChi tiết: " + ex.Message,
                    "Lỗi kết nối CSDL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CapNhatThongTinMonVaTien()
        {
            if (cboMonXoi.SelectedItem is MonItem mon)
            {
                lblLoaiMon.Text = $"Phân loại: {mon.LoaiMon}";
                lblGiaXoiGoc.Text = $"Đơn giá xôi gốc: {mon.DonGia:N0} đ";
                TinhTongTien();
            }
        }

        private decimal TinhTongTien()
        {
            if (cboMonXoi.SelectedItem is not MonItem mon) return 0;

            decimal giaKem = 0;
            List<string> tenMonKems = new List<string>();

            foreach (var item in clbTopping.CheckedItems)
            {
                if (item is MonKemItem mk)
                {
                    giaKem += mk.DonGia;
                    tenMonKems.Add($"{mk.Ten} (+{mk.DonGia:N0}đ)");
                }
            }

            int soLuong = (int)numSoLuong.Value;
            decimal donGia1Phan = mon.DonGia + giaKem;
            decimal tongTien = donGia1Phan * soLuong;

            string chuoiKem = tenMonKems.Count > 0 ? string.Join(", ", tenMonKems) : "Không thêm topping / nước uống";
            lblTomTat.Text = $"• Món chính: {mon.TenMon} ({mon.DonGia:N0} đ)\n" +
                             $"• Kèm theo: {chuoiKem}\n" +
                             $"• Đơn giá 1 phần: {donGia1Phan:N0} đ  ×  {soLuong} phần";

            lblTongTien.Text = $"Tổng thanh toán: {tongTien:N0} đ";
            return tongTien;
        }

        private void BtnDatNgay_Click(object? sender, EventArgs e)
        {
            if (cboMonXoi.SelectedItem is not MonItem mon)
            {
                MessageBox.Show("Vui lòng chọn món xôi trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal tongTien = TinhTongTien();
            int soLuong = (int)numSoLuong.Value;
            string tenKhach = string.IsNullOrWhiteSpace(txtTenKhach.Text) ? "Khách lẻ" : txtTenKhach.Text.Trim();
            string ghiChu = txtGhiChu.Text.Trim();

            var selectedKems = clbTopping.CheckedItems.Cast<MonKemItem>().Select(t => t.Ten).ToList();
            string toppingKem = selectedKems.Count > 0 ? string.Join(", ", selectedKems) : "Không có";

            try
            {
                using (SqlConnection conn = new SqlConnection(_connStr))
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            string sqlHD = @"INSERT INTO HoaDon (TenKhach, TongTien, GhiChu) 
                                             OUTPUT INSERTED.MaHD 
                                             VALUES (@TenKhach, @TongTien, @GhiChu)";
                            int maHD;
                            using (SqlCommand cmdHD = new SqlCommand(sqlHD, conn, tran))
                            {
                                cmdHD.Parameters.AddWithValue("@TenKhach", tenKhach);
                                cmdHD.Parameters.AddWithValue("@TongTien", tongTien);
                                cmdHD.Parameters.AddWithValue("@GhiChu", string.IsNullOrEmpty(ghiChu) ? (object)DBNull.Value : ghiChu);
                                maHD = (int)cmdHD.ExecuteScalar();
                            }

                            string sqlCT = @"INSERT INTO ChiTietHoaDon (MaHD, MaMon, SoLuong, ToppingKem, ThanhTien) 
                                             VALUES (@MaHD, @MaMon, @SoLuong, @ToppingKem, @ThanhTien)";
                            using (SqlCommand cmdCT = new SqlCommand(sqlCT, conn, tran))
                            {
                                cmdCT.Parameters.AddWithValue("@MaHD", maHD);
                                cmdCT.Parameters.AddWithValue("@MaMon", mon.MaMon);
                                cmdCT.Parameters.AddWithValue("@SoLuong", soLuong);
                                cmdCT.Parameters.AddWithValue("@ToppingKem", toppingKem);
                                cmdCT.Parameters.AddWithValue("@ThanhTien", tongTien);
                                cmdCT.ExecuteNonQuery();
                            }

                            tran.Commit();
                            MessageBox.Show($"Đã lưu đơn hàng #{maHD} thành công!\n• Món chính: {mon.TenMon} (x{soLuong})\n• Topping & Nước: {toppingKem}\n• Tổng tiền: {tongTien:N0} đ",
                                "Đặt món thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu hóa đơn: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private class MonItem
        {
            public int MaMon { get; set; }
            public string TenMon { get; set; } = "";
            public string LoaiMon { get; set; } = "";
            public decimal DonGia { get; set; }
        }

        private class MonKemItem
        {
            public int Id { get; set; }
            public string Ten { get; set; } = "";
            public decimal DonGia { get; set; }
            public bool LaNuocUong { get; set; }
            public override string ToString()
            {
                string tag = LaNuocUong ? "[Nước] " : "";
                return $"{tag}{Ten}  (+{DonGia:N0} đ)";
            }
        }
    }
}