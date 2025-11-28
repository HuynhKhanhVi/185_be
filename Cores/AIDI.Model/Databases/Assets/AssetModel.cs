using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Assets
{
    [Table("Assets")]
    public class AssetModel
    {
        [Key]
        [Required]
        public string ID { get; set; }
        
        public string Name { get; set; }

        public bool? IsDeleted { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ModifiedBy { get; set; }

        public int? Status { get; set; }

        public int? State { get; set; }

        public string Code { get; set; }

        public string Location { get; set; }

        public string DepartmentID { get; set; }

        public string UserID { get; set; }

        public string Avatar { get; set; }

        public int? Type { get; set; }
    }
}
