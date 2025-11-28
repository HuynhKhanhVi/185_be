using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.Chat
{
    [Table("Chats")]
    public class ChatModels
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public int Type { get; set; }  // 0 = private, 1 = group, etc.
        public string? Avatar { get; set; }
        public string CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        [NotMapped]
        public int CountUser { get; set; }
        [NotMapped]
        public string LastMessage { get; set; }
        [NotMapped]
        public DateTime? LastMessageDate { get; set; }
        [NotMapped]
        public string LastMessageSender { get; set; }
        public bool IsAI { get; set; } = false;
        public string UserID { get; set; }
        public int EventType { get; set; }
        public DateTime? PinDate { get; set; }
        public string LinkId { get; set; }
        public int MessageType { get; set; }
    }
}
