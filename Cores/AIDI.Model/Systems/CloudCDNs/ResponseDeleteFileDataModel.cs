using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Systems.CloudCDNs
{
    public class ResponseDeleteFileDataModel
    {
        List<string> PathFileDeleteSuccesses { get; set; }

        List<string> PathFileDeleteFailures { get; set; }
    }
}
