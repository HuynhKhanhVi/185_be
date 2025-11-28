using AIDI.Define;
using AIDI.JS.Filters;
using System;
using System.ComponentModel;

namespace AIDI.JS.Calendars
{
    public class UpdateTimeEventCalendarJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Global.DataInvalid)]
        public string ID { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Calendar.FromTimeEmpty)]
        public DateTime FromTime { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Calendar.ToTimeEmpty)]
        public DateTime ToTime { get; set; }
    }
}