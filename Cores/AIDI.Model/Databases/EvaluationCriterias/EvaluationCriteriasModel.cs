using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.EvaluationCriterias
{
    [Table("EvaluationCriterias")]
    public class EvaluationCriteriasModel
    {
        [Key]
        public string ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Formula { get; set; }
        public string CriteriaCode { get; set; }
        public bool IsPercent { get; set; }
    }
}