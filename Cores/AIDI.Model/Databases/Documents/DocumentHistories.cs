using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Documents
{
    [Table("DocumentHistories")]
    public class DocumentHistories
    {
        [Key]
        [Required]
        public string ID { get; set; }
        public string TaskID { get; set; }
        public string TaskDocumentID { get; set; }
        public string TaskName { get; set; }
        public int DocumentStatus { get; set; }
        public string UserID { get; set; }
        public string FullName { get; set; }
        public string RoleID { get; set; }
        public string RoleName { get; set; }
        public bool IsDelete { get; set; }
        public DateTime? CreateDate { get; set; }
        public int Type { get; set; }
        public string Reason { get; set; }
    }
}
