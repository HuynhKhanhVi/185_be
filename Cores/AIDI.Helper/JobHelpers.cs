using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Helper
{
    public class JobHelpers
    {
        public static class CronHelper
        {
            // Hằng ngày tại giờ phút chỉ định
            public static string DailyAt(DateTime time)
            {
                return $"{time.Minute} {time.Hour} * * *";
            }

            // Hằng tuần vào ngày và giờ phút chỉ định
            public static string WeeklyAt(DateTime time)
            {
                // DayOfWeek: Chủ nhật = 0, Thứ 2 = 1, ... Thứ 7 = 6
                int dayOfWeek = (int)time.DayOfWeek;
                return $"{time.Minute} {time.Hour} * * {dayOfWeek}";
            }

            // Hằng tháng vào ngày + giờ phút chỉ định
            public static string MonthlyAt(DateTime time)
            {
                return $"{time.Minute} {time.Hour} {time.Day} * *";
            }
        }

    }
}
