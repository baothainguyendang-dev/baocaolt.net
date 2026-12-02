using System;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient; // Nếu project dùng System.Data.SqlClient thì đổi thành: using System.Data.SqlClient;

namespace QuanLyBanXoi.DAL
{
    public class DBConnect
    {
        // Đọc chuỗi kết nối từ file App.config
        public static string strCon = ConfigurationManager.ConnectionStrings["QuanLyBanXoiConn"]?.ConnectionString
            ?? @"Server=.\SQLEXPRESS;Database=QuanLyBanXoi;Integrated Security=True;TrustServerCertificate=True;";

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

        // Hàm lấy dữ liệu (SELECT) trả về DataTable
        public DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null)
        {
            DataTable data = new DataTable();
            using (SqlConnection connection = new SqlConnection(strCon))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(data);
                    }
                }
            }
            return data;
        }

        // Hàm thực thi INSERT, UPDATE, DELETE trả về số dòng bị ảnh hưởng
        public int ExecuteNonQuery(string query, SqlParameter[]? parameters = null)
        {
            int rowsAffected = 0;
            using (SqlConnection connection = new SqlConnection(strCon))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    rowsAffected = command.ExecuteNonQuery();
                }
            }
            return rowsAffected;
        }
    }
}