using System;
using System.Data;
using QuanLyBanXoi.DAL;

namespace QuanLyBanXoi.BUS
{
    public class DonHangBUS
    {
        private readonly DonHangDAL _dal = new DonHangDAL();

        // Tra cứu bằng mã vận đơn dạng chuỗi (VD: XOI00000003)
        public DataTable TraCuuDonHang(string maVanDon)
        {
            if (string.IsNullOrWhiteSpace(maVanDon))
                throw new Exception("Vui lòng nhập mã vận đơn!");

            return _dal.TraCuuDonHang(maVanDon.Trim());
        }

        // Lấy chi tiết đơn hàng bằng mã hóa đơn
        public DataTable LayChiTietDonHang(int maHD)
        {
            if (maHD <= 0)
                throw new Exception("Mã hóa đơn không hợp lệ!");

            return _dal.LayChiTietDonHang(maHD);
        }
    }
}