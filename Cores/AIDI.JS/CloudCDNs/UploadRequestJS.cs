using AIDI.Model.Systems.CloudCDNs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.CloudCDNs
{
    public class UploadRequestJS
    {
        public UploadFileJS UploadFileJS { get; set; }

        public TaskCompletionSource<ResponseUploadFileModel> Result { get; set; }
    }
}
