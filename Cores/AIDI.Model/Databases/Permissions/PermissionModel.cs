using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Permissions
{
    [Table("Permisions")]
    public class PermissionModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string RoleID { get; set; }

        public string FunctionID { get; set; }

        public string ActionID { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }
    }

    public class PermissionsList
    {
        public string FunctionID { get; set; }
        public string FunctionName { get; set; }
        public string ActionName { get; set; }
        public string FunctionParrentID { get; set; }
        public bool? View { get; set; }
        public bool? Add { get; set; }
        public bool? Edit { get; set; }
        public bool? Delete { get; set; }
        public bool? Verify { get; set; }
        public bool? Refuse { get; set; }
        public bool? Download { get; set; }
        public bool? IsPublic { get; set; }
    }
}
