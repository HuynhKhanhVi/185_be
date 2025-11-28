using AIDI.Define;
using AIDI.JS.Filters;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Tasks
{
    public class UpdateTaskJS
    {
        public string ID { get; set; }

        //public string Name { get; set; }

        //public string Content { get; set; }

        //public DateTime? FromTime { get; set; }

        //public DateTime? ToTime { get; set; }

        //public List<IFormFile> Files { get; set; }

        //public List<UserTaskJS> Users { get; set; }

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

        public string Users { get; set; }

        public string Reason { get; set; }

        public string ListDeletedFile { get; set; }

        public string ListDeletedFileShare { get; set; }

        public string ListDeletedUser { get; set; }

        public bool IsUserCheck { get; set; } = false;
    }
}
