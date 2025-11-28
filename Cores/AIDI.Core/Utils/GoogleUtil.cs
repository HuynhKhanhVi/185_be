using AIDI.Define;
using AIDI.Model.Config;
using AIDI.Model.Systems.Googles;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Utils
{
    public class GoogleUtil
    {
        public static async Task<UserGoogleModel> GetUserGoogle(string accessToken)
        {
            if (string.IsNullOrEmpty(accessToken))
            {
                return null;
            }

            HttpClient httpClient = new HttpClient();

            string userGoogleAPI = ConfigConstants.USER_GOOGLE_API.Replace("{accessToken}", accessToken);

            httpClient.CancelPendingRequests();

            HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(userGoogleAPI);

            if (httpResponseMessage.IsSuccessStatusCode)
            {
                string outputData = await httpResponseMessage.Content.ReadAsStringAsync();

                if (!string.IsNullOrEmpty(outputData))
                {
                    UserGoogleModel userGoogle = JsonConvert.DeserializeObject<UserGoogleModel>(outputData);

                    return userGoogle;
                }
            }

            return null;
        }
    }
}
