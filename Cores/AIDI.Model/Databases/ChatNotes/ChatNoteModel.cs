using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.ChatNotes
{
    [Table("ChatNotes")]
    public class ChatNoteModel
    {
        public string? ID { get; set; }
        public string? ChatID { get; set; }
        public string? Note { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsPinned { get; set; }
        [NotMapped]
        public string CreatedName { get; set; }
        public DateTime? PinDate { get; set; }
        [NotMapped]
        public string Avatar { get; set; }
    }
}
