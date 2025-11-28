using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.ChatSeen
{
    [Table("ChatSeen")]
    public class ChatSeen
    {
        public string ID { get; set; }          // PK
        public string UserID { get; set; }      // FK -> Users
        public string ChatMessageID { get; set; } // FK -> ChatMessages
        public DateTime? SeenDate { get; set; }   // thời điểm seen
    }

}
