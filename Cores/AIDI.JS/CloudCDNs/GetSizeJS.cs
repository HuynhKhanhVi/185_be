using AIDI.Define;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.CloudCDNs
{
    public class GetSizeJS
    {
        public string PathFile { get; set; }

        public bool? IsPrivate { get; set; }

        public CloudConstants.DownloadTypes Type { get; set; }

        public ZipJS Zip { get; set; }
    }
}
