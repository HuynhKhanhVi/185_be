using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Websites.Contacts
{
    public class FilterMenuJS
    {
        public int page { get; set; } = 1;  
        public int pageSize { get; set; }
        public string searchKey { get; set; } = "";
        public string[] statusList { get; set; }
        public string fromTime { get; set; }
        public string toTime { get; set; }
        public int sortType { get; set; } = 3;
    }
}
