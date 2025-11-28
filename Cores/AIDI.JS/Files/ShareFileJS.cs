using AIDI.Define;
using AIDI.JS.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Files
{
    public class ShareFileJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Global.DataInvalid)]
        public List<string> IDs { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.FolderIDEmpty)]
        public string FolderID { get; set; }
    }
}
