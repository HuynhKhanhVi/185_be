using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.TaskHistories
{
    [Table("TaskHistories")]
    public class TaskHistoryModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string Content { get; set; } = null;

        public int? Status { get; set; } = null;

        public string UserID { get; set; } = null;

        public string FullName { get; set; } = null;

        public DateTime? CreatedDate { get; set; }

        public string TaskID { get; set; } = null;

        public string TaskName { get; set; } = null;

        public string RoleID { get; set; } = null;

        public string RoleName { get; set; } = null;

        public string TaskWorkID { get; set; } = null;

        public string TaskWorkName { get; set; } = null;

        public int? StatusDetail { get; set; } = null;

        public int? Type { get; set; } = null;

        public string SeenBy { get; set; }
    }
}
