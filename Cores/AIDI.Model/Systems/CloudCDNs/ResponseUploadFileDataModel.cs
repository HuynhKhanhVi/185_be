using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Systems.CloudCDNs
{
    public class ResponseUploadFileDataModel
    {
        public string Name { get; set; }

        public string Url { get; set; }

        public long Size { get; set; }

        public string Path { get; set; }

        public string Thumbnail { get; set; }

        public string MetaData { get; set; }
    }
}
