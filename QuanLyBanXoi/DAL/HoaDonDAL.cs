using System.Configuration;
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyBanXoi.DAL
{
    public class HoaDonDAL
    {
        private readonly DBConnect _db = new DBConnect();

        // Lưu hóa đơn và chi tiết hóa đơn
        public int LuuHoaDon(
            string tenKhach,
            decimal tongTien,
            string ghiChu,
            DataTable chiTiet)
        {
            if (chiTiet == null || chiTiet.Rows.Count == 0)
            {
                throw new Exception("Giỏ hàng đang trống!");
            }

            using (SqlConnection conn = DBConnect.GetConnection())
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Thêm hóa đơn
                        string sqlHoaDon = @"
                            INSERT INTO HoaDon
                            (TenKhach, TongTien, GhiChu)
                            OUTPUT INSERTED.MaHD
                            VALUES
                            (@TenKhach, @TongTien, @GhiChu)";

                        int maHD;

                        using (SqlCommand cmd = new SqlCommand(
                            sqlHoaDon, conn, transaction))
                        {
                            cmd.Parameters.Add("@TenKhach",
                                SqlDbType.NVarChar, 100).Value =
                                string.IsNullOrWhiteSpace(tenKhach)
                                ? "Khách lẻ" : tenKhach;

                            SqlParameter pTongTien =
                                cmd.Parameters.Add("@TongTien",
                                SqlDbType.Decimal);

                            pTongTien.Precision = 18;
                            pTongTien.Scale = 0;
                            pTongTien.Value = tongTien;

                            cmd.Parameters.Add("@GhiChu",
                                SqlDbType.NVarChar, 255).Value =
                                string.IsNullOrWhiteSpace(ghiChu)
                                ? DBNull.Value : ghiChu;

                            maHD = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2. Thêm chi tiết hóa đơn
                        string sqlChiTiet = @"
                            INSERT INTO ChiTietHoaDon
                            (MaHD, MaMon, SoLuong, ToppingKem, ThanhTien)
                            VALUES
                            (@MaHD, @MaMon, @SoLuong, @ToppingKem, @ThanhTien)";

                        foreach (DataRow row in chiTiet.Rows)
                        {
                            using (SqlCommand cmd = new SqlCommand(
                                sqlChiTiet, conn, transaction))
                            {
                                cmd.Parameters.Add("@MaHD",
                                    SqlDbType.Int).Value = maHD;

                                cmd.Parameters.Add("@MaMon",
                                    SqlDbType.Int).Value =
                                    Convert.ToInt32(row["MaMon"]);

                                cmd.Parameters.Add("@SoLuong",
                                    SqlDbType.Int).Value =
                                    Convert.ToInt32(row["SoLuong"]);

                                cmd.Parameters.Add("@ToppingKem",
                                    SqlDbType.NVarChar, 255).Value =
                                    row.IsNull("TenTopping")
                                    ? DBNull.Value
                                    : row["TenTopping"];

                                SqlParameter pThanhTien =
                                    cmd.Parameters.Add("@ThanhTien",
                                    SqlDbType.Decimal);

                                pThanhTien.Precision = 18;
                                pThanhTien.Scale = 0;
                                pThanhTien.Value =
                                    Convert.ToDecimal(row["ThanhTien"]);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 3. Hoàn tất giao dịch
                        transaction.Commit();

                        return maHD;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
