using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;


namespace CuaHangDienThoai
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void LoadData()
        {
            string connStr = @"Data Source=172.17.208.9;Initial Catalog=CuaHangDienThoai;Persist Security Info=True;User ID=login_ketoan;Encrypt=False; Password=123";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Load ChiTietDonHang
                SqlDataAdapter da1 = new SqlDataAdapter("SELECT * FROM ChiTietDonHang", conn);
                DataTable dt1 = new DataTable();
                da1.Fill(dt1);
                dataGridView2.DataSource = dt1;

                // Load DonDatHang
                SqlDataAdapter da2 = new SqlDataAdapter("SELECT * FROM DonDatHang", conn);
                DataTable dt2 = new DataTable();
                da2.Fill(dt2);
                dataGridView3.DataSource = dt2;

                // Load DonHang
                SqlDataAdapter da3 = new SqlDataAdapter("SELECT * FROM DonHang", conn);
                DataTable dt3 = new DataTable();
                da3.Fill(dt3);
                dataGridView4.DataSource = dt3;

                // Load ThanhToan
                SqlDataAdapter da4 = new SqlDataAdapter("SELECT * FROM ThanhToan", conn);
                DataTable dt4 = new DataTable();
                da4.Fill(dt4);
                dataGridView5.DataSource = dt4;
            }
        }


        private void nam_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void thang_TextChanged(object sender, EventArgs e)
        {

        }



        private void button1_Click(object sender, EventArgs e)
        {
            int namInt, thangInt;
            if (!int.TryParse(nam.Text, out namInt) || !int.TryParse(thang.Text, out thangInt))
            {
                MessageBox.Show("Vui lòng nhập đúng năm và tháng!");
                return;
            }

            string connStr = "Data Source=172.17.208.9;Initial Catalog=CuaHangDienThoai;Persist Security Info=True;User ID=login_ketoan;Encrypt=False; Password=123";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_BaoCaoThanhToan_TheoThang", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Nam", namInt);
                    cmd.Parameters.AddWithValue("@Thang", thangInt);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }



        private void tabPage2_Click(object sender, EventArgs e)
        {

        }
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView4_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView5_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
            comboBox1.Items.Add("Thành công");
            comboBox1.Items.Add("Đang xử lý");


            //comboBox2.Items.Add("Thành công");
            //comboBox2.Items.Add("Đang xử lý");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int maDon;

            if (!int.TryParse(madon.Text, out maDon))
            {
                MessageBox.Show("Vui lòng nhập đúng mã đơn!");
                return;
            }

            string connStr = @"Data Source=172.17.208.9;Initial Catalog=CuaHangDienThoai;Persist Security Info=True;User ID=login_ketoan;Encrypt=False; Password=123";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT dbo.fn_TongTienThanhToan(@MaDon) AS TongTienDaThanhToan";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaDon", maDon);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView6.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }


        private void madon_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView6_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            int maDon;
            decimal soTien;

            // Kiểm tra dữ liệu nhập
            if (!int.TryParse(textBox1.Text, out maDon))
            {
                MessageBox.Show("Mã đơn hàng phải là số!");
                return;
            }

            if (!decimal.TryParse(textBox3.Text, out soTien))
            {
                MessageBox.Show("Số tiền phải là số!");
                return;
            }

            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn tình trạng!");
                return;
            }

            string phuongThuc = textBox2.Text;
            string tinhTrang = comboBox1.SelectedItem.ToString();

            // Kết nối SQL
            string connStr = @"Data Source=172.17.208.9;Initial Catalog=CuaHangDienThoai;Persist Security Info=True;User ID=login_ketoan;Encrypt=False; Password=123";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand("sp_ThemThanhToan_KeToan", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MaDonHang", maDon);
                    cmd.Parameters.AddWithValue("@PhuongThuc", phuongThuc);
                    cmd.Parameters.AddWithValue("@SoTien", soTien);
                    cmd.Parameters.AddWithValue("@TinhTrang", tinhTrang);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Thêm thanh toán thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //private void button4_Click(object sender, EventArgs e)
        //{
        //    // Lấy dữ liệu từ giao diện
        //    int maThanhToan, maDonHang;
        //    decimal soTien;
        //    string tinhTrang = comboBox2.SelectedItem?.ToString();
        //    string phuongThuc = "Chuyển khoản"; // nếu bạn có textbox thì sửa lại nhé

        //    // Kiểm tra đầu vào
        //    if (!int.TryParse(textBox4.Text, out maThanhToan))
        //    {
        //        MessageBox.Show("Mã thanh toán không hợp lệ!");
        //        return;
        //    }

        //    if (!int.TryParse(textBox5.Text, out maDonHang))
        //    {
        //        MessageBox.Show("Mã đơn hàng không hợp lệ!");
        //        return;
        //    }

        //    if (!decimal.TryParse(textBox6.Text, out soTien))
        //    {
        //        MessageBox.Show("Số tiền không hợp lệ!");
        //        return;
        //    }

        //    if (string.IsNullOrEmpty(tinhTrang))
        //    {
        //        MessageBox.Show("Vui lòng chọn tình trạng thanh toán!");
        //        return;
        //    }

        //    // Chuỗi kết nối SQL
        //    string connectionString = @"Data Source=172.17.208.9;Initial Catalog=CuaHangDienThoai;Persist Security Info=True;User ID=login_ketoan;Encrypt=False; Password=123";

        //    using (SqlConnection conn = new SqlConnection(connectionString))
        //    {
        //        using (SqlCommand cmd = new SqlCommand("sp_SuaThanhToan_KeToan", conn))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;

        //            // Tham số truyền vào SP
        //            cmd.Parameters.AddWithValue("@MaThanhToan", maThanhToan);
        //            cmd.Parameters.AddWithValue("@MaDonHang", maDonHang);
        //            cmd.Parameters.AddWithValue("@PhuongThuc", phuongThuc);
        //            cmd.Parameters.AddWithValue("@SoTien", soTien);
        //            cmd.Parameters.AddWithValue("@TinhTrang", tinhTrang);

        //            try
        //            {
        //                conn.Open();
        //                cmd.ExecuteNonQuery();

        //                MessageBox.Show("✔ Sửa thanh toán thành công!");

        //                // Nếu bạn muốn load lại bảng → gọi hàm load grid
        //                // LoadThanhToan();
        //            }
        //            catch (Exception ex)
        //            {
        //                MessageBox.Show("Lỗi: " + ex.Message);
        //            }
        //        }
        //    }
    }
}

