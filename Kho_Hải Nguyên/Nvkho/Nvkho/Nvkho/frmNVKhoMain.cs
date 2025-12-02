using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Globalization;

namespace Nvkho
{
    public partial class frmNVKhoMain : Form
    {
        public frmNVKhoMain()
        {
            InitializeComponent();
            this.Text = "Hệ Thống Quản Lý Kho (Tích Hợp Chức Năng)";
            LoadDuLieuChung();
            LoadSanPham();
            LoadDonDatHang();
            AttachEvents();
        }
        private void AttachEvents()
        {
            dgvSanPham.CellClick += dgvSanPham_CellClick;
            btnThem.Click += btnThem_Click;
            btnCapNhat.Click += btnCapNhat_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            btnXacNhanNhanHang.Click += btnXacNhanNhanHang_Click;
            btnXemLog.Click += btnXemLog_Click;
            btnTinhTongTien.Click += btnTinhTongTien_Click;
        }
        private void ClearUpdateForm()
        {
            txtMaSanPham.Text = string.Empty;
            txtTenSanPham.Text = string.Empty;
            txtGiaTien.Text = string.Empty;
            txtSoLuongTon.Text = string.Empty;
            cboDanhMuc.SelectedIndex = -1;
            cboThuongHieu.SelectedIndex = -1;
        }

        private void LoadDuLieuChung()
        {
            LoadDanhMuc();
            LoadThuongHieu();
            ClearUpdateForm(); 
        }

        private void LoadDanhMuc()
        {
            try
            {
                using (SqlConnection conn = GlobalConfig.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT MaDanhMuc, TenDanhMuc FROM DanhMuc";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cboDanhMuc.DataSource = dt;
                    cboDanhMuc.DisplayMember = "TenDanhMuc";
                    cboDanhMuc.ValueMember = "MaDanhMuc";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải Danh Mục: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadThuongHieu()
        {
            try
            {
                using (SqlConnection conn = GlobalConfig.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT MaThuongHieu, TenThuongHieu FROM ThuongHieu";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cboThuongHieu.DataSource = dt;
                    cboThuongHieu.DisplayMember = "TenThuongHieu";
                    cboThuongHieu.ValueMember = "MaThuongHieu";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải Thương Hiệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSanPham()
        {
            try
            {
                using (SqlConnection conn = GlobalConfig.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT 
                                         sp.MaSanPham, sp.TenSanPham, sp.GiaTien, sp.SoLuongTon, 
                                         dm.TenDanhMuc, th.TenThuongHieu, sp.MaDanhMuc, sp.MaThuongHieu
                                     FROM SanPham sp
                                     JOIN DanhMuc dm ON sp.MaDanhMuc = dm.MaDanhMuc
                                     JOIN ThuongHieu th ON sp.MaThuongHieu = th.MaThuongHieu";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvSanPham.DataSource = dt;
                    dgvSanPham.Columns["MaDanhMuc"].Visible = false;
                    dgvSanPham.Columns["MaThuongHieu"].Visible = false;
                    dgvSanPham.Columns["GiaTien"].DefaultCellStyle.Format = "N0";
                    dgvSanPham.Columns["GiaTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải Sản Phẩm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];

                txtMaSanPham.Text = row.Cells["MaSanPham"].Value?.ToString() ?? string.Empty;
                txtTenSanPham.Text = row.Cells["TenSanPham"].Value?.ToString() ?? string.Empty;
                txtSoLuongTon.Text = row.Cells["SoLuongTon"].Value?.ToString() ?? string.Empty;

                
                if (row.Cells["GiaTien"].Value != null && decimal.TryParse(row.Cells["GiaTien"].Value.ToString(), out decimal giaTien))
                {
                    txtGiaTien.Text = giaTien.ToString(CultureInfo.InvariantCulture);
                }
                else
                {
                    txtGiaTien.Text = string.Empty;
                }
                if (row.Cells["MaDanhMuc"].Value != null)
                    cboDanhMuc.SelectedValue = row.Cells["MaDanhMuc"].Value;
                if (row.Cells["MaThuongHieu"].Value != null)
                    cboThuongHieu.SelectedValue = row.Cells["MaThuongHieu"].Value;
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearUpdateForm();
        }

       
        private void btnThem_Click(object sender, EventArgs e)
        {
            
            if (!string.IsNullOrEmpty(txtMaSanPham.Text))
            {
                MessageBox.Show("Vui lòng nhấn 'Làm Mới' trước khi thêm sản phẩm mới.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtTenSanPham.Text) || string.IsNullOrEmpty(txtGiaTien.Text) || string.IsNullOrEmpty(txtSoLuongTon.Text))
            {
                MessageBox.Show("Vui lòng nhập đủ Tên Sản Phẩm, Giá Tiền, và Số Lượng Tồn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (cboDanhMuc.SelectedValue == null || cboThuongHieu.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Danh Mục và Thương Hiệu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

           
            if (!decimal.TryParse(txtGiaTien.Text.Replace(",", ""), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal giaTien) || giaTien < 0)
            {
                MessageBox.Show("Giá tiền không hợp lệ. Vui lòng nhập giá tiền (ví dụ: 1234567).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(txtSoLuongTon.Text, out int soLuongTon) || soLuongTon < 0)
            {
                MessageBox.Show("Số Lượng Tồn không hợp lệ (phải là số nguyên không âm).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int maDanhMuc = Convert.ToInt32(cboDanhMuc.SelectedValue);
            int maThuongHieu = Convert.ToInt32(cboThuongHieu.SelectedValue);

           
            try
            {
                using (SqlConnection conn = GlobalConfig.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO SanPham (TenSanPham, GiaTien, SoLuongTon, MaDanhMuc, MaThuongHieu) 
                             VALUES (@TenSP, @GiaTien, @SoLuongTon, @MaDM, @MaTH);
                             
                             INSERT INTO LichSuHoatDong (TenDangNhap, VaiTro, HanhDong, NoiDung)
                             VALUES (SYSTEM_USER, N'NhanVienKho', N'Thêm Sản Phẩm', CONCAT(N'Đã thêm SP: ', @TenSP, N' - Mã: ', SCOPE_IDENTITY()));";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TenSP", txtTenSanPham.Text);
                        cmd.Parameters.AddWithValue("@GiaTien", giaTien);
                        cmd.Parameters.AddWithValue("@SoLuongTon", soLuongTon);
                        cmd.Parameters.AddWithValue("@MaDM", maDanhMuc);
                        cmd.Parameters.AddWithValue("@MaTH", maThuongHieu);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Thêm sản phẩm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadSanPham();
                            ClearUpdateForm();
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                
                MessageBox.Show($"Lỗi SQL khi thêm SP: {ex.Message}", "Lỗi SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi Ứng Dụng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSanPham.Text) || string.IsNullOrEmpty(txtTenSanPham.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm và nhập đủ thông tin.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (!decimal.TryParse(txtGiaTien.Text.Replace(",", ""), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal giaTien) || giaTien < 0)
            {
                MessageBox.Show("Giá tiền không hợp lệ. Vui lòng sử dụng định dạng số hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            if (!int.TryParse(txtSoLuongTon.Text, out int soLuongTon) || soLuongTon < 0)
            {
                MessageBox.Show("Vui lòng nhập Số Lượng Tồn hợp lệ (số nguyên không âm).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (cboDanhMuc.SelectedValue == null || cboThuongHieu.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Danh Mục và Thương Hiệu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int maDanhMuc = Convert.ToInt32(cboDanhMuc.SelectedValue);
            int maThuongHieu = Convert.ToInt32(cboThuongHieu.SelectedValue);
            int maSanPham = int.Parse(txtMaSanPham.Text);

            try
            {
                using (SqlConnection conn = GlobalConfig.GetConnection())
                {
                    conn.Open();
                    
                    using (SqlCommand cmd = new SqlCommand("sp_UpdateSanPham", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@MaSanPham", SqlDbType.Int).Value = maSanPham;
                        cmd.Parameters.Add("@MaDanhMuc", SqlDbType.Int).Value = maDanhMuc;
                        cmd.Parameters.Add("@MaThuongHieu", SqlDbType.Int).Value = maThuongHieu;
                        cmd.Parameters.Add("@SoLuongTon", SqlDbType.Int).Value = soLuongTon;
                        cmd.Parameters.AddWithValue("@TenSanPham", txtTenSanPham.Text);

                        
                        SqlParameter giaTienParam = cmd.Parameters.Add("@GiaTien", SqlDbType.Decimal);
                        giaTienParam.Value = giaTien;
                        giaTienParam.Precision = 18;
                        giaTienParam.Scale = 2;

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadSanPham();
                            ClearUpdateForm();
                        }
                        else
                        {
                            MessageBox.Show("Cập nhật thất bại. Vui lòng kiểm tra Mã Sản Phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi Cập Nhật Dữ Liệu: {ex.Message}", "Lỗi SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi Ứng Dụng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSanPham.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maSanPham = int.Parse(txtMaSanPham.Text);
            DialogResult confirm = MessageBox.Show($"Bạn có chắc chắn muốn xóa sản phẩm ID {maSanPham} không? Thao tác này không thể hoàn tác.", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = GlobalConfig.GetConnection())
                    {
                        conn.Open();
                        
                        using (SqlCommand cmd = new SqlCommand("sp_DeleteSanPham", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@MaSanPham", SqlDbType.Int).Value = maSanPham;

                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadSanPham();
                            ClearUpdateForm();
                        }
                    }
                }
                catch (SqlException ex)
                {
                   
                    if (ex.Class == 16)
                    {
                        MessageBox.Show(ex.Message, "Lỗi Ràng Buộc Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show($"Lỗi SQL khi xóa SP: {ex.Message}", "Lỗi SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi Ứng Dụng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

       
        private void LoadDonDatHang()
        {
            try
            {
                using (SqlConnection conn = GlobalConfig.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT 
                                         ddh.MaDonDatHang, ncc.TenNhaCungCap, ddh.NgayDatHang, 
                                         ddh.TongTien, ddh.TinhTrang
                                     FROM DonDatHang ddh
                                     JOIN NhaCungCap ncc ON ddh.MaNhaCungCap = ncc.MaNhaCungCap
                                     ORDER BY NgayDatHang DESC";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvDonDatHang.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải Đơn Đặt Hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnXacNhanNhanHang_Click(object sender, EventArgs e)
        {
            if (dgvDonDatHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một đơn đặt hàng.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maDonDatHang = (int)dgvDonDatHang.CurrentRow.Cells["MaDonDatHang"].Value;
            string trangThaiHienTai = dgvDonDatHang.CurrentRow.Cells["TinhTrang"].Value.ToString();

            if (trangThaiHienTai.Equals("Đã nhận", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Đơn hàng này đã được xác nhận nhập kho.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = GlobalConfig.GetConnection())
                {
                    conn.Open();

                    string query = "UPDATE DonDatHang SET TinhTrang = N'Đã nhận' WHERE MaDonDatHang = @MaDH";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaDH", maDonDatHang);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xác nhận nhập kho thành công. Tồn kho đã được cập nhật tự động!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadDonDatHang();
                            LoadSanPham(); 
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi SQL: {ex.Message}", "Lỗi Nhập Kho", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXemLog_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = GlobalConfig.GetConnection())
                {
                    conn.Open();
                    
                    string query = "SELECT TOP 50 NgayThucHien, NoiDung FROM LichSuHoatDong WHERE HanhDong = N'Nhập kho tự động' OR HanhDong = N'Thêm Sản Phẩm' OR HanhDong = N'Xóa Sản Phẩm' ORDER BY NgayThucHien DESC";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    Form logForm = new Form();
                    logForm.Text = "Lịch Sử Hoạt Động Kho (Log)";
                    DataGridView dgvLog = new DataGridView();
                    dgvLog.Dock = DockStyle.Fill;
                    dgvLog.DataSource = dt;
                    logForm.Controls.Add(dgvLog);
                    logForm.Size = new System.Drawing.Size(700, 400);
                    logForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTinhTongTien_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaDonHang.Text, out int maDonHang))
            {
                MessageBox.Show("Vui lòng nhập Mã đơn hàng hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = GlobalConfig.GetConnection())
                {
                    conn.Open();
                    
                    string query = "SELECT dbo.fn_TinhTongTienDonHang(@MaDH)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaDH", maDonHang);

                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value && result != null)
                        {
                            decimal tongTien = Convert.ToDecimal(result);
                            lblKetQua.Text = $"✅ Tổng tiền của Đơn hàng ID {maDonHang} là: {tongTien:N0} VND";
                        }
                        else
                        {
                            
                            string checkOrder = "SELECT COUNT(*) FROM DonHang WHERE MaDonHang = @MaDH";
                            using (SqlCommand checkCmd = new SqlCommand(checkOrder, conn))
                            {
                                checkCmd.Parameters.AddWithValue("@MaDH", maDonHang);
                                if (Convert.ToInt32(checkCmd.ExecuteScalar()) == 0)
                                {
                                    lblKetQua.Text = "❌ Lỗi: Không tìm thấy đơn hàng này.";
                                }
                                else
                                {
                                    lblKetQua.Text = "⚠️ Đơn hàng này không có chi tiết sản phẩm nào.";
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi SQL: {ex.Message}", "Lỗi Tra Cứu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}