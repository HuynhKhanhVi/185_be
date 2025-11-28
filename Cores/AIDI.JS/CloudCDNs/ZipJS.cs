using AIDI.Define;
using AIDI.JS.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.CloudCDNs
{
    public class ZipJS
    {
        public string ZipId { get; set; }

        public List<ZipItemJS> Items { get; set; }
    }

    public class ZipItemJS
    {
        public string Folder { get; set; }

        public List<ZipItemFileJS> Files { get; set; }
    }

    public class ZipItemFileJS
    {
        public string Path { get; set; }

        public bool? IsPrivate { get; set; }
    }
}
