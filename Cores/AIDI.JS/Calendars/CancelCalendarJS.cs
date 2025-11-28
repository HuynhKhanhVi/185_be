using AIDI.Define;
using AIDI.JS.Filters;
using System.ComponentModel;

namespace AIDI.JS.Calendars
{
    public class CancelCalendarJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Global.DataInvalid)]
        public string ID { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Calendar.CancelReasonNotEmpty)]
        public string CancelReason { get; set; }
    }
}
