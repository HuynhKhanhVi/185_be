using AIDI.Define;
using AIDI.JS.Filters;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace AIDI.JS.Calendars
{
    public class CreateCalendarJS
    {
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
        public int JoinType { get; set; }

        public List<string> JoinIDs { get; set; }
        public List<UserItem> UserIDs { get; set; }

        public List<IFormFile> Files { get; set; }

        public List<FileShares> FileShares { get; set; }
    }

    public class FileShares
    {
        public string filePath {  get; set; }
        public string name { get; set; }
        public string extension { get; set; }
        public int size { get; set; }
    }

    public class UserItem
    {
        public string id { get; set; }
        public string departmentId { get; set; }
    }
}
