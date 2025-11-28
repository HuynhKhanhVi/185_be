using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Chats
{
    public class ChatVoteCreateJS
    {
        public string ID { get; set; }
        public string ChatID { get; set; }
        public string VoteName { get; set; }
        public DateTime? DateEnd { get; set; }
        public bool IsMulti { get; set; }
        public bool RemindVote { get; set; }
        public List<ChatVoteOptionCreateJS> Options { get; set; }
    }

    public class ChatVoteOptionCreateJS
    {
        public string ID { get; set; }
        public string OptionName { get; set; }
    }

    public class VoteJS
    {
        public string VoteID { get; set; }
        public List<string> OptionIDs { get; set; }
        public string ChatID { get; set; }
        public List<ChatVoteOptionCreateJS> Options { get; set; }
    }
}
