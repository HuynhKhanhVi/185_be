using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.RatingParticipantsExclude
{
    [Table("RatingParticipantsExclude")]
    public class RatingParticipantsExcludeModel
    {
        public string ID { get; set; }
        public string UserID { get; set; }
        public string RatingID { get; set; }
        public bool IsDeleted { get; set; }
    }
}
