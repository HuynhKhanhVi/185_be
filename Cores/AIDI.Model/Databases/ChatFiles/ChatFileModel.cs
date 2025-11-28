using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.ChatFiles
{
    [Table("ChatFiles")]
    public class ChatFileModel
    {
        public string ID { get; set; }
        public string? MessageID { get; set; }
        public string? ChatID { get; set; }
        public string? File { get; set; }
        public string? Extension { get; set; }
        public double Size { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string FileName { get; set; }
    }
}
