using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Borrows
{
    [Table("Borrows")]
    public class BorrowModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public int? Status { get; set; }

        public string UserBorrowID { get; set; }

        public DateTime? RequestedDate { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ModifiedBy { get; set; }

        public string UserID { get; set; }

        public string DepartmentID { get; set; }

        public int? Type { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
