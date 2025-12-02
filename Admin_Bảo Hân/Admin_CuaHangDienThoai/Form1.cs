using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Admin_CuaHangDienThoai
{
    public partial class Form1 : Form
    {
        string connectionString = @"Data Source=A208PC09;Initial Catalog=CuaHangDienThoai;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
            KhoiTaoDuLieuMau();
        }

        private void KhoiTaoDuLieuMau()
        {
            cboVaiTro.Items.Add("1 - Admin");
            cboVaiTro.Items.Add("2 - Kho");
            cboVaiTro.Items.Add("3 - Bán Hàng");
            cboVaiTro.SelectedIndex = 0;
        }

        private void btnXemDoanhThu_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT * FROM dbo.fn_Admin_ThongKeDoanhThu(@Tu, @Den)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Tu", dtpTuNgay.Value);
                    cmd.Parameters.AddWithValue("@Den", dtpDenNgay.Value);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvDoanhThu.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê: " + ex.Message);
            }
        }

        private void btnTaoUser_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (cboVaiTro.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn vai trò!");
                    return;
                }

                int roleID = int.Parse(cboVaiTro.Text.Substring(0, 1));

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_Admin_TaoTaiKhoan_AnToan", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@TenDangNhap", txtUser.Text);
                    cmd.Parameters.AddWithValue("@MatKhau", txtPass.Text);
                    cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@MaVaiTro", roleID);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show(" Tạo tài khoản thành công! (Transaction đã Commit)", "Thông báo");
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show(" LỖI TỪ SQL (ROLLBACK): \n" + sqlEx.Message, "Cảnh báo Transaction");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message);
            }
        }

        private async void btnLock_Click_1(object sender, EventArgs e)
        {
            lblStatus.Text = "Trạng thái:  ĐANG LOCK DỮ LIỆU (15s)...";
            lblStatus.ForeColor = System.Drawing.Color.Red;
            btnLock.Enabled = false;

            try
            {
                int id = int.Parse(txtLockID.Text);
                decimal giaMoi = decimal.Parse(txtLockGia.Text);

                await Task.Run(() =>
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("sp_Admin_Demo_Locking", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaSanPham", id);
                        cmd.Parameters.AddWithValue("@GiaMoi", giaMoi);

                        cmd.ExecuteNonQuery();
                    }
                });

                MessageBox.Show("Đã nhả Lock!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi Locking: " + ex.Message);
            }
            finally
            {
                lblStatus.Text = "Trạng thái:  Rảnh (Đã xong)";
                lblStatus.ForeColor = System.Drawing.Color.Green;
                btnLock.Enabled = true;
            }
        }
    }
}