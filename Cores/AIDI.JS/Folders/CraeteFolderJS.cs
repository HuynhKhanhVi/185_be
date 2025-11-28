using AIDI.Define;
using AIDI.Helpers;
using AIDI.JS.Filters;
using AIDI.Model.Databases.Folders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Folders
{
    public class CraeteFolderJS
    {
        private static CraeteFolderJS _instance;

        public static CraeteFolderJS Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new CraeteFolderJS();
                }

                return _instance;
            }
        }

        public static string NameOf_Users => "users";

        public static string NameOf_PasswordHash => "passwordHash";

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Folder.NameEmpty)]   
        public string Name { get; set; }

        public string ParentID { get; set; }

        public bool? IsShare { get; set; }

        public string PasswordHash { get; set; }

        public int? ShareStatus { get; set; }

        public bool? IsLimitTimeShare { get; set; }

        public DateTime? TimeShareFrom { get; set; }

        public DateTime? TimeShareTo { get; set; }

        public string TimeShareFromString { get; set; }

        public string TimeShareToString { get; set; }

        public int? TypeRoleShare { get; set; }

        public bool? IsAcceptWebsiteUseData { get; set; }

        public List<string> DepartmentIDs { get; set; }

        public List<RoleFolderModelJS> UserIDs { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Folder.TypeInvalid)]
        public int? Type { get; set; }
    }
}
