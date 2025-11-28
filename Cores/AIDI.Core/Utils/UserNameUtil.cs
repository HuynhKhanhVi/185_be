using AIDI.Define;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Utils
{
    public class UserNameUtil
    {
        public static bool CheckValid(string username)
        {
            if (string.IsNullOrEmpty(username))
            {
                return false;
            }

            if (username.Length < ConfigConstants.UserName.MIN_LENGTH)
            {
                return false;
            }

            return true;
        }
    }
}
