using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Utils
{
    public static class HttpContextUtil
    {
        public static string Token(this HttpContext httpContext)
        {
            string token = httpContext.Request.Headers["Authorization"]
   .ToString().Replace("Bearer ", "");

            return token;
        }
    }
}
