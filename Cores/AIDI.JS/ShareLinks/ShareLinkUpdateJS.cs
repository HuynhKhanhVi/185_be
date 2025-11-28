using AIDI.Define;
using AIDI.JS.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.ShareLinks
{
    public class ShareLinkUpdateJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.ShareLink.RefIDEmpty)]
        public string RefID { get; set; }

        public string Password { get; set; }
    }
}
