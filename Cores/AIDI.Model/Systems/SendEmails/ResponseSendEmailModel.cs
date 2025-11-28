using AIDI.Model.Systems.CloudCDNs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Systems.SendEmails
{
    public class ResponseSendEmailModel
    {
        public string Message { get; set; }

        public int Status { get; set; }

        public ResultSendEmailModel Data { get; set; }
    }
}
