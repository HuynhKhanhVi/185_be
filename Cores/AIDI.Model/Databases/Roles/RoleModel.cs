using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Roles
{
    [Table("Roles")]
    public class RoleModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string Name { get; set; }

        public bool? IsAdmin { get; set; }

        public bool? IsDirector { get; set; }

        public bool? IsDisabled { get; set; }

        public bool? IsDeleted { get; set; }

        public DateTime? CreatedDate { get; set; }
        
        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ModifiedBy { get; set; }

        public int Level { get; set; }

        public bool CanReceiveTask { get; set; }

        public bool CanAssignTask { get; set; }

        public bool CanSeeDepartmentTasks { get; set; }
        public bool IsViceDirector { get; set; }
    }
}
