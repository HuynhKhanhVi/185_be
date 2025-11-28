using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.RatingParticipants
{
    [Table("RatingParticipants")]
    public class RatingParticipantsModel
    {
        [Key]
        public string ID { get; set; }
        public string RatingID { get; set; }
        public string UserID { get; set; }
        public string DepartmentID { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime DeletedDate { get; set; }
        public string DeletedBy { get; set; }
    }
}
