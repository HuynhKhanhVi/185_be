using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Systems.PushNotifications
{
    public class WebPushNotificationKeyModel
    {
        [JsonProperty("p256dh")]
        public string P256dh { get; set; }

        [JsonProperty("auth")]
        public string Auth { get; set; }
    }
}
