using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public static class ChargeConstants
    {
        public enum Ids
        {
            Default = '1'
        }

        public static string EnumIdsToString(this Ids value)
        {
            return ((char)value).ToString();
        }
    }
}
