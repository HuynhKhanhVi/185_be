using System.ComponentModel.DataAnnotations;

namespace AIDI.Model.Databases.RatingDeptFromPersonalRules
{
    public class RatingDeptFromPersonalRulesModel
    {
        [Key]
        public string ID { get; set; }
        public string DeptAward_RAT_ID { get; set; }
        public string PersonalAward_RAT_ID { get; set; }
        public float PersonalPassValue { get; set; }
        public decimal TargetValue { get; set; }
        public string Operator { get; set; }
        public bool IsDeleted { get; set; }
    }
}
