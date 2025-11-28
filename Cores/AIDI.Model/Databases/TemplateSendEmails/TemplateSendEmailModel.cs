using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.TemplateSendEmails
{
    [Table("TemplateSendEmailS")]
    public class TemplateSendEmailModel
    {
        [Key]
        [Required]
        public string ID { get; set; } // varchar(50), Unchecked = NOT NULL

        public string Key { get; set; } // varchar(100), Checked = NULLABLE

        public string Subject { get; set; }

        public string Content { get; set; } // nvarchar(MAX), Checked = NULLABLE

        public bool? IsDeleted { get; set; } // bit, Checked = NULLABLE

        public DateTime? CreatedDate { get; set; } // datetime, Unchecked = NOT NULL

        public string CreatedBy { get; set; } // varchar(50), Checked = NULLABLE

        public DateTime? ModifiedDate { get; set; } // datetime, Checked = NULLABLE

        public string ModifiedBy { get; set; } // varchar(50), Checked = NULLABLE
    }
}
