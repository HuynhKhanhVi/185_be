using System;
using System.Collections.Generic;
using System.Text;

namespace AIDI.Model.Config
{
    public class ResultJs
    {
        public ResultJs()
        {
            status = 404;
        }
        public int status { get; set; }
        public string message { get; set; }
        public object data { get; set; }
    }
}
