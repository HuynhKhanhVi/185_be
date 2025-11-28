using AIDI.JS.CloudCDNs;
using AIDI.Model.Systems.CloudCDNs;
using AIDI.Model.Systems.SendEmails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.SendEmails
{
    public class SendEmailRequestJS
    {
        public SendEmailJS SendEmailJS { get; set; }

        public TaskCompletionSource<ResponseSendEmailModel> Result { get; set; }
    }
}
