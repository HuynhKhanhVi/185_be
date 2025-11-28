using System.ComponentModel.DataAnnotations;

namespace AIDI.JS.EvaluationCriterias
{
    public class EvaluationCriteriasChangeStatusJS
    {
        [Required]
        public string Id { get; set; }

        [Required]
        public bool IsActive { get; set; }
    }
}
