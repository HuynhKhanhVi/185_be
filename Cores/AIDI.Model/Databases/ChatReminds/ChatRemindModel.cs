using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.ChatReminds
{
    [Table("ChatRemind")]
    public class ChatRemindModel
    {
        public string ID { get; set; }
        public string RemindName { get; set; }
        public string RemindContent { get; set; }
        public string ChatID { get; set; }
        public DateTime RemindTime { get; set; }
        public int? RepeatType { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int CountJoin { get; set; } = 0;
        public int CountNotJoin { get; set; } = 0;
        public string? UserJoin { get; set; }
        public string UserNotJoin { get; set; }

    }
}
