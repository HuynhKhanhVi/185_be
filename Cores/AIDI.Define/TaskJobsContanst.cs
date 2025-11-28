using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class TaskJobsContanst
    {
        public enum Statuses
        {
            Active = 0, // Active
            Canceled = 1, // Canceled
            Finished = 2, // Finished
        }

        public enum Type
        {
            Deadline = 1, // Active
            WarningDeadline = 2, // Canceled
        }
    }
}
