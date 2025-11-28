using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Sign
{
    public class CompareWithStaffRequestJS
    {
        public string PathFile { get; set; }
        public string StaffId { get; set; }
        public bool? IsPrivate { get; set; } = false;
        public double? Threshold { get; set; } = 0.50;
        public int? ToleranceRadius { get; set; } = 14;
        public bool UseAffineTransform { get; set; } = true;
    }
}
