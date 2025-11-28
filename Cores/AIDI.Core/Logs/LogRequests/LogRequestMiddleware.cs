using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Logs.LogRequests
{
    public class LogRequestMiddleware
    {
        private readonly RequestDelegate _requestDelegate;
        private readonly string _logFile;
        private readonly string _logFolder;

        public LogRequestMiddleware(RequestDelegate requestDelegate, string logFolder, string logFile)
        {
            _requestDelegate = requestDelegate;
            _logFile = logFile;
            _logFolder = logFolder;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                HttpRequest request = httpContext.Request;

                string ip = httpContext.Connection.RemoteIpAddress?.ToString();
                string method = request.Method;
                string path = request.Path;
                QueryString query = request.QueryString;
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                DateTime currentDateTime = DateTime.Now;

                string logEntry = $"[{timestamp}] -> {ip} | {method} | {path}{query}{Environment.NewLine}";

                string dailyFolder = Path.Combine(AppContext.BaseDirectory, _logFolder, currentDateTime.Year.ToString(), currentDateTime.Month.ToString("D2"));

                string pathFile = Path.Combine(dailyFolder, currentDateTime.Day.ToString("D2") + "_" + _logFile + ".txt");

                if (!Directory.Exists(dailyFolder))
                {
                    Directory.CreateDirectory(dailyFolder);
                }

                await File.AppendAllTextAsync(pathFile, logEntry);

                await _requestDelegate(httpContext);
            }
            catch
            {
                await _requestDelegate(httpContext);
            }
        }
    }
}
