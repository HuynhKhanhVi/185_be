using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Documents
{
    public class SaveSignedDocumentJS
    {
        public string ID { get; set; }
        public string TaskID { get; set; }
        public string TaskDocumentID { get; set; }
        public List<IFormFile> Files { get; set; }
    }
}
