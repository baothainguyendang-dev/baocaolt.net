
using System;
using System.Data;
using QuanLyBanXoi.DAL;

namespace QuanLyBanXoi.BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAL _dal = new HoaDonDAL();

        public (bool Success, string Message, int MaHD) ThanhToan(
            string tenKhach,
            string ghiChu,
            DataTable chiTiet)
        {
            try
            {
                // Kiểm tra giỏ hàng
                if (chiTiet == null || chiTiet.Rows.Count == 0)
                {
                    return (false, "Giỏ hàng đang trống!", 0);
                }

                // Tính tổng tiền
                decimal tongTien = 0;

                foreach (DataRow row in chiTiet.Rows)
                {
                    int soLuong = Convert.ToInt32(row["SoLuong"]);
                    decimal thanhTien = Convert.ToDecimal(row["ThanhTien"]);

                    if (soLuong <= 0 || thanhTien <= 0)
                    {
                        return (false, "Thông tin món hàng không hợp lệ!", 0);
                    }

                    tongTien += thanhTien;
                }

                if (tongTien <= 0)
                {
                    return (false, "Tổng tiền không hợp lệ!", 0);
                }

                // Lưu hóa đơn
                int maHD = _dal.LuuHoaDon(
                    tenKhach,
                    tongTien,
                    ghiChu,
                    chiTiet);

                return (
                    true,
                    "Thanh toán thành công! Mã hóa đơn: " + maHD,
                    maHD);
            }
            catch (Exception ex)
            {
                return (
                    false,
                    "Thanh toán thất bại: " + ex.Message,
                    0);
            }
        }
    }
}
