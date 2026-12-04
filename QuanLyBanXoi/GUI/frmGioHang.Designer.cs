namespace QuanLyBanXoi.GUI
{
    partial class frmGioHang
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
            lblTieuDe = new Label();
            grpChonMon = new GroupBox();
            btnThem = new Button();
            nudSoLuong = new NumericUpDown();
            cboTopping = new ComboBox();
            cboMonXoi = new ComboBox();
            lblTopping = new Label();
            lblSoLuong = new Label();
            lblMonXoi = new Label();
            dgvGioHang = new DataGridView();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            btnThanhToan = new Button();
            lblTongTien = new Label();
            lblSoMon = new Label();
            lblChonNuoc = new Label();
            cboNuoc = new ComboBox();
            grpChonMon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Font = new Font("Segoe UI", 18F);
            lblTieuDe.Location = new Point(102, 21);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(950, 45);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "GIỎ HÀNG BÁN XÔI";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            lblTieuDe.Click += lblTieuDe_Click;
            // 
            // grpChonMon
            // 
            grpChonMon.Controls.Add(cboNuoc);
            grpChonMon.Controls.Add(lblChonNuoc);
            grpChonMon.Controls.Add(btnThem);
            grpChonMon.Controls.Add(nudSoLuong);
            grpChonMon.Controls.Add(cboTopping);
            grpChonMon.Controls.Add(cboMonXoi);
            grpChonMon.Controls.Add(lblTopping);
            grpChonMon.Controls.Add(lblSoLuong);
            grpChonMon.Controls.Add(lblMonXoi);
            grpChonMon.Location = new Point(3, 69);
            grpChonMon.Name = "grpChonMon";
            grpChonMon.Size = new Size(940, 150);
            grpChonMon.TabIndex = 1;
            grpChonMon.TabStop = false;
            grpChonMon.Text = "THÔNG TIN MÓN XÔI";
            // 
            // btnThem
            // 
            btnThem.Location = new Point(773, 104);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(150, 40);
            btnThem.TabIndex = 6;
            btnThem.Text = "THÊM VÀO GIỎ";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // nudSoLuong
            // 
            nudSoLuong.Location = new Point(587, 104);
            nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.Size = new Size(180, 31);
            nudSoLuong.TabIndex = 5;
            nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cboTopping
            // 
            cboTopping.FormattingEnabled = true;
            cboTopping.Location = new Point(587, 41);
            cboTopping.Name = "cboTopping";
            cboTopping.Size = new Size(220, 33);
            cboTopping.TabIndex = 4;
            // 
            // cboMonXoi
            // 
            cboMonXoi.FormattingEnabled = true;
            cboMonXoi.Location = new Point(198, 38);
            cboMonXoi.Name = "cboMonXoi";
            cboMonXoi.Size = new Size(182, 33);
            cboMonXoi.TabIndex = 3;
            // 
            // lblTopping
            // 
            lblTopping.AutoSize = true;
            lblTopping.Location = new Point(448, 41);
            lblTopping.Name = "lblTopping";
            lblTopping.Size = new Size(123, 25);
            lblTopping.TabIndex = 2;
            lblTopping.Text = "Chọn topping";
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(448, 102);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(85, 25);
            lblSoLuong.TabIndex = 1;
            lblSoLuong.Text = "Số lượng";
            // 
            // lblMonXoi
            // 
            lblMonXoi.AutoSize = true;
            lblMonXoi.Location = new Point(35, 46);
            lblMonXoi.Name = "lblMonXoi";
            lblMonXoi.Size = new Size(124, 25);
            lblMonXoi.TabIndex = 0;
            lblMonXoi.Text = "Chọn món xôi";
            // 
            // dgvGioHang
            // 
            dgvGioHang.AllowUserToAddRows = false;
            dgvGioHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGioHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGioHang.Location = new Point(3, 225);
            dgvGioHang.MultiSelect = false;
            dgvGioHang.Name = "dgvGioHang";
            dgvGioHang.ReadOnly = true;
            dgvGioHang.RowHeadersWidth = 62;
            dgvGioHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGioHang.Size = new Size(940, 220);
            dgvGioHang.TabIndex = 2;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(12, 460);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(150, 40);
            btnSua.TabIndex = 3;
            btnSua.Text = "SỬA SỐ LƯỢNG";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(182, 460);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(120, 40);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "XÓA MÓN";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(319, 460);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(120, 40);
            btnLamMoi.TabIndex = 5;
            btnLamMoi.Text = "LÀM MỚI";
            btnLamMoi.UseVisualStyleBackColor = true;
            // 
            // btnThanhToan
            // 
            btnThanhToan.Location = new Point(761, 543);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(148, 34);
            btnThanhToan.TabIndex = 6;
            btnThanhToan.Text = "THANH TOÁN";
            btnThanhToan.UseVisualStyleBackColor = true;
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Location = new Point(36, 551);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(162, 25);
            lblTongTien.TabIndex = 7;
            lblTongTien.Text = "TỔNG TIỀN: 0 VNĐ";
            // 
            // lblSoMon
            // 
            lblSoMon.AutoSize = true;
            lblSoMon.Location = new Point(372, 548);
            lblSoMon.Name = "lblSoMon";
            lblSoMon.Size = new Size(103, 25);
            lblSoMon.TabIndex = 8;
            lblSoMon.Text = "SỐ MÓN: 0";
            // 
            // lblChonNuoc
            // 
            lblChonNuoc.AutoSize = true;
            lblChonNuoc.Location = new Point(46, 106);
            lblChonNuoc.Name = "lblChonNuoc";
            lblChonNuoc.Size = new Size(99, 25);
            lblChonNuoc.TabIndex = 7;
            lblChonNuoc.Text = "Chọn nước";
            // 
            // cboNuoc
            // 
            cboNuoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNuoc.FormattingEnabled = true;
            cboNuoc.Location = new Point(198, 98);
            cboNuoc.Name = "cboNuoc";
            cboNuoc.Size = new Size(182, 33);
            cboNuoc.TabIndex = 8;
            // 
            // frmGioHang
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 594);
            Controls.Add(lblSoMon);
            Controls.Add(lblTongTien);
            Controls.Add(btnThanhToan);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(dgvGioHang);
            Controls.Add(grpChonMon);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmGioHang";
            StartPosition = FormStartPosition.CenterParent;
            Text = "QUẢN LÝ GIỎ HÀNG";
            grpChonMon.ResumeLayout(false);
            grpChonMon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private GroupBox grpChonMon;
        private Label lblMonXoi;
        private Button btnThem;
        private NumericUpDown nudSoLuong;
        private ComboBox cboTopping;
        private ComboBox cboMonXoi;
        private Label lblTopping;
        private Label lblSoLuong;
        private DataGridView dgvGioHang;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Button btnThanhToan;
        private Label lblTongTien;
        private Label lblSoMon;
        private Label lblChonNuoc;
        private ComboBox cboNuoc;
    }
}