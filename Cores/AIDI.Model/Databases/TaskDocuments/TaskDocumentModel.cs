using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.TaskDocuments
{
    [Table("TaskDocuments")]
    public class TaskDocumentModel
    {
        [Key]
        [Required]
        public string ID { get; set; }
        public string Name { get; set; }
        public string Content { get; set; }
        public string File { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string TaskID { get; set; }
        public string TaskWorkID { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool? IsDeleted { get; set; }
        public int? Status { get; set; }
        public bool IsNeedSign { get; set; } = false;
        public string CreatedBy { get; set; }
        public string DocumentID { get; set; }
        public string DocumentNumber { get; set; }
        public string DocumentTypeID { get; set; }
        public string classification { get; set; }
        public string UrgencyLevel { get; set; }
        public string DocumentAssociated { get; set; }
        public string DocumentSuperseded { get; set; }
        public DateTime? FromTime { get; set; }
        public DateTime? ToTime { get; set; }
        public bool IsTimeLimit { get; set; }
        public bool Pin { get; set; }
        [NotMapped]
        public string Avatar { get; set; }
        [NotMapped]
        public string CreatedName { get; set; }
        public int? TaskDocumentConfirmStatus { get; set; }
        public string RelatedID { get; set; }
        public string SupersededID { get; set; }

    }
}
