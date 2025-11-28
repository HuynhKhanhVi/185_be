using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Helper
{
    public class PhoneNumberHelper
    {
        public static bool CheckValidPhoneNumberUS(string phoneNumber)
        {
            string digit = phoneNumber.Substring(0, 2);
            string areaCode = phoneNumber.Substring(0, 1);

            if (digit != "+1" && areaCode != "1")
            {
                return false;
            }

            if (phoneNumber.Length != 12 && phoneNumber.Length != 11)
            {
                return false;
            }

            return true;
        }
    }
}
