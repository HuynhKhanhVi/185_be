using System;
using System.ComponentModel.DataAnnotations;

namespace AIDI.Model.Databases.RatingResults
{
    public class RatingResultsModel
    {
        [Key]
        public string ID { get; set; }
        public string RatingID { get; set; }
        public string ParticipantID { get; set; }
        public string RatingAwardTitleID { get; set; }
        public float TotalScore { get; set; }
        public string Note { get; set; }
        public DateTime DateResult { get; set; }
        public string TargetType { get; set; }
        public bool IsDeleted { get; set; }
        public string DepartmentID { get; set; }
    }
}
