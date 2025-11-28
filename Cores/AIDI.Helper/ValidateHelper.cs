using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AIDI.Helpers
{
    public static class ValidateHelper
    {
        public static bool ValidEmail(this string email)
        {
            try
            {
                MailAddress mailAddress = new MailAddress(email);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsEmail(this string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return false;
            }

            Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");

            Match match = regex.Match(email);

            return match.Success;
        }

        public static bool IsPhone(this string phone)
        {
            if (string.IsNullOrEmpty(phone))
            {
                return false;
            }

            string[] areaCode = new string[] { "032", "033", "034", "035", "036", "037", "038", "039", "070", "079", "077","076","078", "083", "084","085","081","082","056","058","059" };

            bool result = areaCode.Any(x => phone.StartsWith(x));

            return result;
        }

        public static bool IsPasswordValid(this string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return false;
            }

            Regex regex = new Regex(@"^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9]).{8,}$");

            Match match = regex.Match(password);

            var result = match.Success;

            return result;
        }

        public static bool CheckValidatePhoneNumber(this string phoneNumber)
        {
            return Regex.Match(phoneNumber, @"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$").Success;
        }
    }
}
