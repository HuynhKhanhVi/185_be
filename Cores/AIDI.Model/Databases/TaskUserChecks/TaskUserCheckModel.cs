using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.TaskUserChecks
{
    [Table("TaskUserChecks")]
    public class TaskUserCheckModel
    {
        public string ID { get; set; }
        public string DepartmentID { get; set; }
        public string UserID { get; set; }
        public string TaskID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool? IsDeleted { get; set; }
        public int? Status { get; set; }
        public DateTime? CheckedDate { get; set; }
        public bool IsForDepartment { get; set; }
    }
}
