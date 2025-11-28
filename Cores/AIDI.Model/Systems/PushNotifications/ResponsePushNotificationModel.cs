using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Systems.PushNotifications
{
    public class ResponsePushNotificationModel
    {
        public int Status { get; set; }

        public string Message { get; set; }

        public int Failure { get; set; }
    }
}
