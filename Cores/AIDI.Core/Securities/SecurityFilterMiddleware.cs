using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Securities
{
    public class SecurityFilterMiddleware
    {
        private readonly RequestDelegate _requestDelegate;

        private readonly HashSet<string> _blockedIps = new();

        public SecurityFilterMiddleware(RequestDelegate requestDelegate)
        {
            _requestDelegate = requestDelegate;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                string ip = httpContext.Connection.RemoteIpAddress?.ToString();

                string userAgent = httpContext.Request.Headers["User-Agent"].ToString();

                // Chặn IP đã bị block
                if (_blockedIps.Contains(ip))
                {
                    httpContext.Response.StatusCode = 403;

                    return;
                }

                // Chặn request không có User-Agent (thường là bot / tool)
                if (string.IsNullOrEmpty(userAgent))
                {
                    httpContext.Response.StatusCode = 400;

                    await httpContext.Response.WriteAsync("Invalid request");

                    return;
                }

                await _requestDelegate(httpContext);
            }
            catch
            {
                await _requestDelegate(httpContext);
            }
        }
    }
}
