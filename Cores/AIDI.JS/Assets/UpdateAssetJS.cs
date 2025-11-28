using AIDI.Define;
using AIDI.JS.Filters;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Assets
{
    public class UpdateAssetJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Global.DataInvalid)]
        public string ID { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Asset.NameEmpty)]
        public string Name { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Asset.StatusEmpty)]
        public int? Status { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Asset.StateEmpty)]
        public string State { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Asset.CodeEmpty)]
        public string Code { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Asset.LocationEmpty)]
        public string Location { get; set; }

        public string DepartmentID { get; set; }

        public string UserID { get; set; }

        public IFormFile Avatar { get; set; }

        public List<IFormFile> Files { get; set; }

        public List<string> FileDeleteIds { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Asset.TypeEmpty, isExist: true, messageExist: LanguageConstants.KeyFiles.Asset.TypeInvalid, exists: new object[] { (int)AssetConstants.Types.Department, (int)AssetConstants.Types.User })]
        public int? Type { get; set; }
    }
}
