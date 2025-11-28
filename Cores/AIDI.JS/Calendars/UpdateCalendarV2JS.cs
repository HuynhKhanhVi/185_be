using AIDI.Define;
using AIDI.JS.Filters;
using System;

namespace AIDI.JS.Calendars
{
    public class UpdateCalendarV2JS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Global.DataInvalid)]
        public string ID { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Calendar.NameEmpty)]
        public string Name { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Calendar.TypeEmpty, isExist: true, messageExist: LanguageConstants.KeyFiles.Calendar.TypeInvalid, exists: new object[] { (int)CalendarConstants.Types.Meeting, (int)CalendarConstants.Types.Collaborate, (int)CalendarConstants.Types.Other })]
        public int? Type { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Calendar.DescriptionEmpty)]
        public string Description { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Calendar.FromTimeEmpty)]
        public DateTime? FromTime { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Calendar.ToTimeEmpty)]
        public DateTime? ToTime { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Calendar.JoinTypeEmpty, isExist: true, messageExist: LanguageConstants.KeyFiles.Calendar.JoinTypeInvalid, exists: new object[] { (int)CalendarConstants.JoinTypes.Department, (int)CalendarConstants.JoinTypes.User, (int)CalendarConstants.JoinTypes.Personal })]
        public int? JoinType { get; set; }
    }
}
