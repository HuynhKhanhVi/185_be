using AIDI.Model.Systems.CloudCDNs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.CloudCDNs
{
    public class CloneRequestJS
    {
        public CloneFileJS CloneFileJS { get; set; }

        public TaskCompletionSource<ResponseCloneFileModel> Result { get; set; }
    }
}
