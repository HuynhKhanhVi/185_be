using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using AIDI.Model.Databases.EmailFiles;
namespace AIDI.Model.Databases.Emails
{
    [Table("Emails")]
    public class Email
    {
        [Key]
        [Required]
        public string Id { get; set; }
        public string Header { get; set; }
        public string From { get; set; }
        public string Body { get; set; }
        public string To { get; set; }
        public string CreatedBy { get; set; } 
        public bool isStatus { get; set; }
    }
}
