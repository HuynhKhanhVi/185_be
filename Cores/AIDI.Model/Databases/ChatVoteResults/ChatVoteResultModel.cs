using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.ChatVoteResults
{
    [Table("ChatVoteResult")]
    public class ChatVoteResultModel
    {
        public string ID { get; set; }
        public string VoteID { get; set; }
        public string OptionID { get; set; }
        public string UserID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public string ChatID { get; set; }
        [NotMapped]
        public string Avatar { get; set; }
    }
}
