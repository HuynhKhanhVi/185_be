using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.ChatPins
{
    [Table("ChatPin")]
    public class ChatPinModel
    {
        public string ID { get; set; }
        public string ChatID { get; set; }
        public string UserID { get; set; }
        public DateTime? PinDate { get; set; }
    }
}
