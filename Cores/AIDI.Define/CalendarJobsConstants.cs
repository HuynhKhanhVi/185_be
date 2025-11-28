namespace AIDI.Define
{
    public class CalendarJobsConstants
    {
        public enum Status
        {
            Active = 0, // Active
            Canceled = 1, // Canceled
            Finished = 2, // Finished
        }

        public enum Type
        {
            AutoRejectUnconfirmedUsers = 0, // Tự động từ chối tham gia không lý do
            LockEventAfterEndDate = 1, // Khóa sự kiện sau vài ngày theo setting
            NotifyUpcomingEvents = 2, // Thông báo sự kiện sắp đến
            NotifyStartEvents = 3, // Thông báo sự kiện đã bắt đầu
            LockEventAfterFinish = 4, // Thông báo sự kiện đã bắt đầu
        }
    }
}