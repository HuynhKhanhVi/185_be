using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.ChatRemindUsers
{
    [Table("ChatRemindUsers")]
    public class ChatRemindUserModel
    {
        public string ID { get; set; }

        public string ChatID { get; set; }

        public string ChatRemindID { get; set; }

        public string UserID { get; set; }

        public bool Type { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        
    }
}
