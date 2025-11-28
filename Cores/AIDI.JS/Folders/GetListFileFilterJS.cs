using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Folders
{
    public class GetListFileFilterJS
    {
        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public int? Type { get; set; }

        public List<string> Users { get; set; } = new List<string>();

        public List<string> Departments { get; set; } = new List<string>();

        public int? TypeShare { get; set; }

        public int? TypeFolder { get; set; }
    }
}
