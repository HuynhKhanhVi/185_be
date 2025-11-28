using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Monuments
{
    public class MonumentSectionCreateJS
    {
        public string ID { get; set; }

        public IFormFile File { get; set; }

        public string Content { get; set; }

        public int Type { get; set; }

        public int? Order { get; set; }
    }
}
