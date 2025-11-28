using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.TaskJobs
{
    [Table("TaskJobs")]
    public class TaskJob
    {
        public int ID { get; set; }
        public string TaskID { get; set; }
        public string JobId { get; set; }
        public DateTime Deadline { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Status { get; set; }
        public int Type { get; set; }
    }

}
