using AIDI.Define;
using AIDI.JS.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.ShareLinks
{
    public class ShareLinkChangeStatusJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.ShareLink.RefIDEmpty)]
        public string RefID { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.ShareLink.StatusInvalid, exists: new object
          [] { (int)ShareLinkConstants.Statuses.Enable, (int)ShareLinkConstants.Statuses.Disable })]
        public int Status { get; set; }
    }
}
