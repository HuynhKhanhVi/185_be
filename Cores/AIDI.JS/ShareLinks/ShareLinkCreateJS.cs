using AIDI.Define;
using AIDI.JS.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.ShareLinks
{
    public class ShareLinkCreateJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.ShareLink.RefIDEmpty)]
        public string RefID { get; set; }

        public string Password { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.ShareLink.TypeEmpty, exists: new object
            [] { (int)ShareLinkConstants.Types.Folder, (int)ShareLinkConstants.Types.File })]
        public int? Type { get; set; }
    }
}
