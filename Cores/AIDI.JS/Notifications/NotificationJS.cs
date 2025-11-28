using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Notifications
{
    public class NotificationJS
    {
        public int? Page { get; set; }
        public int? PageSize { get; set; }
        public string OrderBy { get; set; } = null;
        public int? Type { get; set; }
        public string To { get; set; } = null;
    }

    public class NotificationCreateJS
    {
        public string ID { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int Type { get; set; }
        public string RefID { get; set; }
        public DateTime Time { get; set; }
        public bool IsRead { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string UniqueKey { get; set; }
        public string MetaData { get; set; }
    }
}
