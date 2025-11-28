using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using AIDI.Core.Configurations;
using AIDI.Define;
using AIDI.JS.Sockets;
using Newtonsoft.Json;

namespace AIDI.Core.Sockets
{
    public interface ISocketExample
    {
       public Task<string> Emit(string _event, SocketEmitJS socketEmitJs);

        public Task<string> SendMessage(SocketEmitJS socketEmitJs);
    }

    public class SocketExample : ISocketExample
    {
        public async Task<string> SendMessage(SocketEmitJS socketEmitJs)
        {
            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    StringContent stringContent = null;

                    if (socketEmitJs == null)
                    {
                        socketEmitJs = new SocketEmitJS();
                    }

                    socketEmitJs.Event = SocketConstants.SEND_MESSAGE;

                    if (socketEmitJs != null)
                    {
                        stringContent = new StringContent(JsonConvert.SerializeObject(socketEmitJs), Encoding.UTF8, "application/json");
                    }

                    HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(SocketCoreConfig.Url, stringContent);

                    string result = await httpResponseMessage.Content.ReadAsStringAsync();

                    return result;
                }
            }
            catch
            {
                return null;
            }
        }

        public async Task<string> Emit(string _event, SocketEmitJS socketEmitJs)
        {
            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    StringContent stringContent = null;

                    if (socketEmitJs == null)
                    {
                        socketEmitJs = new SocketEmitJS();
                    }

                    socketEmitJs.Event = _event;

                    if (socketEmitJs != null)
                    {
                        stringContent = new StringContent(JsonConvert.SerializeObject(socketEmitJs), Encoding.UTF8, "application/json");
                    }

                    HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(SocketCoreConfig.Url, stringContent);

                    string result = await httpResponseMessage.Content.ReadAsStringAsync();

                    return result;
                }
            }
            catch
            {
                return null;
            }
        }
    }
}
