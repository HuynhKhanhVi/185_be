using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Systems.TemplateSendEmails
{
    public class TemplateSendEmailInviteCalendarModel
    {
        public string Name { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public string Place { get; set; }

        public string Content { get; set; }

        public string LinkCMS { get; set; }
    }
}
