using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Documents
{
    [Table("InternalDocumentsFiles")]
    public class InternalDocumentsFiles
    {
        [Key]
        [Required]
        public string ID { get; set; }
        public string InternalDocumentsID { get; set; }
        public string File { get; set; }
        public string FileName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public double? Size { get; set; }
        public string Extension { get; set; }
        public int Type { get; set; }
        public int TypeFile { get; set; }
        public string CreatedBy { get; set; }

    }
}
