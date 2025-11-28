using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Ratings
{
    public class RatingFilterJS
    {
        public int page { get; set; } = 1;
        public int pageSize { get; set; }
        public string searchName { get; set; } = "";
        public string fromDate { get; set; } = null;
        public string toDate { get; set; } = null;
        public string[] primaryOpt { get; set; } = null;
        public string[] isActiveOpt { get; set; } = null;
        public int sortOption { get; set; } = 3;
    }
}
