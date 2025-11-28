using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.ChatMessage
{
    [Table("ChatMessages")]
    public class ChatMessageModel
    {
        public string ID { get; set; }
        public string SenderID { get; set; }
        public int MessageType { get; set; }
        public string? ReplyToID { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsUnsend { get; set; }
        public string? Content { get; set; }
        public string ChatID { get; set; }
        [NotMapped]
        public string ChatUsers { get; set; }
        [NotMapped]
        public string ChatFiles { get; set; }
        [NotMapped]
        public string SenderName { get; set; }
        [NotMapped]
        public string SenderAvatar { get; set; }
        [NotMapped]
        public bool IsAI { get; set; } = false;
        public string EventID { get; set; }
        public int? EventType { get; set; }
        public bool IsPin { get; set; }
        [NotMapped]
        public string SeenBy { get; set; }
        [NotMapped]
        public bool NotePin { get; set; }
        public string ListUserJoinRemind { get; set; }
    }

}
