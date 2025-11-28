using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Documents
{
    [Table("InternalDocuments")]
    public class InternalDocuments
    {
        [Key]
        [Required]
        public string ID { get; set; }
      
        public string FileName { get; set; }
        public string DocumentId { get; set; }
        public string DocumentNumber { get; set; }
        public string Classification { get; set; }
        public string UrgencyLevel { get; set; }
        public string RelatedDocuments { get; set; }
        public string ReplacedDocuments { get; set; }
        public string Description { get; set; }
        public string Departments { get; set; }
        public int Status { get; set; } = 1; // Default status is 1 (active)

    }
}
