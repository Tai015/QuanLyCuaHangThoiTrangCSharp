using System.Data;
using Microsoft.Data.SqlClient;

namespace DAO
{
    public static class SqlHelper
    {
        public static int ExecuteNonQuery(String sql, params SqlParameter[] parameters)
        {
            using var conn = MyConnection.Instance.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            foreach(SqlParameter param in parameters)
            {
                cmd.Parameters.Add(param);
            }
            return cmd.ExecuteNonQuery();
        }
        public static DataTable ExecuteQuery(String sql, params SqlParameter[] parameters)
        {
            using var conn = MyConnection.Instance.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            foreach(SqlParameter param in parameters)
            {
                cmd.Parameters.Add(param);
            }
            using var rd = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(rd);
            return dt;
        }
        
    }
}