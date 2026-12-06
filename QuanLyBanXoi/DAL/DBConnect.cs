
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyBanXoi.DAL
{
    public class DBConnect
    {
        private readonly string _connectionString =
            @"Server=.\SQLEXPRESS;Database=QuanLyBanXoi;Trusted_Connection=True;TrustServerCertificate=True;";

        public static string strCon =
            @"Server=.\SQLEXPRESS;Database=QuanLyBanXoi;Trusted_Connection=True;TrustServerCertificate=True;";

        public static string connectionString = strCon;

        public SqlConnection conn;

        public DBConnect()
        {
            conn = new SqlConnection(strCon);
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(strCon);
        }

        public static SqlConnection KetNoi()
        {
            return new SqlConnection(strCon);
        }

        public SqlConnection OpenConnection()
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();

            return conn;
        }

        // Lấy dữ liệu SELECT
        public DataTable ExecuteQuery(
            string query,
            SqlParameter[]? parameters = null)
        {
            DataTable data = new DataTable();

            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(data);
                    }
                }
            }

            return data;
        }

        // Thực hiện INSERT, UPDATE, DELETE
        public int ExecuteNonQuery(
            string query,
            SqlParameter[]? parameters = null)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    return command.ExecuteNonQuery();
                }
            }
        }
    }
}
