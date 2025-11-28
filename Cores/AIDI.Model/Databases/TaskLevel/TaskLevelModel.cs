using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.TaskLevel
{
    [Table("TaskLevel")]
    public class TaskLevelModel
    {
        public string ID { get; set; }
        public string TaskID { get; set; }
        public string TaskWorkID { get; set; }
        public int? Level { get; set; }
        public string CreatedBy { get; set; }
        public int CreatorLevel { get; set; }
        public string DepartmentID { get; set; }
    }
}
