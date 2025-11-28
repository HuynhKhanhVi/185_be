using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.BackupLogs
{
    public class BackupSetupJS
    {
        public string Time { get; set; }

        public string TimeType { get; set; }
    }
    
    public class RestoreSetupJS
    {
        public string BackupID { get; set; }

        public string Reasons { get; set; }
    }
}
