using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static AIDI.Define.SendEmailConstants;

namespace AIDI.Model.Systems.SendEmails
{
    public class PathFileSendEmailModel
    {
        public string Path { get; set; }

        public PathFileTypes Type { get; set; }
    }
}
