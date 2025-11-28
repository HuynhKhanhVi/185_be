using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AIDI.Core.Utils
{
    public class PhoneNumberUtil
    {
        public static bool CheckValidVietnamese(string phoneNumber)
        {
            // Regex mẫu cho số điện thoại Việt Nam hoặc quốc tế
            string pattern = @"^(?:\+84|0)([3|5|7|8|9])\d{8}$";

            return Regex.IsMatch(phoneNumber, pattern);
        }
    }
}
