using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Documents
{
    [Table("HandSignature")]
    public class HandSignatureDocument
    {
        [Key]
        [Required]
        public string ID { get; set; }
        public string SfaffID { get; set; }
        public string SignatureFile { get; set; }
        public string SignatureFileName { get; set; }
        public string Extension { get; set; }
        public double? Size { get; set; }
    }

}
