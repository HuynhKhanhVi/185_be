using AIDI.Define;
using AIDI.JS.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Files
{
    public class CopyFileJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.IDEmpty)]
        public string ID { get; set; }

        public string FolderID { get; set; }
    }
}
