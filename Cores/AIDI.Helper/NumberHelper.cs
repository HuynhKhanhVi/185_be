using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AIDI.Helpers
{
    public static class NumberHelper
    {
        public static string FormatNumber(this int? value)
        {
            return (value ?? 0).ToString("#,##0");
        }
    }
}
