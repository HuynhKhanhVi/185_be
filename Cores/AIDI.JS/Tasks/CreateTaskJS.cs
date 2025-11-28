using AIDI.Define;
using AIDI.JS.Filters;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace AIDI.JS.Tasks
{
    public class CreateTaskJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Task.NameEmpty)]
        public string Name { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Task.Contentmpty)]
        public string Content { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Task.FromTimeEmpty)]
        public DateTime FromTime { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Task.ToTimeEmpty)]
        public DateTime ToTime { get; set; }

        public List<IFormFile> Files { get; set; }

        public List<TaskFileShares>? FilesShare { get; set; }

        //public List<UserTaskJS> Users { get; set; }
        public string Users { get; set; }
        //public string UserChecks { get; set; }
        public string Departments { get; set; }

        public bool IsOnlyCreate { get; set; }

        public bool IsUserCheck { get; set; } = false;

        public string TaskDocumentID { get; set; }
        public bool IsForDegital { get; set; } = false;
    }

    public class TaskFileShares
    {
        public string filePath { get; set; }
        public string name { get; set; }
        public string extension { get; set; }
        public int size { get; set; }
    }
}
