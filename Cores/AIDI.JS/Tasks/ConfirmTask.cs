using AIDI.Define;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Tasks
{
    public class ConfirmTask
    {
        public string ID { get; set; }
        public string TaskID { get; set; }
        public int Status { get; set; } // 0: Pending, 1: NotConfirmed, 2: Rejected, 3: Completed
        public string ConfirmContent { get; set; }
        public string ConfirmBy { get; set; }
        public bool IsLate { get; set; } = false;
        public DateTime ConfirmDate { get; set; } = DateTime.Now;
        public IEnumerable<TaskReject> TaskRejects { get; set; }
    }

    public class ConfirmTaskWork: ConfirmTask
    {
        public string TaskWorkID { get; set; }
    }

    public class TaskReject
    {
        public string ID { get; set; }
        public string Reason { get; set; }
    }
}
