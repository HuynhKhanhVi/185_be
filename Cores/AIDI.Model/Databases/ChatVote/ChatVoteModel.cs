using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.ChatVote
{
    [Table("ChatVotes")]
    public class ChatVoteModel
    {
        public string ID { get; set; }
        public string ChatID { get; set; }
        public string VoteName { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? DateEnd { get; set; }
        public bool IsMulti { get; set; }
        public bool RemindVote { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsPin { get; set; }
        public DateTime? PinDate { get; set; }
        [NotMapped]
        public string OptionLists { get; set; }
        [NotMapped]
        public int CountUserVote { get; set; }
    }
}
