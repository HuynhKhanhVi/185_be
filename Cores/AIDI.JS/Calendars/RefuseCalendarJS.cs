using AIDI.Define;
using AIDI.JS.Filters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Calendars
{
    public class RefuseCalendarJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Global.DataInvalid)]
        public string ID { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Calendar.RefuseContentEmpty)]
        public string RefuseContent { get; set; }
    }
}
