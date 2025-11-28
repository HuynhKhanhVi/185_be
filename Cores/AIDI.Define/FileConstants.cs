using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class FileConstants
    {
        public enum Types
        {
            Sound = 0,
            Image = 1,
            Video = 2,
            Document = 3,
            ThreeD = 4,
            None = -99
        }

        public class RiskRecoveryStatus
        {
            public string Reserved = "01";

            public string NotYetReserved = "02";
        }
    }
}
