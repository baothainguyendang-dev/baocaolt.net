using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyBanXoi.DTO;

namespace QuanLyBanXoi.DAL
{
    public class TaiKhoanDAL
    {
        private readonly DBConnect _db = new DBConnect();

        public TaiKhoanDTO? KiemTraDangNhap(string tenDangNhap, string matKhau)
        {
            string query = "SELECT TenDangNhap, HoTen, Quyen FROM TaiKhoan WHERE TenDangNhap = @user AND MatKhau = @pass";
            SqlParameter[] parameters = {
                new SqlParameter("@user", tenDangNhap),
                new SqlParameter("@pass", matKhau)
            };

            DataTable dt = _db.ExecuteQuery(query, parameters);
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new TaiKhoanDTO
                {
                    TenDangNhap = row["TenDangNhap"].ToString() ?? "",
                    HoTen = row["HoTen"].ToString() ?? "",
                    Quyen = row["Quyen"].ToString() ?? ""
                };
            }
            return null;
        }
    }
}