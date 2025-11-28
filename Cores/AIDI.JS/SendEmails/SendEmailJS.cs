using AIDI.Model.Systems.SendEmails;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.SendEmails
{
    public class SendEmailJS
    {
        public string Subject { get; set; }

        public string Content { get; set; }

        public string From { get; set; }

        public List<string> CCs { get; set; }

        public List<string> BCCs { get; set; }

        public List<string> Tos { get; set; }

        public bool IsBodyHTML { get; set; }

        public List<IFormFile> Files { get; set; }

        public List<PathFileSendEmailModel> PathFiles { get; set; }

        public string Token { get; set; }

        public bool IsPostFile { get; set; }

        public string TemplateSendEmailID { get; set; }
    }
}
