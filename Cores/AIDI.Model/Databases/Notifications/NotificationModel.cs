using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Notifications
{
    [Table("Notifications")]
    public class NotificationModel
    {
        public string ID { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Type { get; set; }
        public string RefID { get; set; }
        public DateTime Time { get; set; }
        public bool IsRead { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string UniqueKey { get; set; }
        [NotMapped]
        public string FromName { get; set; }
        [NotMapped]
        public string ToName { get; set; }

        public string MetaData { get; set; }
    }
}
