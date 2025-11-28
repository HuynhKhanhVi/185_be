using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.Maintenances
{
    [Table("MaintenanceLogs")]
    public class MaintenanceLogsModel
    {
        [Key]
        public string ID { get; set; }
        public string MaintenanceSessionID { get; set; }
        public string UserID { get; set; }
        public string Action { get; set; }
        public DateTime ActionTime { get; set; }
    }
}
