using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace AIDI.Helpers
{
    public static class DateTimeHelper
    {
        public static DateTime ResetTime(DateTime dateTime)
        {
            return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day);
        }

        public static DateTime GetDateTimeUSPostToDB(DateTime dateTime)
        {
            return dateTime.AddHours(12);
        }

        public static string GetUTCOffsetUSConvertFromDB()
        {
            return "-05:00";
        }

        public static long GetUnixTimeSecond(DateTime dateTime)
        {
            return ((DateTimeOffset)dateTime).ToUnixTimeSeconds();
        }

        public static string GetUTCOffset()
        {
            TimeSpan utcOffset = TimeZoneInfo.Local.GetUtcOffset(new DateTime());

            string increaseOrDecrease = "";

            if (utcOffset.Hours >= 0)
            {
                increaseOrDecrease = "+";
            }
            else
            {
                increaseOrDecrease = "-";
            }

            string hour = utcOffset.Hours.ToString();
            string minute = utcOffset.Minutes.ToString();

            hour = hour.Replace("+", "").Replace("-", "");
            minute = minute.Replace("+", "").Replace("-", "");

            if (hour.Length == 1)
            {
                hour = "0" + hour;
            }

            if (minute.Length == 1)
            {
                minute = minute + "0";
            }

            return increaseOrDecrease + hour + ":" + minute;
        }

        public static int GetQuarter(this DateTime dateTime)
        {
            int quarter = 0;

            int month = dateTime.Month;

            if (month >= 1 && month <= 3)
            {
                quarter = 1;
            } 
            else if (month >= 4 && month <= 6)
            {
                quarter = 2;
            }
            else if (month >= 7 && month <= 9)
            {
                quarter = 3;
            }
            else if (month >= 10 && month <= 12)
            {
                quarter = 4;
            }

            return quarter;
        }

        public static int GetWeekNumberOfMonth(this DateTime dateTime)
        {
            dateTime = dateTime.Date;

            DateTime firstMonthDay = new DateTime(dateTime.Year, dateTime.Month, 1);

            DateTime firstMonthMonday = firstMonthDay.AddDays((DayOfWeek.Monday + 7 - firstMonthDay.DayOfWeek) % 7);

            if (firstMonthMonday > dateTime)
            {
                firstMonthDay = firstMonthDay.AddMonths(-1);

                firstMonthMonday = firstMonthDay.AddDays((DayOfWeek.Monday + 7 - firstMonthDay.DayOfWeek) % 7);
            }

            return (dateTime - firstMonthMonday).Days / 7 + 1;
        }

        public static int GetWeekNumberOfYear(this DateTime dateTime)
        {
            //DayOfWeek day = CultureInfo.InvariantCulture.Calendar.GetDayOfWeek(dateTime);

            //if (day >= DayOfWeek.Monday && day <= DayOfWeek.Wednesday)
            //{
            //    dateTime = dateTime.AddDays(3);
            //}

            //return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(dateTime, CalendarWeekRule.FirstDay, DayOfWeek.Monday);

            CultureInfo cultureInfo = CultureInfo.CurrentCulture;

            Calendar calendar = cultureInfo.Calendar;

            CalendarWeekRule calendarWeekRule = cultureInfo.DateTimeFormat.CalendarWeekRule;

            DayOfWeek dayOfWeek = cultureInfo.DateTimeFormat.FirstDayOfWeek;

            return calendar.GetWeekOfYear(dateTime, calendarWeekRule, dayOfWeek);
        }

        public static DateTime GetFirstDayOfMonth(this DateTime dtInput)
        {
            DateTime dtResult = dtInput;

            dtResult = dtResult.AddDays((-dtResult.Day) + 1);

            return dtResult;
        }
        public static DateTime GetLastDayOfMonth(DateTime dtInput)
        {
            DateTime dtResult = dtInput;

            dtResult = dtResult.AddMonths(1);

            dtResult = dtResult.AddDays(-(dtResult.Day));

            return dtResult;
        }

        public static int GetWeekNumber(this DateTime time)
        {
            CultureInfo ciCurr = CultureInfo.CurrentCulture;

            int weekNum = ciCurr.Calendar.GetWeekOfYear(time, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

            return weekNum;
        }

        public static DateTime StartOfWeek(this DateTime dt, DayOfWeek startOfWeek)
        {
            int diff = (7 + (dt.DayOfWeek - startOfWeek)) % 7;

            return dt.AddDays(-1 * diff).Date;
        }

        public static DateTime StartOfWeek(this int weekNum, DayOfWeek startOfWeek)
        {
            var tmp = DateTime.Now.AddDays((weekNum * 7) - DateTime.Now.DayOfYear);

            return tmp.StartOfWeek(startOfWeek);
        }

        public static int GetTime(this DateTime dateTime)
        {
            TimeSpan timeSpan = (dateTime.ToUniversalTime() - new DateTime(1970, 1, 1));

            return (int)(timeSpan.TotalMilliseconds + 0.5);
        }
    }
}
