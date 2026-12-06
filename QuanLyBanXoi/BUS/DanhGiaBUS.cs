
using System;
using QuanLyBanXoi.DAL;

namespace QuanLyBanXoi.BUS
{
    public class DanhGiaBUS
    {
        private readonly DanhGiaDAL _dal = new DanhGiaDAL();

        // Kiểm tra hóa đơn đã được đánh giá chưa
        public bool KiemTraDaDanhGia(int maHD)
        {
            if (maHD <= 0)
                return false;

            return _dal.KiemTraDaDanhGia(maHD);
        }

        // Gửi đánh giá đơn hàng
        public (bool Success, string Message) GuiDanhGia(
            int maHD,
            int soSao,
            string nhanXet)
        {
            try
            {
                if (maHD <= 0)
                    return (false, "Mã hóa đơn không hợp lệ!");

                if (soSao < 1 || soSao > 5)
                    return (false, "Số sao phải từ 1 đến 5!");

                if (nhanXet != null && nhanXet.Trim().Length > 500)
                    return (false, "Nhận xét không được vượt quá 500 ký tự!");

                if (_dal.KiemTraDaDanhGia(maHD))
                    return (false, "Đơn hàng này đã được đánh giá!");

                bool ketQua = _dal.ThemDanhGia(
                    maHD,
                    soSao,
                    nhanXet
                );

                if (ketQua)
                    return (true, "Gửi đánh giá thành công!");

                return (false, "Không thể lưu đánh giá!");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi đánh giá: " + ex.Message);
            }
        }
    }
}
