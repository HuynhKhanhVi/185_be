using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Systems.CloudCDNs
{
    public class ResponseUploadFileModel
    {
        public string Message { get; set; }

        public int Status { get; set; }

        public ResponseUploadFileDataModel Data { get; set; }
    }
}
