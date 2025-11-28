using AIDI.Define;
using AIDI.JS.Filters;
using System.ComponentModel;

namespace AIDI.JS.Calendars
{
    public class CalendarActionJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Global.DataInvalid)]
        public string ID { get; set; }
    }
}
