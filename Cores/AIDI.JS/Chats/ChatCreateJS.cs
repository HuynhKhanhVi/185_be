using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Chats
{
    public class ChatCreateJS
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public int Type { get; set; }  // 1 = private, 2 = group, etc.
        public IFormFile Avatar { get; set; }
        public string ChatUsers { get; set; }
    }

    public class ChatUserJS
    {
        public string ID { get; set; }
        public string UserID { get; set; }
        public int Role { get; set; }
        public string AddBy { get; set; }
        public string ChatID { get; set; }
    }

    public class ChatMessageCreateJS
    {
        public string ID { get; set; }
        public string SenderID { get; set; }
        public string ChatID { get; set; }
        public string Content { get; set; }
        public string ReplyToID { get; set; }
        public int MessageType { get; set; }
        public List<IFormFile> Files { get; set; }
        public bool IsAI { get; set; } = false;
        public string ChatUsers { get; set; }
        public string ChatLinks { get; set; }
        public string EventID { get; set; }
        public int? EventType { get; set; }
        public string Avatar { get; set; }
        public string File { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ChatFiles { get; set; }
        public string ListUserJoinRemind { get; set; }
        public string LinkId { get; set; }
        public int ChatType { get; set; }
        public string SenderName { get; set; }
    }

    public class InsertMemberJS
    {
        public string chatID { get; set; }
        public List<string> userIDs { get; set; }
    }

    public class UnPinMess
    {
        public List<string> messageID { get; set; }
        public List<string> eventID { get; set; }

    }
}
