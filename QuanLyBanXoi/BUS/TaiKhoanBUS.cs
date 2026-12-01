using System;
using QuanLyBanXoi.DAL;
using QuanLyBanXoi.DTO;

namespace QuanLyBanXoi.BUS
{
    public class TaiKhoanBUS
    {
        private readonly TaiKhoanDAL _dal = new TaiKhoanDAL();

        public TaiKhoanDTO? DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap))
                throw new Exception("Vui lòng nhập tên đăng nhập!");
            if (string.IsNullOrWhiteSpace(matKhau))
                throw new Exception("Vui lòng nhập mật khẩu!");

            return _dal.KiemTraDangNhap(tenDangNhap.Trim(), matKhau.Trim());
        }
    }
}