using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.SettingSendEmails
{
    [Table("SettingSendEmails")]
    public class SettingSendEmailModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string Email { get; set; }

        public string Name { get; set; }

        public string AppPasswordGoogle { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ModifiedBy { get; set; }  
    }
}
