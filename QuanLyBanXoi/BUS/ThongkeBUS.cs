using System;
using System.Data;
using QuanLyBanXoi.DAL;

namespace QuanLyBanXoi.BUS
{
    public class ThongKeBUS
    {
        private readonly ThongKeDAL _dal = new ThongKeDAL();

        public DataTable LayHoaDon(DateTime tu, DateTime den)
        {
            if (tu.Date > den.Date)
                throw new ArgumentException("Từ ngày phải nhỏ hơn hoặc bằng Đến ngày.");
            return _dal.LayHoaDon(tu, den);
        }

        public DataTable LayChiTiet(int maHD) => _dal.LayChiTiet(maHD);

        public bool DoiTrangThai(int maHD, string cu, string moi) =>
            _dal.DoiTrangThai(maHD, cu, moi) > 0;

        // Chỉ cộng tiền các đơn đã hoàn thành
        public decimal TinhDoanhThu(DataTable hoaDon)
        {
            decimal tong = 0;
            foreach (DataRow dong in hoaDon.Rows)
                if (dong["TrangThai"].ToString() == "Hoàn thành")
                    tong += Convert.ToDecimal(dong["TongTien"]);
            return tong;
        }
    }
}