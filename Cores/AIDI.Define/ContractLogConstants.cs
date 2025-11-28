using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class ContractLogConstants
    {
        public enum Statuses
        {
            Confirmed = 0,
            StartWelcomingGuest = 10,
            ArrivedAtPickupPoint = 20,
            StartTheTrip = 30,
            FinishTheTrip = 40,
            CancelTheTrip = 50
        }

        public static class Descriptions
        {
            public static string DRIVER_CONFIRMED_BOOK_CUSTOMER = "Tài xế xác nhận đặt xe của hành khách";

            public static string START_WELCOMING_GUEST_MOVEMENT = "Tài xế bắt đầu đón khách";

            public static string ARRIVED_AT_THE_POINT_MOVEMENT = "Tài xế đã đến điểm đón khách";

            public static string START_OF_THE_TRIP_MOVEMENT = "Bắt đầu chuyến đi";

            public static string FINISH_THE_TRIP_MOVEMENT = "Kết thúc chuyến đi";

            public static string DRIVER_RATING_CUSTOMER_MOVEMENT = "Tài xế đánh giá hành khách";

            public static string CUSTOMER_RATING_DRIVER_MOVEMENT = "Hành khách đánh giá tài xế";

            public static string START_WELCOMING_GUEST_DELIVERY = "Tài xế bắt đầu đi giao hàng";

            public static string ARRIVED_AT_THE_POINT_DELIVERY = "Tài xế đã đến điểm nhận hàng";

            public static string START_OF_THE_TRIP_DELIVERY = "Bắt đầu giao hàng";

            public static string FINISH_THE_TRIP_DELIVERY = "Kết thúc chuyến đi";

            public static string DRIVER_REQUEST_CANCEL_TRIP = "Tài xế yêu cầu hủy chuyến đi. Lý do:";

            public static string CUSTOMER_REFUSE_REQUEST_CANCEL_TRIP = "Hành khách từ chối yêu cầu hủy chuyến";

            public static string DRIVER_REFUSE_REQUEST_CANCEL_TRIP = "Tài xế từ chối yêu cầu hủy chuyến";

            public static string CUSTOMER_CONFIRM_REQUEST_CANCEL_TRIP = "Hành khách đồng ý yêu cầu hủy chuyến";

            public static string DRIVER_CONFIRM_REQUEST_CANCEL_TRIP = "Tài xế đồng ý yêu cầu hủy chuyến";
        }
    }
}
