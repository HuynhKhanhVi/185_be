using AIDI.Define;
using AIDI.JS.Filters;
using AIDI.Model.Databases.Assets;
using AIDI.Model.Databases.BorrowAssets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Borrows
{
    public class BorrowRequestJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Borrow.TypeEmpty, isExist: true, messageExist: LanguageConstants.KeyFiles.Borrow.TypeInvalid, exists: new object[] { (int)AssetConstants.Types.Department, (int)AssetConstants.Types.User })]
        public int? Type { get; set; }

        public string DepartmentID { get; set; }

        public string UserID { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Borrow.AssetEmpty)]
        public List<BorrowAssetModel> BorrowAssets { get; set; }
    }            
}
