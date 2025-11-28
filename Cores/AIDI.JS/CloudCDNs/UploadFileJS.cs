using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.CloudCDNs
{
    public class UploadFileJS
    {
        public IFormFile File { get; set; }

        public string Folder { get; set; }

        public bool? IsPrivate { get; set; } = false;

        public string UserID { get; set; }

        public string Token { get; set; }

        public int Type { get; set; }
    }
}
