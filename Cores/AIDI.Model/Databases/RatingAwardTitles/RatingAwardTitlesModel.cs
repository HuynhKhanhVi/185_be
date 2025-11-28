using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.RatingAwardTitles
{
    [Table("RatingAwardTitles")]
    public class RatingAwardTitlesModel
    {
        [Key]
        public string ID { get; set; }
        public string AwardTitleID { get; set; }
        public string RatingID { get; set; }
        public string TargetType { get; set; }
    }
}
