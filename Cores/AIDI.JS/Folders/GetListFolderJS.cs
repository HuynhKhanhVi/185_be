using AIDI.Define;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Folders
{
    public class GetListFolderJS
    {
        public int Page { get; set; }

        public int PageSize { get; set; } = PageSizeConstants.FOLDER;

        public int TypeShare { get; set; } = 0;

        public string ParentID { get; set; }

        public string Keyword { get; set; }

        public int? Sort { get; set; }

        public int? Type { get; set; }

        public string Password { get; set; }

        public GetListFileFilterJS Filters { get; set; }
    }
}
