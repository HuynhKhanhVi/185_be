using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Utils
{
    public static class IPUtil
    {
        public static string GetIP(this HttpContext httpContext)
        {
            string ip = "";

            if (httpContext.Connection != null)
            {
                if (httpContext.Connection.RemoteIpAddress != null)
                {
                    ip = httpContext.Connection.RemoteIpAddress.ToString();
                }
            }

            return ip;
        }
    }
}
