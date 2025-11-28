using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Tasks
{
    public class TaskChatJS
    {
        public string Content { get; set; }

        public string FromUserID { get; set; }

        public string ToUserID { get; set; }

        public string TaskID { get; set; }

        public string ReplyToID { get; set; }
    }

    public class SeenRequestJS
    {
        public string MessageID { get; set; }
    }
}
