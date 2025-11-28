using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using AIDI.Model.Databases.EmailFiles;

namespace AIDI.Model.Databases.EmailSignatures
{
    [Table("EmailSignatures")]
    public class EmailSignaturesModel
    {
        [Key]
        public string ID { get; set; }
        public string UserEmail { get; set; }
        public string SignatureName { get; set; }
        public string SignatureContent { get; set; }
        public bool IsDefault { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;
        public bool IsReplyAndForward { get; set; } = false;
    }
}
