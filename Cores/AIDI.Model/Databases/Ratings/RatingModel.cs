using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.Ratings
{
    [Table("Ratings")]
    public class RatingModel
    {
        [Key]
        public string ID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool Primary { get; set; }
        public bool IsActive { get; set; }
        public int ApplyYear { get; set; }
        public DateTime FromTime { get; set; }
        public DateTime ToTime { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime DeletedDate { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public bool IsClosed { get; set; }
        public bool IsFrameVisible { get; set; }
        public string Code { get; set; }
    }
}
