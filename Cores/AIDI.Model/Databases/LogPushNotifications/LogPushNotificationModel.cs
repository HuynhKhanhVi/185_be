using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.LogPushNotifications
{
    [Table("PUSHNOTIFICATIONS")]
    public class LogPushNotificationModel
    {
        [Key]
        [Required]
        public int ID { get; set; }

        public string TOKEN { get; set; }

        public int? STATUS { get; set; }

        public string CONTENT { get; set; }

        public DateTime? CREATEDDATE { get; set; }
    }
}
