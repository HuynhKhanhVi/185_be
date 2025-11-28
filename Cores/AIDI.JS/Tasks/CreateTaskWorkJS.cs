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
    public class CreateTaskWorkJS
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

        public string Departments { get; set; }

        public string TaskID { get; set; }
    }
}
