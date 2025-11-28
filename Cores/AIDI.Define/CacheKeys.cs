using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public static class CacheKeyConstants
    {
        public static string FieldStartWith = "Field";

        public static string PriceStartWith = "Price";

        public static string ProvinceID = "ProvinceID";

        public static string ServerID = "ServerID";

        public static string Menu = "Menu";

        public static string Cancels = "Cancels.{0}";

        public static string STORAGE_TIME = "StorageTime";

        public class DDoS
        {
            public static string DDOS = "DDoS";

            public static string DDOS_IP_LOCK = "DDoS.Lock";

            public static string DDOS_IP_METHOD = "DDoS;{0};{1}";

            public static string DDOS_USERNAME = "DDOS_USERNAME_{0}";
        }

        public class User
        {
            public static string UserLogin = "UserLogin.{0}.";

            public static string CustomerID = "UserCustomerID.{0}.";

            public static string UserRoles = "UserRoles.{0}.";

            public static string UserStartWith = "User";

            public static string UserToken = "UserToken.{0}.";

            public static string UserRefreshToken = "UserRefreshToken.{0}";

            public static string UserCharge = "UserCharge.{0}";

            public static string UserBlock = "UserBlock.{0}";

            public static string Permission = "Permission.{0}.";
        }
    }
}
