using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Chat
{
    public class ChatAttackModel
    {
        public string? ID { get; set; }
        public int MessageType { get; set; }
        public string? ChatID { get; set; }
        public string? File { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? FileName { get; set; }
    }
}
