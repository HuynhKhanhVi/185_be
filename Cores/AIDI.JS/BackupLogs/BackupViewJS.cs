using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.BackupLogs
{
    public class BackupViewJS
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchKey { get; set; } = string.Empty;
        public string[] BackupType { get; set; } = [];
        public string fromDate { get; set; } = null;
        public string toDate { get; set; } = null;
        public int sortType { get; set; } = 1;
    }
}
