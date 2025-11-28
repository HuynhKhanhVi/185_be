using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Templates
{
    [Table("Templates")]
    public class TemplateModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string Type { get; set; }

        public string Content { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ModifiedBy { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
