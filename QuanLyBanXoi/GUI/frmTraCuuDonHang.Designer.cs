namespace QuanLyBanXoi.GUI
{
    partial class frmTraCuuDonHang
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpTraCuu = new GroupBox();
            groupBox1 = new GroupBox();
            btnLamMoi = new Button();
            btnTimKiem = new Button();
            txtMaHD = new TextBox();
            lblMaHD = new Label();
            grpThongTin = new GroupBox();
            lblGhiChu = new Label();
            lblTongTien = new Label();
            lblNgayLap = new Label();
            lblTenKhach = new Label();
            lblMaHDValue = new Label();
            dgvChiTiet = new DataGridView();
            grpDanhGia = new GroupBox();
            btnGuiDanhGia = new Button();
            txtNhanXet = new TextBox();
            cboSoSao = new ComboBox();
            lblNhanXet = new Label();
            lblSoSao = new Label();
            grpTraCuu.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            grpDanhGia.SuspendLayout();
            SuspendLayout();
            // 
            // grpTraCuu
            // 
            grpTraCuu.Controls.Add(groupBox1);
            grpTraCuu.Controls.Add(btnLamMoi);
            grpTraCuu.Controls.Add(btnTimKiem);
            grpTraCuu.Controls.Add(txtMaHD);
            grpTraCuu.Controls.Add(lblMaHD);
            grpTraCuu.Location = new Point(0, 86);
            grpTraCuu.Name = "grpTraCuu";
            grpTraCuu.Size = new Size(1073, 100);
            grpTraCuu.TabIndex = 0;
            grpTraCuu.TabStop = false;
            grpTraCuu.Text = "Thông tin tra cứu đơn hàng";
            // 
            // groupBox1
            // 
            groupBox1.Location = new Point(6, 106);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(300, 150);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(893, 60);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(112, 34);
            btnLamMoi.TabIndex = 3;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(694, 60);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(112, 34);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // txtMaHD
            // 
            txtMaHD.Location = new Point(168, 40);
            txtMaHD.Name = "txtMaHD";
            txtMaHD.Size = new Size(306, 31);
            txtMaHD.TabIndex = 1;
            // 
            // lblMaHD
            // 
            lblMaHD.AutoSize = true;
            lblMaHD.Location = new Point(33, 40);
            lblMaHD.Name = "lblMaHD";
            lblMaHD.Size = new Size(113, 25);
            lblMaHD.TabIndex = 0;
            lblMaHD.Text = "Mã hóa đơn:";
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(lblGhiChu);
            grpThongTin.Controls.Add(lblTongTien);
            grpThongTin.Controls.Add(lblNgayLap);
            grpThongTin.Controls.Add(lblTenKhach);
            grpThongTin.Controls.Add(lblMaHDValue);
            grpThongTin.Location = new Point(0, 186);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(1046, 130);
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin hóa đơn";
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Location = new Point(378, 89);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(75, 25);
            lblGhiChu.TabIndex = 4;
            lblGhiChu.Text = "Ghi chú:";
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Location = new Point(33, 89);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(91, 25);
            lblTongTien.TabIndex = 3;
            lblTongTien.Text = "Tổng tiền:";
            // 
            // lblNgayLap
            // 
            lblNgayLap.AutoSize = true;
            lblNgayLap.Location = new Point(678, 45);
            lblNgayLap.Name = "lblNgayLap";
            lblNgayLap.Size = new Size(87, 25);
            lblNgayLap.TabIndex = 2;
            lblNgayLap.Text = "Ngày lập:";
            // 
            // lblTenKhach
            // 
            lblTenKhach.AutoSize = true;
            lblTenKhach.Location = new Point(366, 45);
            lblTenKhach.Name = "lblTenKhach";
            lblTenKhach.Size = new Size(108, 25);
            lblTenKhach.TabIndex = 1;
            lblTenKhach.Text = "Khách hàng:";
            // 
            // lblMaHDValue
            // 
            lblMaHDValue.AutoSize = true;
            lblMaHDValue.Location = new Point(32, 37);
            lblMaHDValue.Name = "lblMaHDValue";
            lblMaHDValue.Size = new Size(113, 25);
            lblMaHDValue.TabIndex = 0;
            lblMaHDValue.Text = "Mã hóa đơn:";
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTiet.Location = new Point(0, 322);
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersWidth = 62;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new Size(1006, 155);
            dgvChiTiet.TabIndex = 2;
            // 
            // grpDanhGia
            // 
            grpDanhGia.Controls.Add(btnGuiDanhGia);
            grpDanhGia.Controls.Add(txtNhanXet);
            grpDanhGia.Controls.Add(cboSoSao);
            grpDanhGia.Controls.Add(lblNhanXet);
            grpDanhGia.Controls.Add(lblSoSao);
            grpDanhGia.Location = new Point(0, 483);
            grpDanhGia.Name = "grpDanhGia";
            grpDanhGia.Size = new Size(1046, 190);
            grpDanhGia.TabIndex = 3;
            grpDanhGia.TabStop = false;
            grpDanhGia.Text = "Đánh giá đơn hàng";
            // 
            // btnGuiDanhGia
            // 
            btnGuiDanhGia.Location = new Point(818, 120);
            btnGuiDanhGia.Name = "btnGuiDanhGia";
            btnGuiDanhGia.Size = new Size(167, 51);
            btnGuiDanhGia.TabIndex = 4;
            btnGuiDanhGia.Text = "Gửi đánh giá";
            btnGuiDanhGia.UseVisualStyleBackColor = true;
            // 
            // txtNhanXet
            // 
            txtNhanXet.Location = new Point(168, 90);
            txtNhanXet.Multiline = true;
            txtNhanXet.Name = "txtNhanXet";
            txtNhanXet.ScrollBars = ScrollBars.Vertical;
            txtNhanXet.Size = new Size(382, 94);
            txtNhanXet.TabIndex = 3;
            // 
            // cboSoSao
            // 
            cboSoSao.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSoSao.FormattingEnabled = true;
            cboSoSao.Location = new Point(222, 35);
            cboSoSao.Name = "cboSoSao";
            cboSoSao.Size = new Size(231, 33);
            cboSoSao.TabIndex = 2;
            // 
            // lblNhanXet
            // 
            lblNhanXet.AutoSize = true;
            lblNhanXet.Location = new Point(49, 93);
            lblNhanXet.Name = "lblNhanXet";
            lblNhanXet.Size = new Size(86, 25);
            lblNhanXet.TabIndex = 1;
            lblNhanXet.Text = "Nhận xét:";
            // 
            // lblSoSao
            // 
            lblSoSao.AutoSize = true;
            lblSoSao.Location = new Point(49, 43);
            lblSoSao.Name = "lblSoSao";
            lblSoSao.Size = new Size(147, 25);
            lblSoSao.TabIndex = 0;
            lblSoSao.Text = "Mức độ hài lòng:";
            // 
            // frmTraCuuDonHang
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1078, 694);
            Controls.Add(grpDanhGia);
            Controls.Add(dgvChiTiet);
            Controls.Add(grpThongTin);
            Controls.Add(grpTraCuu);
            Name = "frmTraCuuDonHang";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tra cứu và đánh giá đơn hàng";
            grpTraCuu.ResumeLayout(false);
            grpTraCuu.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            grpDanhGia.ResumeLayout(false);
            grpDanhGia.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpTraCuu;
        private TextBox txtMaHD;
        private Label lblMaHD;
        private GroupBox groupBox1;
        private Button btnLamMoi;
        private Button btnTimKiem;
        private GroupBox grpThongTin;
        private Label lblGhiChu;
        private Label lblTongTien;
        private Label lblNgayLap;
        private Label lblTenKhach;
        private Label lblMaHDValue;
        private DataGridView dgvChiTiet;
        private GroupBox grpDanhGia;
        private Label lblNhanXet;
        private Label lblSoSao;
        private Button btnGuiDanhGia;
        private TextBox txtNhanXet;
        private ComboBox cboSoSao;
    }
}