using AIDI.Define;
using AIDI.JS.Filters;
using AIDI.Model.Databases.BorrowAssets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Borrows
{
    public class BorrowApproveJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Global.DataInvalid)]
        public string ID { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Borrow.AssetEmpty)]
        public List<BorrowAssetModel> BorrowAssets { get; set; }
    }
}
