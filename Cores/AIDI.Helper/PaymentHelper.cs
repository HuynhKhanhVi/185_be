using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Helper
{
    public class PaymentHelper
    {
        public static string GetExpiredDate(string month, string year)
        {
            return month + GetTwoDegitYear(year);
        }

        public static string GetTwoDegitYear(string year)
        {
            if (string.IsNullOrEmpty(year))
            {
                return year;
            }

            if (year.Length == 2)
            {
                return year;
            }

            return year.Substring(year.Length - 2);
        }
    }
}
