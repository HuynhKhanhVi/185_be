using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.RolesDepartments
{
    [Table("RolesDepartment")]
    public class RolesDepartments
    {
        [Key]
        [Required]
        public string ID { get; set; }
        public string RoleID { get; set; }
        public string DepartmentID { get; set; }
    }
}
