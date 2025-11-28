using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class CustomerConstants
    {
        public enum CarDefaults
        {
            Oto = 1,
            Bike = 2,
            Truck = 3
        }

        public enum ModeDefaults
        {
            Customer = 1,
            Driver = 2
        }


        public class IsWorks
        {
            public static bool No = false;

            public static bool Yes = true;
        }

        public class IsOns
        {
            public static bool No = false;

            public static bool Yes = true;
        }

        public enum ConfirmStatuses
        {
            NotYetConfirm = 0,
            Confirmed = 1,
            NotConfirm = 2,
            New = 3
        }

        public class IsCustomers
        {
            public static bool User = false;

            public static bool Customer = true;
        }
    }
}
