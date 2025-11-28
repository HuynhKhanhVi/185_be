using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AIDI.Core.Utils
{
    public class HttpClientUtil
    {
        public static async Task<MemoryStream> GetFileToStream(string url, string token = null)
        {
            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    if (!string.IsNullOrEmpty(token))
                    {
                        httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                    }

                    byte[] byteData = await httpClient.GetByteArrayAsync(url);

                    MemoryStream memoryStream = new MemoryStream(byteData);

                    return memoryStream;
                }
            }
            catch 
            {
                return null;
            }
        }
    }
}
