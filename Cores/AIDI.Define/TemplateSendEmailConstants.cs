using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class TemplateSendEmailConstants
    {
        public class Keys
        {
            public static string InviteCalendar = "InviteCalendar";

            public static string ShareFolder = "ShareFolder";
        }

        public static string FormatTemplateVariable(string property)
        {
            return "{{" + property + "}}";
        }
    }
}
