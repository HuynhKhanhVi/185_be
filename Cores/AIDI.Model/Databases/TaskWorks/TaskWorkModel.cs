using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.TaskWorks
{
    [Table("TaskWorks")]
    public class TaskWorkModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string Name { get; set; }

        public string Content { get; set; }

        public string TaskID { get; set; }

        public int? Status { get; set; }

        public string UserID { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public string TaskCode { get; set; }

        public DateTime? FromTime { get; set; }

        public DateTime? ToTime { get; set; }

        public bool FromDepartment { get; set; } = false;
        public bool IsCreateForMe { get; set; } = false;

        [NotMapped]
        public int CountTaskWorkFile { get; set; }
        [NotMapped]
        public string UserInfos { get; set; }
        public bool IsLate { get; set; } = false;
        [NotMapped]
        public string AllowedActions { get; set; }

        [NotMapped]
        public string CreatedName { get; set; }

        public int? CurrentLevelConfirm { get; set; }

        [NotMapped]
        public string CreateByTask { get; set; }
    }
}
