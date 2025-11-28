using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.RankingAwardTitles
{
    [Table("RankingAwardTitles")]
    public class RankingAwardTitlesModel
    {
        [Key]
        [Required]
        public string ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Ribbon { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public bool? IsDeleted { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }
        public bool IsActive { get; set; }
        public string Condition { get; set; }
        public string Note { get; set; }
        public string AvatarFrame { get; set; }
        public int RankType { get; set; }
        public string AwardTitleCode { get; set; }

        [NotMapped]
        public string PathAvatarFrame { get; set; }
        [NotMapped]
        public string PathRibbon { get; set; }
    }
}
