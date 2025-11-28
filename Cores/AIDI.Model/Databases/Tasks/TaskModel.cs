using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Tasks
{
    [Table("Tasks")]
    public class TaskModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string Name { get; set; }

        public DateTime FromTime { get; set; }

        public DateTime ToTime { get; set; }

        public string Content { get; set; }

        public bool? IsDeleted { get; set; }

        public int Status { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ParentID { get; set; }

        public string ModifiedBy { get; set; }

        [NotMapped]
        public int CountAllTaskWork { get; set; }

        [NotMapped]
        public int CountCompleteTaskWork { get; set; }

        [NotMapped]
        public int CountTaskChats { get; set; }
        [NotMapped]
        public int CountTaskHistories { get; set; }

        [NotMapped]
        public string TaskUserInfos { get; set; }

        public string TaskCode { get; set; }
        [NotMapped]
        public string AllowedActions { get; set; }
        [NotMapped]
        public string CreatedName { get; set; }
        public bool IsLate { get; set; } = false;
        [NotMapped]
        public bool IsNotComplete { get; set; }
        [NotMapped]
        public string UserCheckName { get; set; }
        [NotMapped]
        public string AvatarCreatedBy { get; set; }
        [NotMapped]
        public string UserCheckID { get; set; }
        public bool IsCanCreatedDocInTask { get; set; }
        public bool IsDirectorCreate { get; set; }
}

    public class CountTaskByStatus
    {
        public string StatusLabel { get; set; }
        public int Status { get; set; }
        public int TaskCount { get; set; }
    }

    public class TaskServiceResult
    {
        public IEnumerable<TaskModel> Tasks { get; set; }
        public IEnumerable<CountTaskByStatus> CountByStatus { get; set; }
    }

    public class TaskLoad
    {
        public int? Status { get; set; } = null;
        public DateTime FromTime { get; set; }
        public DateTime ToTime { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public string OrderBy { get; set; } = null;
        public int ViewType { get; set; } = 2;
        // NHẬN MẢNG
        public List<Guid>? AssignerIDs { get; set; }
        public List<Guid>? RecipientIDs { get; set; }
        public List<Guid>? DepartmentIDs { get; set; }
        public int IsChart { get; set; } = 0;
        public string SearchKey { get; set; } = null;
    }
}
