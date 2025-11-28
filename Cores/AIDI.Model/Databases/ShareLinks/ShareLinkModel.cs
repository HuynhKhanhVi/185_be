using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.ShareLinks
{
    [Table("ShareLinks")]
    public class ShareLinkModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string Password { get; set; }

        public string Token { get; set; }

        public string RefID { get; set; }

        public int? Type { get; set; }

        public string UserID { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ModifiedBy { get; set; }

        public int? Status { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
