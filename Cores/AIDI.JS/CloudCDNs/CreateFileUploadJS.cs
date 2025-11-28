using AIDI.Model.Systems.CloudCDNs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.CloudCDNs
{
    public class CreateFileUploadJS
    {
        public CreateFileCloudJS CreateFileCloudJS { get; set; }

        public TaskCompletionSource<ResponseCreateFileModel> Result { get; set; }
    }
}
