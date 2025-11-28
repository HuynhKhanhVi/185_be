using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.FolderRoles
{
    [Table("FolderRoles")]
    public class FolderRoleModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string DepartmentID { get; set; }

        public string UserID { get; set; }

        public string FolderID { get; set; }

        public int? Type { get; set; }

        [NotMapped]
        public string UserAvatar { get; set; }

        [NotMapped]
        public string UserFullName { get; set; }

        [NotMapped]
        public string DepartmentName { get; set; }
    }
}
