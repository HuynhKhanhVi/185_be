using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.LogSendEmails
{
    [Table("LogSendEmails")]
    public class LogSendEmailModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string Subject { get; set; }

        public string Content { get; set; }

        public int? Status { get; set; }

        public string From { get; set; }

        public string Tos { get; set; }

        public string MetaData { get; set; }

        public string TemplateSendEmailID { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }   

        public DateTime? ModifiedDate { get; set; }

        public string ModifiedBy { get; set; }
    }
}
