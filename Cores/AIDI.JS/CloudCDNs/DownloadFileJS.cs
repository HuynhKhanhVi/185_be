using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.CloudCDNs
{
    public class DownloadFileJS
    {
        public string PathFile { get; set; }

        public bool? IsPrivate { get; set; } = false;

        public string ZipId { get; set; }
    }
}
