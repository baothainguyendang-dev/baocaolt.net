namespace QuanLyBanXoi.GUI
{
    partial class frmThanhToan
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
            lblTenKhach = new Label();
            lblNgayLap = new Label();
            txtTenKhach = new TextBox();
            dtpNgayThanhToan = new DateTimePicker();
            lblTongTien = new Label();
            lblTongTienValue = new Label();
            lblTienKhachDua = new Label();
            lblTienThua = new Label();
            lblTienThuaValue = new Label();
            txtTienKhachDua = new TextBox();
            txtGhiChu = new TextBox();
            lblGhiChu = new Label();
            btnXacNhan = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(170, 20);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(213, 25);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "THANH TOÁN HÓA ĐƠN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTenKhach
            // 
            lblTenKhach.AutoSize = true;
            lblTenKhach.Location = new Point(40, 90);
            lblTenKhach.Name = "lblTenKhach";
            lblTenKhach.Size = new Size(138, 25);
            lblTenKhach.TabIndex = 1;
            lblTenKhach.Text = "Tên khách hàng:";
            // 
            // lblNgayLap
            // 
            lblNgayLap.AutoSize = true;
            lblNgayLap.Location = new Point(40, 135);
            lblNgayLap.Name = "lblNgayLap";
            lblNgayLap.Size = new Size(149, 25);
            lblNgayLap.TabIndex = 2;
            lblNgayLap.Text = "Ngày thanh toán:";
            // 
            // txtTenKhach
            // 
            txtTenKhach.Location = new Point(190, 90);
            txtTenKhach.Name = "txtTenKhach";
            txtTenKhach.Size = new Size(380, 31);
            txtTenKhach.TabIndex = 3;
            txtTenKhach.Text = "Khách lẻ";
            // 
            // dtpNgayThanhToan
            // 
            dtpNgayThanhToan.CustomFormat = "dd/MM/yyyy";
            dtpNgayThanhToan.Enabled = false;
            dtpNgayThanhToan.Format = DateTimePickerFormat.Custom;
            dtpNgayThanhToan.Location = new Point(190, 135);
            dtpNgayThanhToan.Name = "dtpNgayThanhToan";
            dtpNgayThanhToan.Size = new Size(200, 31);
            dtpNgayThanhToan.TabIndex = 4;
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Location = new Point(40, 185);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(91, 25);
            lblTongTien.TabIndex = 5;
            lblTongTien.Text = "Tổng tiền:";
            // 
            // lblTongTienValue
            // 
            lblTongTienValue.Location = new Point(190, 185);
            lblTongTienValue.Name = "lblTongTienValue";
            lblTongTienValue.Size = new Size(300, 30);
            lblTongTienValue.TabIndex = 6;
            lblTongTienValue.Text = "0 VNĐ";
            // 
            // lblTienKhachDua
            // 
            lblTienKhachDua.Location = new Point(40, 235);
            lblTienKhachDua.Name = "lblTienKhachDua";
            lblTienKhachDua.Size = new Size(130, 25);
            lblTienKhachDua.TabIndex = 7;
            lblTienKhachDua.Text = "Tiền khách đưa:";
            // 
            // lblTienThua
            // 
            lblTienThua.AutoSize = true;
            lblTienThua.Location = new Point(40, 285);
            lblTienThua.Name = "lblTienThua";
            lblTienThua.Size = new Size(89, 25);
            lblTienThua.TabIndex = 8;
            lblTienThua.Text = "Tiền thừa:";
            // 
            // lblTienThuaValue
            // 
            lblTienThuaValue.Location = new Point(190, 285);
            lblTienThuaValue.Name = "lblTienThuaValue";
            lblTienThuaValue.Size = new Size(300, 30);
            lblTienThuaValue.TabIndex = 9;
            lblTienThuaValue.Text = "0 VNĐ";
            // 
            // txtTienKhachDua
            // 
            txtTienKhachDua.Location = new Point(190, 235);
            txtTienKhachDua.Name = "txtTienKhachDua";
            txtTienKhachDua.Size = new Size(200, 31);
            txtTienKhachDua.TabIndex = 10;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(139, 318);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(380, 55);
            txtGhiChu.TabIndex = 11;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Location = new Point(40, 338);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(75, 25);
            lblGhiChu.TabIndex = 12;
            lblGhiChu.Text = "Ghi chú:";
            // 
            // btnXacNhan
            // 
            btnXacNhan.Location = new Point(190, 395);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(230, 40);
            btnXacNhan.TabIndex = 13;
            btnXacNhan.Text = "XÁC NHẬN THANH TOÁN";
            btnXacNhan.UseVisualStyleBackColor = true;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(440, 398);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(100, 34);
            btnHuy.TabIndex = 14;
            btnHuy.Text = "HỦY";
            btnHuy.UseVisualStyleBackColor = true;
            // 
            // frmThanhToan
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(628, 444);
            Controls.Add(btnHuy);
            Controls.Add(btnXacNhan);
            Controls.Add(lblGhiChu);
            Controls.Add(txtGhiChu);
            Controls.Add(txtTienKhachDua);
            Controls.Add(lblTienThuaValue);
            Controls.Add(lblTienThua);
            Controls.Add(lblTienKhachDua);
            Controls.Add(lblTongTienValue);
            Controls.Add(lblTongTien);
            Controls.Add(dtpNgayThanhToan);
            Controls.Add(txtTenKhach);
            Controls.Add(lblNgayLap);
            Controls.Add(lblTenKhach);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmThanhToan";
            StartPosition = FormStartPosition.CenterParent;
            Text = "THANH TOÁN HÓA ĐƠN";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblTenKhach;
        private Label lblNgayLap;
        private TextBox txtTenKhach;
        private DateTimePicker dtpNgayThanhToan;
        private Label lblTongTien;
        private Label lblTongTienValue;
        private Label lblTienKhachDua;
        private Label lblTienThua;
        private Label lblTienThuaValue;
        private TextBox txtTienKhachDua;
        private TextBox txtGhiChu;
        private Label lblGhiChu;
        private Button btnXacNhan;
        private Button btnHuy;
    }
}