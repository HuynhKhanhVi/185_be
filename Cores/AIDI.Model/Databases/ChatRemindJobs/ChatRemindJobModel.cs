using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.ChatRemindJobs
{
    [Table("ChatRemindJobs")]
    public class ChatRemindJobModel
    {
        public string ID { get; set; }
        public string ChatRemindID { get; set; }
        public string JobId { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Status { get; set; }
        public int Type { get; set; }
        public DateTime? Time { get; set; }
    }
}
