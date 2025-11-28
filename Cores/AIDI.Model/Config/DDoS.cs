using System;
using System.Collections.Generic;
using System.Text;

namespace AIDI.Model.Config
{
    public class DDoS
    {
        public string IP { get; set; }
        public string Method { get; set; }
        public DateTime RequestDate { get; set; }
    }
    public class DDoSBlackList
    {
        public string IP { get; set; }
        public DateTime LockDate { get; set; }
        public int LockInTime { get; set; }
    }
}
