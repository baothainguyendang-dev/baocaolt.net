
using System;
using System.Data;
using QuanLyBanXoi.DAL;

namespace QuanLyBanXoi.BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAL _dal = new HoaDonDAL();

        // Xử lý thanh toán
        public (bool Success, string Message, int MaHD) ThanhToan(
            string tenKhach,
            string ghiChu,
            DataTable chiTiet)
        {
            try
            {
                // 1. Kiểm tra giỏ hàng
                if (chiTiet == null || chiTiet.Rows.Count == 0)
                {
                    return (false, "Giỏ hàng đang trống!", 0);
                }

                // 2. Kiểm tra và tính tổng tiền
                decimal tongTien = 0;

                foreach (DataRow row in chiTiet.Rows)
                {
                    int soLuong = Convert.ToInt32(row["SoLuong"]);
                    decimal giaMon = Convert.ToDecimal(row["DonGiaMon"]);
                    decimal giaTopping = Convert.ToDecimal(row["DonGiaTopping"]);
                    decimal thanhTien = Convert.ToDecimal(row["ThanhTien"]);

                    if (soLuong <= 0 || giaMon < 0 || giaTopping < 0)
                    {
                        return (false, "Thông tin món hàng không hợp lệ!", 0);
                    }

                    decimal thanhTienDung = (giaMon + giaTopping) * soLuong;

                    if (thanhTien != thanhTienDung)
                    {
                        return (false, "Thành tiền của món hàng không chính xác!", 0);
                    }

                    tongTien += thanhTien;
                }

                if (tongTien <= 0)
                {
                    return (false, "Tổng tiền không hợp lệ!", 0);
                }

                // 3. Lưu hóa đơn xuống Database
                int maHD = _dal.LuuHoaDon(
                    tenKhach,
                    tongTien,
                    ghiChu,
                    chiTiet);

                // 4. Trả kết quả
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
