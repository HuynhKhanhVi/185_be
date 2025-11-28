using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class RabbitMQBackupConstants
    {
        public enum Types
        {
            BackupSchedule = 0,
            BackupNow = 1,
            Restore = 2
        }
    }
}
