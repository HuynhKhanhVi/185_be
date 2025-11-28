using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class SendEmailConstants
    {
        public enum Statuses
        {
            Success = 0,
            Failure = 1,
            Error = 2
        }

        public enum PathFileTypes
        {
            Local = 0,
            Global = 1
        }
    }
}
