namespace Nvkho
{
    partial class frmNVKhoMain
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
            this.tabControlNVKho = new System.Windows.Forms.TabControl();
            this.tabPageSanPham = new System.Windows.Forms.TabPage();
            this.groupBoxSanPham = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanelSanPham = new System.Windows.Forms.TableLayoutPanel();

            // Các nút CRUD mới được khai báo ở đây
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();

            this.btnCapNhat = new System.Windows.Forms.Button();
            this.cboThuongHieu = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cboDanhMuc = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtGiaTien = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTenSanPham = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMaSanPham = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSoLuongTon = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dgvSanPham = new System.Windows.Forms.DataGridView();
            this.tabPageNhapKho = new System.Windows.Forms.TabPage();
            this.panelNhapKhoControls = new System.Windows.Forms.Panel();
            this.btnXemLog = new System.Windows.Forms.Button();
            this.btnXacNhanNhanHang = new System.Windows.Forms.Button();
            this.dgvDonDatHang = new System.Windows.Forms.DataGridView();
            this.tabPageTraCuu = new System.Windows.Forms.TabPage();
            this.groupBoxTraCuu = new System.Windows.Forms.GroupBox();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.btnTinhTongTien = new System.Windows.Forms.Button();
            this.txtMaDonHang = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tabControlNVKho.SuspendLayout();
            this.tabPageSanPham.SuspendLayout();
            this.groupBoxSanPham.SuspendLayout();
            this.tableLayoutPanelSanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            this.tabPageNhapKho.SuspendLayout();
            this.panelNhapKhoControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonDatHang)).BeginInit();
            this.tabPageTraCuu.SuspendLayout();
            this.groupBoxTraCuu.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControlNVKho
            // 
            this.tabControlNVKho.Controls.Add(this.tabPageSanPham);
            this.tabControlNVKho.Controls.Add(this.tabPageNhapKho);
            this.tabControlNVKho.Controls.Add(this.tabPageTraCuu);
            this.tabControlNVKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlNVKho.Location = new System.Drawing.Point(0, 0);
            this.tabControlNVKho.Margin = new System.Windows.Forms.Padding(2);
            this.tabControlNVKho.Name = "tabControlNVKho";
            this.tabControlNVKho.SelectedIndex = 0;
            this.tabControlNVKho.Size = new System.Drawing.Size(900, 609);
            this.tabControlNVKho.TabIndex = 0;
            // 
            // tabPageSanPham
            // 
            this.tabPageSanPham.Controls.Add(this.groupBoxSanPham);
            this.tabPageSanPham.Controls.Add(this.dgvSanPham);
            this.tabPageSanPham.Location = new System.Drawing.Point(4, 22);
            this.tabPageSanPham.Margin = new System.Windows.Forms.Padding(2);
            this.tabPageSanPham.Name = "tabPageSanPham";
            this.tabPageSanPham.Padding = new System.Windows.Forms.Padding(8);
            this.tabPageSanPham.Size = new System.Drawing.Size(892, 583);
            this.tabPageSanPham.TabIndex = 0;
            this.tabPageSanPham.Text = "Quản Lý Sản Phẩm";
            this.tabPageSanPham.UseVisualStyleBackColor = true;
            // 
            // groupBoxSanPham
            // 
            this.groupBoxSanPham.Controls.Add(this.tableLayoutPanelSanPham);
            this.groupBoxSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxSanPham.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxSanPham.Location = new System.Drawing.Point(8, 349);
            this.groupBoxSanPham.Margin = new System.Windows.Forms.Padding(2);
            this.groupBoxSanPham.Name = "groupBoxSanPham";
            this.groupBoxSanPham.Padding = new System.Windows.Forms.Padding(8);
            this.groupBoxSanPham.Size = new System.Drawing.Size(876, 226);
            this.groupBoxSanPham.TabIndex = 1;
            this.groupBoxSanPham.TabStop = false;
            this.groupBoxSanPham.Text = "Cập Nhật Thông Tin Sản Phẩm (Click vào bảng để sửa)";
            // 
            // tableLayoutPanelSanPham
            // 
            this.tableLayoutPanelSanPham.ColumnCount = 6;
            this.tableLayoutPanelSanPham.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanelSanPham.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanelSanPham.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanelSanPham.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanelSanPham.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanelSanPham.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));

            // Hàng 3 (chức năng)
            this.tableLayoutPanelSanPham.Controls.Add(this.btnLamMoi, 2, 3);
            this.tableLayoutPanelSanPham.Controls.Add(this.btnXoa, 1, 3);
            this.tableLayoutPanelSanPham.Controls.Add(this.btnThem, 0, 3);

            this.tableLayoutPanelSanPham.Controls.Add(this.txtSoLuongTon, 1, 2);
            this.tableLayoutPanelSanPham.Controls.Add(this.label6, 0, 2);
            this.tableLayoutPanelSanPham.Controls.Add(this.btnCapNhat, 4, 3); // Chuyển sang hàng 3
            this.tableLayoutPanelSanPham.Controls.Add(this.cboThuongHieu, 3, 2); // Hàng 2
            this.tableLayoutPanelSanPham.Controls.Add(this.label5, 2, 2); // Hàng 2
            this.tableLayoutPanelSanPham.Controls.Add(this.cboDanhMuc, 3, 1);
            this.tableLayoutPanelSanPham.Controls.Add(this.label4, 2, 1);
            this.tableLayoutPanelSanPham.Controls.Add(this.txtGiaTien, 3, 0);
            this.tableLayoutPanelSanPham.Controls.Add(this.label3, 2, 0);
            this.tableLayoutPanelSanPham.Controls.Add(this.txtTenSanPham, 1, 1);
            this.tableLayoutPanelSanPham.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanelSanPham.Controls.Add(this.txtMaSanPham, 1, 0);
            this.tableLayoutPanelSanPham.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanelSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelSanPham.Location = new System.Drawing.Point(8, 22);
            this.tableLayoutPanelSanPham.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanelSanPham.Name = "tableLayoutPanelSanPham";
            this.tableLayoutPanelSanPham.Padding = new System.Windows.Forms.Padding(8);
            this.tableLayoutPanelSanPham.RowCount = 4; // Tăng lên 4 hàng
            this.tableLayoutPanelSanPham.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanelSanPham.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanelSanPham.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F)); // Hàng 2
            this.tableLayoutPanelSanPham.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 49F)); // Hàng 3 (Nút)
            this.tableLayoutPanelSanPham.Size = new System.Drawing.Size(860, 196);
            this.tableLayoutPanelSanPham.TabIndex = 0;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.PaleGreen;
            this.btnLamMoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.Location = new System.Drawing.Point(304, 106);
            this.btnLamMoi.Margin = new System.Windows.Forms.Padding(2);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(110, 37);
            this.btnLamMoi.TabIndex = 15;
            this.btnLamMoi.Text = "LÀM MỚI";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.Salmon;
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Location = new System.Drawing.Point(136, 106);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(2);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(110, 37);
            this.btnXoa.TabIndex = 14;
            this.btnXoa.Text = "XÓA SP";
            this.btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.LightCyan;
            this.btnThem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThem.Location = new System.Drawing.Point(10, 106);
            this.btnThem.Margin = new System.Windows.Forms.Padding(2);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(110, 37);
            this.btnThem.TabIndex = 13;
            this.btnThem.Text = "THÊM MỚI";
            this.btnThem.UseVisualStyleBackColor = false;
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.BackColor = System.Drawing.Color.LightSkyBlue;
            this.tableLayoutPanelSanPham.SetColumnSpan(this.btnCapNhat, 2);
            this.btnCapNhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhat.Location = new System.Drawing.Point(682, 106); // Đã sửa vị trí
            this.btnCapNhat.Margin = new System.Windows.Forms.Padding(2);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(150, 37);
            this.btnCapNhat.TabIndex = 10;
            this.btnCapNhat.Text = "CẬP NHẬT SP ";
            this.btnCapNhat.UseVisualStyleBackColor = false;
            // 
            // cboThuongHieu
            // 
            this.cboThuongHieu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboThuongHieu.FormattingEnabled = true;
            this.cboThuongHieu.Location = new System.Drawing.Point(430, 77);
            this.cboThuongHieu.Margin = new System.Windows.Forms.Padding(2);
            this.cboThuongHieu.Name = "cboThuongHieu";
            this.cboThuongHieu.Size = new System.Drawing.Size(164, 23);
            this.cboThuongHieu.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(345, 80);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 15);
            this.label5.TabIndex = 8;
            this.label5.Text = "Thương Hiệu:";
            // 
            // cboDanhMuc
            // 
            this.cboDanhMuc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboDanhMuc.FormattingEnabled = true;
            this.cboDanhMuc.Location = new System.Drawing.Point(430, 45);
            this.cboDanhMuc.Margin = new System.Windows.Forms.Padding(2);
            this.cboDanhMuc.Name = "cboDanhMuc";
            this.cboDanhMuc.Size = new System.Drawing.Size(164, 23);
            this.cboDanhMuc.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(359, 48);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 15);
            this.label4.TabIndex = 6;
            this.label4.Text = "Danh Mục:";
            // 
            // txtGiaTien
            // 
            this.txtGiaTien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtGiaTien.Location = new System.Drawing.Point(430, 13);
            this.txtGiaTien.Margin = new System.Windows.Forms.Padding(2);
            this.txtGiaTien.Name = "txtGiaTien";
            this.txtGiaTien.Size = new System.Drawing.Size(164, 21);
            this.txtGiaTien.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(334, 16);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "Giá Tiền (VND):";
            // 
            // txtTenSanPham
            // 
            this.txtTenSanPham.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTenSanPham.Location = new System.Drawing.Point(136, 45);
            this.txtTenSanPham.Margin = new System.Windows.Forms.Padding(2);
            this.txtTenSanPham.Name = "txtTenSanPham";
            this.txtTenSanPham.Size = new System.Drawing.Size(164, 21);
            this.txtTenSanPham.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(40, 48);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Tên Sản Phẩm:";
            // 
            // txtMaSanPham
            // 
            this.txtMaSanPham.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMaSanPham.Location = new System.Drawing.Point(136, 13);
            this.txtMaSanPham.Margin = new System.Windows.Forms.Padding(2);
            this.txtMaSanPham.Name = "txtMaSanPham";
            this.txtMaSanPham.ReadOnly = true;
            this.txtMaSanPham.Size = new System.Drawing.Size(164, 21);
            this.txtMaSanPham.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(85, 16);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã SP:";

            // 
            // label6 (Nhãn Số Lượng Tồn)
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(44, 80);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(88, 15);
            this.label6.TabIndex = 11;
            this.label6.Text = "Số Lượng Tồn:";
            // 
            // txtSoLuongTon (TextBox Số Lượng Tồn)
            // 
            this.txtSoLuongTon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSoLuongTon.Location = new System.Drawing.Point(136, 77);
            this.txtSoLuongTon.Margin = new System.Windows.Forms.Padding(2);
            this.txtSoLuongTon.Name = "txtSoLuongTon";
            this.txtSoLuongTon.Size = new System.Drawing.Size(164, 21);
            this.txtSoLuongTon.TabIndex = 12;

            // 
            // dgvSanPham
            // 
            this.dgvSanPham.AllowUserToAddRows = false;
            this.dgvSanPham.AllowUserToDeleteRows = false;
            this.dgvSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSanPham.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvSanPham.Location = new System.Drawing.Point(8, 8);
            this.dgvSanPham.Margin = new System.Windows.Forms.Padding(2);
            this.dgvSanPham.Name = "dgvSanPham";
            this.dgvSanPham.ReadOnly = true;
            this.dgvSanPham.RowHeadersWidth = 51;
            this.dgvSanPham.RowTemplate.Height = 24;
            this.dgvSanPham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSanPham.Size = new System.Drawing.Size(876, 341);
            this.dgvSanPham.TabIndex = 0;
            // 
            // tabPageNhapKho
            // 
            this.tabPageNhapKho.Controls.Add(this.panelNhapKhoControls);
            this.tabPageNhapKho.Controls.Add(this.dgvDonDatHang);
            this.tabPageNhapKho.Location = new System.Drawing.Point(4, 22);
            this.tabPageNhapKho.Margin = new System.Windows.Forms.Padding(2);
            this.tabPageNhapKho.Name = "tabPageNhapKho";
            this.tabPageNhapKho.Padding = new System.Windows.Forms.Padding(8);
            this.tabPageNhapKho.Size = new System.Drawing.Size(892, 583);
            this.tabPageNhapKho.TabIndex = 1;
            this.tabPageNhapKho.Text = "Quản Lý Nhập Kho";
            this.tabPageNhapKho.UseVisualStyleBackColor = true;
            // 
            // panelNhapKhoControls
            // 
            this.panelNhapKhoControls.Controls.Add(this.btnXemLog);
            this.panelNhapKhoControls.Controls.Add(this.btnXacNhanNhanHang);
            this.panelNhapKhoControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelNhapKhoControls.Location = new System.Drawing.Point(8, 414);
            this.panelNhapKhoControls.Margin = new System.Windows.Forms.Padding(2);
            this.panelNhapKhoControls.Name = "panelNhapKhoControls";
            this.panelNhapKhoControls.Size = new System.Drawing.Size(876, 161);
            this.panelNhapKhoControls.TabIndex = 1;
            // 
            // btnXemLog
            // 
            this.btnXemLog.Location = new System.Drawing.Point(463, 51);
            this.btnXemLog.Margin = new System.Windows.Forms.Padding(2);
            this.btnXemLog.Name = "btnXemLog";
            this.btnXemLog.Size = new System.Drawing.Size(142, 45);
            this.btnXemLog.TabIndex = 2;
            this.btnXemLog.Text = "Xem Lịch Sử Nhập Kho";
            this.btnXemLog.UseVisualStyleBackColor = true;
            // 
            // btnXacNhanNhanHang
            // 
            this.btnXacNhanNhanHang.BackColor = System.Drawing.Color.LightGreen;
            this.btnXacNhanNhanHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXacNhanNhanHang.Location = new System.Drawing.Point(254, 50);
            this.btnXacNhanNhanHang.Margin = new System.Windows.Forms.Padding(2);
            this.btnXacNhanNhanHang.Name = "btnXacNhanNhanHang";
            this.btnXacNhanNhanHang.Size = new System.Drawing.Size(165, 45);
            this.btnXacNhanNhanHang.TabIndex = 1;
            this.btnXacNhanNhanHang.Text = "XÁC NHẬN ĐÃ NHẬN";
            this.btnXacNhanNhanHang.UseVisualStyleBackColor = false;
            // 
            // dgvDonDatHang
            // 
            this.dgvDonDatHang.AllowUserToAddRows = false;
            this.dgvDonDatHang.AllowUserToDeleteRows = false;
            this.dgvDonDatHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDonDatHang.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvDonDatHang.Location = new System.Drawing.Point(8, 8);
            this.dgvDonDatHang.Margin = new System.Windows.Forms.Padding(2);
            this.dgvDonDatHang.Name = "dgvDonDatHang";
            this.dgvDonDatHang.ReadOnly = true;
            this.dgvDonDatHang.RowHeadersWidth = 51;
            this.dgvDonDatHang.RowTemplate.Height = 24;
            this.dgvDonDatHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDonDatHang.Size = new System.Drawing.Size(876, 406);
            this.dgvDonDatHang.TabIndex = 0;
            // 
            // tabPageTraCuu
            // 
            this.tabPageTraCuu.Controls.Add(this.groupBoxTraCuu);
            this.tabPageTraCuu.Location = new System.Drawing.Point(4, 22);
            this.tabPageTraCuu.Margin = new System.Windows.Forms.Padding(2);
            this.tabPageTraCuu.Name = "tabPageTraCuu";
            this.tabPageTraCuu.Padding = new System.Windows.Forms.Padding(38, 41, 38, 41);
            this.tabPageTraCuu.Size = new System.Drawing.Size(892, 583);
            this.tabPageTraCuu.TabIndex = 2;
            this.tabPageTraCuu.Text = "Tra Cứu Thông Tin";
            this.tabPageTraCuu.UseVisualStyleBackColor = true;
            // 
            // groupBoxTraCuu
            // 
            this.groupBoxTraCuu.Controls.Add(this.lblKetQua);
            this.groupBoxTraCuu.Controls.Add(this.btnTinhTongTien);
            this.groupBoxTraCuu.Controls.Add(this.txtMaDonHang);
            this.groupBoxTraCuu.Controls.Add(this.label7);
            this.groupBoxTraCuu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxTraCuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxTraCuu.Location = new System.Drawing.Point(38, 41);
            this.groupBoxTraCuu.Margin = new System.Windows.Forms.Padding(2);
            this.groupBoxTraCuu.Name = "groupBoxTraCuu";
            this.groupBoxTraCuu.Padding = new System.Windows.Forms.Padding(2);
            this.groupBoxTraCuu.Size = new System.Drawing.Size(816, 501);
            this.groupBoxTraCuu.TabIndex = 0;
            this.groupBoxTraCuu.TabStop = false;
            this.groupBoxTraCuu.Text = "Tính Toán Tổng Tiền Đơn Hàng Khách Hàng";
            // 
            // lblKetQua
            // 
            this.lblKetQua.AutoSize = true;
            this.lblKetQua.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKetQua.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblKetQua.Location = new System.Drawing.Point(38, 122);
            this.lblKetQua.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(408, 20);
            this.lblKetQua.TabIndex = 3;
            this.lblKetQua.Text = "▶️ Vui lòng nhập Mã đơn hàng và nhấn nút để tính.";
            // 
            // btnTinhTongTien
            // 
            this.btnTinhTongTien.BackColor = System.Drawing.Color.Yellow;
            this.btnTinhTongTien.Location = new System.Drawing.Point(435, 45);
            this.btnTinhTongTien.Margin = new System.Windows.Forms.Padding(2);
            this.btnTinhTongTien.Name = "btnTinhTongTien";
            this.btnTinhTongTien.Size = new System.Drawing.Size(159, 32);
            this.btnTinhTongTien.TabIndex = 2;
            this.btnTinhTongTien.Text = "TÍNH TỔNG TIỀN ";
            this.btnTinhTongTien.UseVisualStyleBackColor = false;
            // 
            // txtMaDonHang
            // 
            this.txtMaDonHang.Location = new System.Drawing.Point(179, 49);
            this.txtMaDonHang.Margin = new System.Windows.Forms.Padding(2);
            this.txtMaDonHang.Name = "txtMaDonHang";
            this.txtMaDonHang.Size = new System.Drawing.Size(234, 23);
            this.txtMaDonHang.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(38, 51);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(137, 17);
            this.label7.TabIndex = 0;
            this.label7.Text = "Nhập Mã Đơn Hàng:";
            // 
            // frmNVKhoMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 609);
            this.Controls.Add(this.tabControlNVKho);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmNVKhoMain";
            this.Text = "Hệ Thống Quản Lý Kho (Tích Hợp Chức Năng)";
            this.tabControlNVKho.ResumeLayout(false);
            this.tabPageSanPham.ResumeLayout(false);
            this.groupBoxSanPham.ResumeLayout(false);
            this.tableLayoutPanelSanPham.ResumeLayout(false);
            this.tableLayoutPanelSanPham.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            this.tabPageNhapKho.ResumeLayout(false);
            this.panelNhapKhoControls.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonDatHang)).EndInit();
            this.tabPageTraCuu.ResumeLayout(false);
            this.groupBoxTraCuu.ResumeLayout(false);
            this.groupBoxTraCuu.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlNVKho;
        private System.Windows.Forms.TabPage tabPageSanPham;
        private System.Windows.Forms.TabPage tabPageNhapKho;
        private System.Windows.Forms.TabPage tabPageTraCuu;
        private System.Windows.Forms.DataGridView dgvSanPham;
        private System.Windows.Forms.GroupBox groupBoxSanPham;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelSanPham;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.ComboBox cboThuongHieu;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cboDanhMuc;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtGiaTien;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTenSanPham;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMaSanPham;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvDonDatHang;
        private System.Windows.Forms.Panel panelNhapKhoControls;
        private System.Windows.Forms.Button btnXemLog;
        private System.Windows.Forms.Button btnXacNhanNhanHang;
        private System.Windows.Forms.GroupBox groupBoxTraCuu;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.Button btnTinhTongTien;
        private System.Windows.Forms.TextBox txtMaDonHang;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtSoLuongTon;
        private System.Windows.Forms.Label label6;

        // KHAI BÁO CÁC NÚT MỚI
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
    }
}