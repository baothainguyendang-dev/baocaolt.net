using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyBanXoi.DAL
{
    public class DonHangDAL
    {
        private readonly string connectionString =
            @"Server=.\SQLEXPRESS;Database=QuanLyBanXoi;Trusted_Connection=True;TrustServerCertificate=True;";

        // Tra cứu thông tin hóa đơn theo mã vận đơn
        public DataTable TraCuuDonHang(string maVanDon)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"
                    SELECT MaHD, MaVanDon, NgayLap, TenKhach, TongTien, GhiChu
                    FROM HoaDon
                    WHERE MaVanDon = @MaVanDon";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaVanDon", SqlDbType.VarChar, 50).Value = maVanDon;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        // Lấy chi tiết món trong hóa đơn
        public DataTable LayChiTietDonHang(int maHD)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"
                    SELECT
                        c.MaMon,
                        m.TenMon,
                        c.SoLuong,
                        c.ToppingKem AS Topping,
                        c.ThanhTien
                    FROM ChiTietHoaDon c
                    INNER JOIN MonXoi m ON c.MaMon = m.MaMon
                    WHERE c.MaHD = @MaHD";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaHD", SqlDbType.Int).Value = maHD;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }
    }
}