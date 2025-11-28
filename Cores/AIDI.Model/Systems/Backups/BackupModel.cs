using AIDI.Model.Systems.Databases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Systems.Backups
{
    public class BackupModel
    {
        public string Server { get; set; }

        public string Connection { get; set; }

        public List<DatabaseModel> Databases { get; set; }
    }
}
