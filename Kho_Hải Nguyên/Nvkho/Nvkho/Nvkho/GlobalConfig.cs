using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nvkho
{
    internal class GlobalConfig
    {
        public static string connectionString = "Server=A208PC09;Database=CuaHangDienThoai;User Id=login_kho;Password=123;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            return conn;
        }
    }
}
