using Microsoft.Data.SqlClient;

namespace DAO
{
    public sealed class MyConnection
    {
        private static readonly string chuoiKetNoi = "Server = .; Database = QuanLyCuaHangThoiTrang;Trusted_Connection = True;TrustServerCertificate=true";
        private static readonly MyConnection instance = new MyConnection();
        private MyConnection()
        { 
        }
        public static MyConnection Instance => instance;
        
        public SqlConnection GetConnection()
        {
            return new SqlConnection(Environment.GetEnvironmentVariable("TAIFASHION_CONNECTION_STRING") ?? chuoiKetNoi);
        }
        public bool KiemTraKetNoi()
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                return true;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi SQL SERVER: " + ex.Message);
                return false;
            }
        }
    }
}
