using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Systems.UploadFile
{
    public class UploadFileResponseModel
    {
        public int Status { get; set; }

        public string Message { get;set; }

        public List<string> PathFiles { get; set; }

        public List<string> PathDomainFiles { get; set; }
    }
}
