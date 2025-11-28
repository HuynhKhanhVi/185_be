using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.ChatVoteOptions
{
    [Table("ChatVoteOptions")]
    public class ChatVoteOptionModel
    {
        public string ID { get; set; }
        public string VoteID { get; set; }
        public string OptionName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public string ChatID { get; set; }
    }
}
