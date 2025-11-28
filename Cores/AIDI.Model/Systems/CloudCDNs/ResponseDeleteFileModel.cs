using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Systems.CloudCDNs
{
    public class ResponseDeleteFileModel
    {
        public int Status { get; set; }

        public string Message { get; set; }
        
        public ResponseDeleteFileDataModel Data { get; set; }
    }
}
