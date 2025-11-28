using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Systems.PushNotifications
{
    public class WebPushNotificationModel
    {
        [JsonProperty("endPoint")]
        public string EndPoint { get; set; }

        [JsonProperty("keys")]
        public WebPushNotificationKeyModel Keys { get; set; }

        [JsonProperty("token")]
        public string Token { get; set; }
    }
}
