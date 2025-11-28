using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.Maintenances
{
    [Table("MaintenanceSessions")]
    public class MaintenanceSessionsModel
    {
        [Key]
        public string ID { get; set; }
        public string Description { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool IsFinished { get; set; }
        public int MaintenanceType { get; set; }
        public string Results { get; set; }
        public string CancelReason { get; set; }
        public string ExtendReason { get; set; }
        public bool IsCountDown { get; set; }

        [NotMapped]
        public string FullName { get; set; }
        [NotMapped]
        public string RoleName { get; set; }
        [NotMapped]
        public int Status { get; set; }
        [NotMapped]
        public string ResultNote { get; set; }
        [NotMapped]
        public string MaintainerName { get; set; }
    }
}
