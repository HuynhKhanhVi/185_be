using AIDI.Define;
using AIDI.JS.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Files
{
    public class DeleteFileJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.IDsEmpty)]
        public List<string> IDs { get; set; }

        public string Password { get; set; }
    }
}
