using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.Calendars
{
    [Table("Calendars")]
    public class CalendarModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string Name { get; set; }

        public int? Type { get; set; }

        public DateTime? FromTime { get; set; }

        public DateTime? ToTime { get; set; }

        public string Description { get; set; }

        public string Link { get; set; }

        public string Place { get; set; }

        public int? JoinType { get; set; }

        public bool? IsDeleted { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ModifiedBy { get; set; }

        public DateTime? DeletedDate { get; set; }

        public string DeletedBy { get; set; }

        public bool IsLocked { get; set; }

        public bool IsCanceled { get; set; }

        public string CancelReason { get; set; }

        public DateTime? CancelUndoDate { get; set; }
        
        [NotMapped]
        public int IsNewToday { get; set; }

        [NotMapped]
        public int TypeUserJoin { get; set; }

    }
}
