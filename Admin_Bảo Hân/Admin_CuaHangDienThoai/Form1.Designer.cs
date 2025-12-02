namespace Admin_CuaHangDienThoai
{
    partial class Form1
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabThongKe = new System.Windows.Forms.TabPage();
            this.dgvDoanhThu = new System.Windows.Forms.DataGridView();
            this.btnXemDoanhThu = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.tabTaoUser = new System.Windows.Forms.TabPage();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnTaoUser = new System.Windows.Forms.Button();
            this.cboVaiTro = new System.Windows.Forms.ComboBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.tabLocking = new System.Windows.Forms.TabPage();
            this.lblStatus = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnLock = new System.Windows.Forms.Button();
            this.txtLockGia = new System.Windows.Forms.TextBox();
            this.txtLockID = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabThongKe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).BeginInit();
            this.tabTaoUser.SuspendLayout();
            this.tabLocking.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabThongKe);
            this.tabControl1.Controls.Add(this.tabTaoUser);
            this.tabControl1.Controls.Add(this.tabLocking);
            this.tabControl1.Location = new System.Drawing.Point(28, 32);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(581, 406);
            this.tabControl1.TabIndex = 0;
            // 
            // tabThongKe
            // 
            this.tabThongKe.Controls.Add(this.dgvDoanhThu);
            this.tabThongKe.Controls.Add(this.btnXemDoanhThu);
            this.tabThongKe.Controls.Add(this.label2);
            this.tabThongKe.Controls.Add(this.label1);
            this.tabThongKe.Controls.Add(this.dtpDenNgay);
            this.tabThongKe.Controls.Add(this.dtpTuNgay);
            this.tabThongKe.Location = new System.Drawing.Point(4, 25);
            this.tabThongKe.Name = "tabThongKe";
            this.tabThongKe.Padding = new System.Windows.Forms.Padding(3);
            this.tabThongKe.Size = new System.Drawing.Size(573, 377);
            this.tabThongKe.TabIndex = 0;
            this.tabThongKe.Text = "Thống Kê";
            this.tabThongKe.UseVisualStyleBackColor = true;
            // 
            // dgvDoanhThu
            // 
            this.dgvDoanhThu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDoanhThu.Location = new System.Drawing.Point(31, 230);
            this.dgvDoanhThu.Name = "dgvDoanhThu";
            this.dgvDoanhThu.RowHeadersWidth = 51;
            this.dgvDoanhThu.RowTemplate.Height = 24;
            this.dgvDoanhThu.Size = new System.Drawing.Size(508, 95);
            this.dgvDoanhThu.TabIndex = 5;
            // 
            // btnXemDoanhThu
            // 
            this.btnXemDoanhThu.Location = new System.Drawing.Point(220, 158);
            this.btnXemDoanhThu.Name = "btnXemDoanhThu";
            this.btnXemDoanhThu.Size = new System.Drawing.Size(136, 23);
            this.btnXemDoanhThu.TabIndex = 4;
            this.btnXemDoanhThu.Text = "Xem Doanh Thu";
            this.btnXemDoanhThu.UseVisualStyleBackColor = true;
            this.btnXemDoanhThu.Click += new System.EventHandler(this.btnXemDoanhThu_Click_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(61, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Đến ngày:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(61, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Từ ngày:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Location = new System.Drawing.Point(203, 83);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(200, 22);
            this.dtpDenNgay.TabIndex = 1;
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Location = new System.Drawing.Point(203, 25);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(200, 22);
            this.dtpTuNgay.TabIndex = 0;
            // 
            // tabTaoUser
            // 
            this.tabTaoUser.Controls.Add(this.label6);
            this.tabTaoUser.Controls.Add(this.label5);
            this.tabTaoUser.Controls.Add(this.label4);
            this.tabTaoUser.Controls.Add(this.label3);
            this.tabTaoUser.Controls.Add(this.btnTaoUser);
            this.tabTaoUser.Controls.Add(this.cboVaiTro);
            this.tabTaoUser.Controls.Add(this.txtEmail);
            this.tabTaoUser.Controls.Add(this.txtHoTen);
            this.tabTaoUser.Controls.Add(this.txtPass);
            this.tabTaoUser.Controls.Add(this.txtUser);
            this.tabTaoUser.Location = new System.Drawing.Point(4, 25);
            this.tabTaoUser.Name = "tabTaoUser";
            this.tabTaoUser.Padding = new System.Windows.Forms.Padding(3);
            this.tabTaoUser.Size = new System.Drawing.Size(573, 377);
            this.tabTaoUser.TabIndex = 1;
            this.tabTaoUser.Text = "Tạo User An Toàn";
            this.tabTaoUser.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(92, 222);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 16);
            this.label6.TabIndex = 9;
            this.label6.Text = "Email";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(92, 157);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 16);
            this.label5.TabIndex = 8;
            this.label5.Text = "HoTen";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(92, 97);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(38, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Pass";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(92, 40);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(36, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "User";
            // 
            // btnTaoUser
            // 
            this.btnTaoUser.Location = new System.Drawing.Point(260, 330);
            this.btnTaoUser.Name = "btnTaoUser";
            this.btnTaoUser.Size = new System.Drawing.Size(123, 23);
            this.btnTaoUser.TabIndex = 5;
            this.btnTaoUser.Text = "Tạo Tài Khoản";
            this.btnTaoUser.UseVisualStyleBackColor = true;
            this.btnTaoUser.Click += new System.EventHandler(this.btnTaoUser_Click_1);
            // 
            // cboVaiTro
            // 
            this.cboVaiTro.FormattingEnabled = true;
            this.cboVaiTro.Location = new System.Drawing.Point(408, 272);
            this.cboVaiTro.Name = "cboVaiTro";
            this.cboVaiTro.Size = new System.Drawing.Size(97, 24);
            this.cboVaiTro.TabIndex = 4;
            this.cboVaiTro.Text = "Vai Trò";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(201, 216);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(279, 22);
            this.txtEmail.TabIndex = 3;
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(201, 151);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(279, 22);
            this.txtHoTen.TabIndex = 2;
            // 
            // txtPass
            // 
            this.txtPass.Location = new System.Drawing.Point(201, 91);
            this.txtPass.Name = "txtPass";
            this.txtPass.Size = new System.Drawing.Size(279, 22);
            this.txtPass.TabIndex = 1;
            // 
            // txtUser
            // 
            this.txtUser.Location = new System.Drawing.Point(201, 37);
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(279, 22);
            this.txtUser.TabIndex = 0;
            // 
            // tabLocking
            // 
            this.tabLocking.Controls.Add(this.lblStatus);
            this.tabLocking.Controls.Add(this.label8);
            this.tabLocking.Controls.Add(this.btnLock);
            this.tabLocking.Controls.Add(this.txtLockGia);
            this.tabLocking.Controls.Add(this.txtLockID);
            this.tabLocking.Controls.Add(this.label7);
            this.tabLocking.Location = new System.Drawing.Point(4, 25);
            this.tabLocking.Name = "tabLocking";
            this.tabLocking.Padding = new System.Windows.Forms.Padding(3);
            this.tabLocking.Size = new System.Drawing.Size(573, 377);
            this.tabLocking.TabIndex = 2;
            this.tabLocking.Text = "Locking";
            this.tabLocking.UseVisualStyleBackColor = true;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(294, 206);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(105, 16);
            this.lblStatus.TabIndex = 5;
            this.lblStatus.Text = "Trạng thái: Rảnh";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(52, 119);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(115, 16);
            this.label8.TabIndex = 4;
            this.label8.Text = "Nhập giá cần sửa ";
            // 
            // btnLock
            // 
            this.btnLock.Location = new System.Drawing.Point(54, 203);
            this.btnLock.Name = "btnLock";
            this.btnLock.Size = new System.Drawing.Size(191, 23);
            this.btnLock.TabIndex = 3;
            this.btnLock.Text = "BẮT ĐẦU LOCK(15s)";
            this.btnLock.UseVisualStyleBackColor = true;
            this.btnLock.Click += new System.EventHandler(this.btnLock_Click_1);
            // 
            // txtLockGia
            // 
            this.txtLockGia.Location = new System.Drawing.Point(371, 113);
            this.txtLockGia.Name = "txtLockGia";
            this.txtLockGia.Size = new System.Drawing.Size(100, 22);
            this.txtLockGia.TabIndex = 2;
            this.txtLockGia.Text = "99999999";
            // 
            // txtLockID
            // 
            this.txtLockID.Location = new System.Drawing.Point(371, 49);
            this.txtLockID.Name = "txtLockID";
            this.txtLockID.Size = new System.Drawing.Size(100, 22);
            this.txtLockID.TabIndex = 1;
            this.txtLockID.Text = "1";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(52, 49);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(193, 16);
            this.label7.TabIndex = 0;
            this.label7.Text = "Nhập ID Sản Phẩm cần sửa giá";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.tabThongKe.ResumeLayout(false);
            this.tabThongKe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).EndInit();
            this.tabTaoUser.ResumeLayout(false);
            this.tabTaoUser.PerformLayout();
            this.tabLocking.ResumeLayout(false);
            this.tabLocking.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabThongKe;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.TabPage tabTaoUser;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.TabPage tabLocking;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnTaoUser;
        private System.Windows.Forms.ComboBox cboVaiTro;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnLock;
        private System.Windows.Forms.TextBox txtLockGia;
        private System.Windows.Forms.TextBox txtLockID;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.DataGridView dgvDoanhThu;
        private System.Windows.Forms.Button btnXemDoanhThu;
    }
}

