using AIDI.Define;
using AIDI.JS.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Folders
{
    public class UpdateFolderJS : CraeteFolderJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Global.DataInvalid)]
        public string ID { get; set; }
    }
}
