using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public static class UserConstants
    {
        public enum Statuses
        {
            Disable,
            Enable,
            DisableTemporary,
            DisableForever
        }

        public enum UserTypes
        {
            System,
            Customer
        }

        public enum BlockTypes
        {
            WrongPassword
        }
    }
}
