using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.TaskExtend
{
    [Table("TaskExtend")]
    public class TaskExtendModel
    {
        [Key]
        [Required]
        public string ID { get; set; }
        public string TaskID { get; set; }
        public string TaskWorkID { get; set; }
        public string Content { get; set; }
        public DateTime TimeExtend { get; set; }
        public DateTime TimeExtendConfirm { get; set; }
        public string UserExtend { get; set; }
        public string UserConfirm { get; set; }
        public bool IsResult { get; set; }
        public string ContentConfirm { get; set; }
    }
}
