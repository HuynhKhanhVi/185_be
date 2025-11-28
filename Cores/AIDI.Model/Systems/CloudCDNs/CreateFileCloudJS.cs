using AIDI.Define;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Systems.CloudCDNs
{
    public class CreateFileCloudJS
    {
        public string Path { get; set; }

        public bool? IsPrivate { get; set; }

        public string Token { get; set; }
    }
}
