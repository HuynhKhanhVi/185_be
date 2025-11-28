using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases
{
    [Table("TaskResult")]
    public class TaskResult
    {
        [Key]
        [Required]
        public string ID { get; set; } = null!;
        public string TaskID { get; set; } = null!;
        public string? TaskWorkID { get; set; } = null;
        public string? Content { get; set; } = null;
        public DateTime? CreateDate { get; set; }
        public string? CreatedBy { get; set; } = null;
        [NotMapped]
        public string TaskWorkName { get; set; }
        [NotMapped]
        public string FullName { get; set; }
        [NotMapped]
        public string TaskName { get; set; }
        public string ConfirmContent { get; set; }
        public DateTime? ConfirmDate { get; set; }
        public string? ConfirmBy { get; set; }
        public bool? IsLate { get; set; } = null;
        public int Status { get; set; } = 0; // 0: Pending, 1: NotConfirmed, 2: Rejected, 3: Completed
        public string TaskUserID { get; set; }
        public string avatar { get; set; }
        public string File { get; set; }
        public string FileName { get; set; }
        public string DepartmentName { get; set; }
    }
}
