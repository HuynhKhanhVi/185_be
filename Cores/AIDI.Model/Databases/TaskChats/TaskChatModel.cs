using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.TaskChats
{
    [Table("TaskChats")]
    public class TaskChatModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string Content { get; set; }

        public string FromUserID { get; set; }

        public string ToUserID { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string TaskID { get; set; }

        public string ReplyToID { get; set; }

        [NotMapped]
        public string FullName { get; set; }

        [NotMapped]
        public string RoleName { get; set; }
        [NotMapped]
        public string Avatar { get; set; }
        public string SeenBy { get; set; }
    }

    public class SeenChatModel
    {
        public string UserID { get; set; }
        public string FullName { get; set; }
        public string Avatar { get; set; }
    }
}
