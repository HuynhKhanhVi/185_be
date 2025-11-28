using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class CustomerScheduleConstants
    {
        public enum Types
        {
            Movement = 0,
            GoTogether = 1,
            Delivery = 2
        }

        public enum Statuses
        {
            Waiting = 0,
            Executed = 1,
            NotExecute = 2,
            Cancel = 3,
            Executing = 4
        }
    }
}
