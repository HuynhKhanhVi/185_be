using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.TaskDepartments
{
    [Table("TaskDepartments")]
    public class TaskDepartments
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string DepartmentID { get; set; } = null;

        public string TaskID { get; set; } = null;

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; } = null;

        public DateTime? ModifiedDate { get; set; } = null;

        public string ModifiedBy { get; set; } = null;

        public bool IsDeleted { get; set; } = false;

    }
}
