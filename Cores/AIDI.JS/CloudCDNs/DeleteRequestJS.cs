using AIDI.Model.Systems.CloudCDNs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.CloudCDNs
{
    public class DeleteRequestJS
    {
        public DeleteFileJS DeleteFileJS { get; set; }

        public TaskCompletionSource<ResponseDeleteFileModel> Result { get; set; }
    }
}
