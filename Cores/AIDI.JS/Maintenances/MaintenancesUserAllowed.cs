using AIDI.Define;
using AIDI.JS.Filters;
using System.Collections.Generic;

namespace AIDI.JS.Maintenances
{
    public class MainTenanceAllowedUserJS
    {
        [Validator(
            isRequire: true,
            messageRequire: LanguageConstants.KeyFiles.Maintenances.UserListEmpty
        )]
        public List<string> AllowedUsers { get; set; }
    }
}
