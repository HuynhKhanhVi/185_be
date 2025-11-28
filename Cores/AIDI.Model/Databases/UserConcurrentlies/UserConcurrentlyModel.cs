using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.UserConcurrentlies
{
    [Table("UserConcurrentlies")]
    public class UserConcurrentlyModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string UserID { get; set; }

        public string RoleID { get; set; }
        [NotMapped]
        public string RoleName { get; set; }

        public string DepartmentID { get; set; }
        [NotMapped]
        public string DepartmentName { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public string OrganizationID { get; set; }
        [NotMapped]
        public string OrganizationName { get; set; }

        [NotMapped]
        public bool? IsAdmin { get; set; }
    }
}
