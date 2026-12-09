namespace QuanLyBanXoi.GUI
{
    partial class FormThongKe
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
            label1 = new Label();
            label2 = new Label();
            dtTu = new DateTimePicker();
            dtDen = new DateTimePicker();
            btnXem = new Button();
            lblTong = new Label();
            btnDuyet = new Button();
            btnHoanThanh = new Button();
            btnHuy = new Button();
            dgvDon = new DataGridView();
            dgvChiTiet = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvDon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(57, 28);
            label1.Name = "label1";
            label1.Size = new Size(65, 20);
            label1.TabIndex = 0;
            label1.Text = "Từ ngày:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(322, 28);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 1;
            label2.Text = "Đến ngày:";
            // 
            // dtTu
            // 
            dtTu.Format = DateTimePickerFormat.Short;
            dtTu.Location = new Point(128, 26);
            dtTu.Name = "dtTu";
            dtTu.Size = new Size(152, 27);
            dtTu.TabIndex = 2;
            // 
            // dtDen
            // 
            dtDen.Format = DateTimePickerFormat.Short;
            dtDen.Location = new Point(403, 28);
            dtDen.Name = "dtDen";
            dtDen.Size = new Size(159, 27);
            dtDen.TabIndex = 3;
            // 
            // btnXem
            // 
            btnXem.BackColor = Color.FromArgb(215, 189, 226);
            btnXem.FlatStyle = FlatStyle.Flat;
            btnXem.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnXem.Location = new Point(585, 28);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(94, 29);
            btnXem.TabIndex = 4;
            btnXem.Text = "Xem";
            btnXem.UseVisualStyleBackColor = false;
            // 
            // lblTong
            // 
            lblTong.AutoSize = true;
            lblTong.Location = new Point(707, 33);
            lblTong.Name = "lblTong";
            lblTong.Size = new Size(106, 20);
            lblTong.TabIndex = 5;
            lblTong.Text = "Doanh thu: 0 đ";
            // 
            // btnDuyet
            // 
            btnDuyet.BackColor = Color.LightGreen;
            btnDuyet.FlatStyle = FlatStyle.Flat;
            btnDuyet.Location = new Point(77, 111);
            btnDuyet.Name = "btnDuyet";
            btnDuyet.Size = new Size(96, 34);
            btnDuyet.TabIndex = 6;
            btnDuyet.Text = "Duyệt Đơn";
            btnDuyet.UseVisualStyleBackColor = false;
            // 
            // btnHoanThanh
            // 
            btnHoanThanh.BackColor = Color.LightSkyBlue;
            btnHoanThanh.FlatStyle = FlatStyle.Flat;
            btnHoanThanh.Location = new Point(215, 111);
            btnHoanThanh.Name = "btnHoanThanh";
            btnHoanThanh.Size = new Size(105, 34);
            btnHoanThanh.TabIndex = 7;
            btnHoanThanh.Text = "Hoàn Thành";
            btnHoanThanh.UseVisualStyleBackColor = false;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.LightCoral;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Location = new Point(355, 111);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(103, 34);
            btnHuy.TabIndex = 8;
            btnHuy.Text = "Hủy Đơn";
            btnHuy.UseVisualStyleBackColor = false;
            // 
            // dgvDon
            // 
            dgvDon.AllowUserToAddRows = false;
            dgvDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDon.BackgroundColor = Color.White;
            dgvDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDon.Location = new Point(57, 176);
            dgvDon.Name = "dgvDon";
            dgvDon.ReadOnly = true;
            dgvDon.RowHeadersWidth = 51;
            dgvDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDon.Size = new Size(756, 161);
            dgvDon.TabIndex = 9;
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.BackgroundColor = Color.White;
            dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTiet.Location = new Point(57, 367);
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersWidth = 51;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new Size(756, 102);
            dgvChiTiet.TabIndex = 10;
            // 
            // FormThongKe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(952, 504);
            Controls.Add(dgvChiTiet);
            Controls.Add(dgvDon);
            Controls.Add(btnHuy);
            Controls.Add(btnHoanThanh);
            Controls.Add(btnDuyet);
            Controls.Add(lblTong);
            Controls.Add(btnXem);
            Controls.Add(dtDen);
            Controls.Add(dtTu);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormThongKe";
            Text = "Báo Cáo Doanh Thu - Quán Xôi Bà Béo ";
            Load += FormThongKe_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDon).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private DateTimePicker dtTu;
        private DateTimePicker dtDen;
        private Button btnXem;
        private Label lblTong;
        private Button btnDuyet;
        private Button btnHoanThanh;
        private Button btnHuy;
        private DataGridView dgvDon;
        private DataGridView dgvChiTiet;
    }
}