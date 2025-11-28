using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace AIDI.Model.Databases.Maintenances
{
    [Table("MaintenanceAllowedUsers")]
    public class MaintenanceAllowedUsersModel
    {
        [Key]
        public string ID { get; set; }
        public string UserID { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
