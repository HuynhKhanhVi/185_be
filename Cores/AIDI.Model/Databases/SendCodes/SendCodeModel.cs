using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.SendCodes
{
    [Table("SendCodes")]
    public class SendCodeModel
    {
        [Key]
        [Required]
        public string ID { get; set; }
        
        public string Code { get; set; }

        public string DataID { get; set; }

        public string TemplateID { get; set; }

        public DateTime? SendDate { get; set; }

        public string Type { get; set; }

        public DateTime? ConfirmedDate { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }
    }
}
