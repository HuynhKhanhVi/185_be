using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.TaskDocumentConfirms
{
    [Table("TaskDocumentConfirm")]
    public class TaskDocumentConfirmModel
    {
        public string ID { get; set; }
        public string TaskID { get; set; }
        public string TaskWorkID { get; set; }
        public string TaskDocumentID { get; set; }
        public string ConfirmContent { get; set; }
        public DateTime? ConfirmDate { get; set; }
        public string ConfirmBy { get; set; }
        public int Status { get; set; }
        [NotMapped]
        public string ConfirmName { get; set; }
        [NotMapped]
        public string RoleName { get; set; }
        [NotMapped]
        public string Avatar { get; set; }
    }
}