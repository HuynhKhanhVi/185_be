using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.PushNotification
{
    [Table("PushNotifications")]
    public class PushNotificationModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string UserID { get; set; }

        public string EndPoint { get; set; }

        public string P256DH { get; set; }

        public string Auth { get; set; }

        public string IP { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string Token { get; set; }
    }
}
