using AIDI.Define;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Systems.Backups
{
    public class RabbitMQBackupModel
    {
        public string Time { get; set; }

        public string TimeType { get; set; }

        public RabbitMQBackupConstants.Types Type { get; set; }

        public string UserID { get; set; }

        public string BackupID { get; set; }

        public string Reasons { get; set; }
    }
}
