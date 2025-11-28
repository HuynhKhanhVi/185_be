using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class NotificationsConstants
    {
        public enum Type
        {
            Task = 1, // Công việc
            Leave = 2, // Đơn từ
            Calendar = 3, // Lịch
            Documents = 4, //Văn bản
            Storage = 5, // Lưu trữ
            Rating = 6, // Đánh giá xếp hạng
            System = 7, // Bảo trì hệ thống
            Monument = 8, // Lập hồ sơ di tích
            CalendarVersion2 = 9, // Lịch version 2
            Chats = 10, //Chats
            Form = 11, // Form
        }
    }
}
