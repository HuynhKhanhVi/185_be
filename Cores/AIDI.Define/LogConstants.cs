using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class LogConstants
    {
        public static class Actions
        {
            public static string PREVENT_CUSTOMER = "Chặn";

            public static string REFUSE_BOOK_MOVEMENT = "Từ chối đặt xe";

            public static string REFUSE_BARGAIN_MOVEMENT = "Từ chối trả giá";

            public static string CANCEL_BARGAIN_MOVEMENT = "Hủy trả giá di chuyển";

            public static string CANCEL_BOOK_MOVEMENT = "Hủy đặt xe di chuyển";

            public static string BARGAIN_MOVEMENT = "Trả giá đặt xe di chuyển";

            public static string BOOK_MOVEMENT = "Đặt xe di chuyển";

            public static string CONFIRMED_BOOK_MOVEMENT = "Xác nhận đặt xe";

            public static string REPORT_CUSTOMER = "Tố cáo người dùng";

            public static string ADD_TRIP = "Thêm chuyến đi";

            public static string POST_MOVEMENT = "Đăng tin tìm tài xế di chuyển";

            public static string BOOK_DELIVERY = "Đặt xe giao hàng";

            public static string CANCEL_BARGAIN_DELIVERY = "Hủy trả giá giao hàng";

            public static string CANCEL_BOOK_DELIVERY = "Hủy đặt xe giao hàng";

            public static string REFUSE_BOOK_DELIVERY = "Từ chối đặt xe giao hàng";

            public static string REFUSE_BARGAIN_DELIVERY = "Từ chối trả giá giao hàng";

            public static string CONFIRMED_BOOK_DELIVERY = "Xác nhận giao hàng";

            public static string BARGAIN_DELIVERY = "Trả giá giao hàng";

            public static string REQUEST_CANCEL_TRIP = "Yêu cầu hủy chuyến đi. Lý do:";

            public static string REFUSE_REQUEST_CANCEL_TRIP = "Từ chối yêu cầu hủy chuyến";

            public static string CONFIRM_REQUEST_CANCEL_TRIP = "Đồng ý yêu cầu hủy chuyến";

            public static string RECEIVE_MOVEMENT = "Nhận chuyến";
        }
    }
}
