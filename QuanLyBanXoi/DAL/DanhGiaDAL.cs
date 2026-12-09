
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyBanXoi.DAL
{
    public class DanhGiaDAL
    {
        private readonly string connectionString =
            @"Server=.\SQLEXPRESS;Database=QuanLyBanXoi;Trusted_Connection=True;TrustServerCertificate=True;";

        // Kiểm tra hóa đơn đã được đánh giá chưa
        public bool KiemTraDaDanhGia(int maHD)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"
                    SELECT COUNT(*)
                    FROM DanhGiaDonHang
                    WHERE MaHD = @MaHD";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaHD", SqlDbType.Int).Value = maHD;

                    conn.Open();

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    return count > 0;
                }
            }
        }

        // Thêm đánh giá đơn hàng
        public bool ThemDanhGia(int maHD, int soSao, string nhanXet)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"
                    INSERT INTO DanhGiaDonHang
                    (MaHD, SoSao, NhanXet)
                    VALUES
                    (@MaHD, @SoSao, @NhanXet)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaHD", SqlDbType.Int).Value = maHD;
                    cmd.Parameters.Add("@SoSao", SqlDbType.Int).Value = soSao;

                    cmd.Parameters.Add("@NhanXet", SqlDbType.NVarChar, 500).Value =
                        string.IsNullOrWhiteSpace(nhanXet)
                        ? (object)DBNull.Value
                        : nhanXet.Trim();

                    conn.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
