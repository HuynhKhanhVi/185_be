using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.TaskUsers
{
    [Table("TaskUsers")]
    public class TaskUserModel
    {
        public string ID { get; set; }

        public string DepartmentID { get; set; }

        public string UserID { get; set; }

        public string TaskID { get; set; }

        public string TaskWorkID { get; set; }

        public int Status { get; set; }

        public bool Type { get; set; }
        public bool IsHeadDepartmentReceived { get; set; }
        public bool IsViceDirectReceived { get; set; }
        public bool FromDepartment { get; set; }
        [NotMapped]
        public string DepartmentName { get; set; }
        [NotMapped]
        public string UserName { get; set; }
        [NotMapped]
        public string RoleName { get; set; }
        [NotMapped]
        public string Avatar { get; set; }
    }
}
