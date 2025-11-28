using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.CalendarJoins
{
    [Table("CalendarJoins")]
    public class CalendarJoinModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string DepartmentID { get; set; }

        public string UserID { get; set; }

        public int? AcceptType { get; set; }

        public string CalendarID { get; set; }

        public string RefuseContent { get; set; }

        public DateTime? AcceptDated { get; set; }

        public DateTime? RefuseDated { get; set; }

        public DateTime? DeletedDate { get; set; }

        public string DeletedBy { get; set; }

        public bool? IsDeleted { get; set; }

        [NotMapped]
        public string FullName { get; set; }

        [NotMapped]
        public string RoleName { get; set; }

        [NotMapped]
        public string Avatar { get; set; }

        [NotMapped]
        public string DepartmentName { get; set; }
    }
}
