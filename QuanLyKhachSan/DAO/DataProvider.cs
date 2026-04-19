using System;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    public class DataProvider
    {
        private static readonly string ConnStr =
            @"Data Source=wang;Initial Catalog=QuanLyKhachSan;Integrated Security=True;";

        private static DataProvider _instance;
        public static DataProvider Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new DataProvider();
                return _instance;
            }
        }
        private DataProvider() { }

        public DataTable ExecuteQuery(string sql, SqlParameter[] prms = null)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                if (prms != null) cmd.Parameters.AddRange(prms);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }


        public int ExecuteNonQuery(string sql, SqlParameter[] prms = null)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (prms != null) cmd.Parameters.AddRange(prms);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public object ExecuteScalar(string sql, SqlParameter[] prms = null)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (prms != null) cmd.Parameters.AddRange(prms);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}