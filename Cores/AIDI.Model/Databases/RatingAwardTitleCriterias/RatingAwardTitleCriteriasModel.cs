using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.RatingAwardTitleCriterias
{
    [Table("RatingAwardTitleCriterias")]
    public class RatingAwardTitleCriteriasModel
    {
        [Key]
        public string ID { get; set; }
        public string RatingAwardTitleID { get; set; }
        public string CriteriaID { get; set; }
        public string AwardTitleID { get; set; }
        public string Operator { get; set; }
        public decimal TargetValue { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}
