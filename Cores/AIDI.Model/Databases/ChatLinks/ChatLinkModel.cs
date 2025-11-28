using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.ChatLinks
{

    [Table("ChatLinks")]
    public class ChatLinkModel
    {
        public string ID { get; set; }
        public string? MessageID { get; set; }
        public string? ChatID { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Link { get; set; }
    }
}
