using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.ChatUser
{
    [Table("ChatUsers")]
    public class ChatUserModels
    {
        public string ID { get; set; }
        public string UserID { get; set; }
        public int Role { get; set; }
        public DateTime JoinedDate { get; set; }
        public string? AddBy { get; set; }
        public bool IsMuted { get; set; }
        public string ChatID { get; set; }
        [NotMapped]
        public string Name { get; set; }
        public string Avatar { get; set; }
    }

}
