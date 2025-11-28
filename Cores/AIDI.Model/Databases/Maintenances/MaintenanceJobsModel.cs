using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.Maintenances
{
    [Table("MaintenanceJobs")]
    public class MaintenanceJobsModel
    {
        [Key]
        public string ID { get; set; }
        public string MaintenanceID { get; set; }
        public string JobID { get; set; }
        public DateTime Deadline { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int Status { get; set; }
        public int Type { get; set; }
    }
}
