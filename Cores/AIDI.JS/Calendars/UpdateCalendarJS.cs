using AIDI.Define;
using AIDI.JS.Filters;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace AIDI.JS.Calendars
{
    public class UpdateCalendarJS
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

        public string Link { get; set; }

        public string Place { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Calendar.JoinTypeEmpty, isExist: true, messageExist: LanguageConstants.KeyFiles.Calendar.JoinTypeInvalid, exists: new object[] { (int)CalendarConstants.JoinTypes.Department, (int)CalendarConstants.JoinTypes.User, (int)CalendarConstants.JoinTypes.Personal })]
        public int? JoinType { get; set; }

        public List<string> JoinIDs { get; set; } // departments

        public List<UserItem> UserIDs { get; set; } // user id

        public List<string> DeletedJoinIDs { get; set; }

        public List<UserItem> DeletedUserIDs { get; set; }

        public List<IFormFile> Files { get; set; } // File Local

        public List<FileShares> FileShares { get; set; }

        public List<string> FileDeleteLocalIds { get; set; } // File Local

        public List<string> FileDeleteShareIds { get; set; }
    }
}
