using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyBanXoi.DAL
{
    public class ThongKeDAL
    {
        private readonly DBConnect _db = new DBConnect();

        // Lấy danh sách hóa đơn theo khoảng ngày
        public DataTable LayHoaDon(DateTime tu, DateTime den)
        {
            return _db.ExecuteQuery(
                @"SELECT MaHD, NgayLap, TenKhach, ISNULL(TongTien, 0) AS TongTien, TrangThai, GhiChu
                  FROM HoaDon
                  WHERE NgayLap >= @tu AND NgayLap < @den
                  ORDER BY NgayLap DESC",
                new[]
                {
                    new SqlParameter("@tu", tu.Date),
                    new SqlParameter("@den", den.Date.AddDays(1))
                });
        }

        // Lấy các món trong một hóa đơn
        public DataTable LayChiTiet(int maHD)
        {
            return _db.ExecuteQuery(
                @"SELECT m.TenMon, c.ToppingKem, c.SoLuong, c.ThanhTien
                  FROM ChiTietHoaDon c
                  LEFT JOIN MonXoi m ON c.MaMon = m.MaMon
                  WHERE c.MaHD = @ma",
                new[] { new SqlParameter("@ma", maHD) });
        }

        // Đổi trạng thái đơn
        public int DoiTrangThai(int maHD, string cu, string moi)
        {
            return _db.ExecuteNonQuery(
                "UPDATE HoaDon SET TrangThai = @moi WHERE MaHD = @ma AND TrangThai = @cu",
                new[]
                {
                    new SqlParameter("@ma", maHD),
                    new SqlParameter("@cu", cu),
                    new SqlParameter("@moi", moi)
                });
        }
    }
}