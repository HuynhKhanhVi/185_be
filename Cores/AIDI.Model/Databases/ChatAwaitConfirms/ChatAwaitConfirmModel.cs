using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.ChatAwaitConfirms
{
    [Table("ChatAwaitConfirm")]
    public class ChatAwaitConfirmModel
    {
        public string? ID { get; set; }
        public string? ChatID { get; set; }
        public int? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string UserID { get; set; }
    }
}
