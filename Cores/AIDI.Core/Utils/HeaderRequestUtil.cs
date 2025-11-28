using AIDI.Define;
using Microsoft.AspNetCore.Http;
using Renci.SshNet.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Utils
{
    public static class HeaderRequestUtil
    {
        public static string GetValue(this HttpRequest httpRequest, string key)
        {
            string value = "";

            try
            {
                value = httpRequest.Headers[key].ToString();
            }
            catch { }

            return value;
        }

        public static string GetLanguageTranslate(this HttpRequest httpRequest)
        {
            string value = "";

            try
            {
                value = httpRequest.Headers[ConfigConstants.Language.TranslateKeyHeader].ToString();
            }
            catch { }

            return value;
        }

        public static string GetDeviceID(this HttpRequest httpRequest)
        {
            string value = "";

            try
            {
                value = httpRequest.Headers[ConfigConstants.HeaderRequest.DeviceIDKey].ToString();
            }
            catch { }

            return value;
        }

        public static string GetDeviceName(this HttpRequest httpRequest)
        {
            string value = "";

            try
            {
                value = httpRequest.Headers[ConfigConstants.HeaderRequest.DeviceNameKey].ToString();
            }
            catch { }

            return value;
        }

        public static string GetSystemVersion(this HttpRequest httpRequest)
        {
            string value = "";

            try
            {
                value = httpRequest.Headers[ConfigConstants.HeaderRequest.SystemVersionKey].ToString();
            }
            catch { }

            return value;
        }

        public static string GetSystemOS(this HttpRequest httpRequest)
        {
            string value = "";

            try
            {
                value = httpRequest.Headers[ConfigConstants.HeaderRequest.SystemOSKey].ToString();
            }
            catch { }

            return value;
        }

        public static string GetAppVersion(this HttpRequest httpRequest)
        {
            string value = "";

            try
            {
                value = httpRequest.Headers[ConfigConstants.HeaderRequest.AppVersionKey].ToString();
            }
            catch { }

            return value;
        }

        public static string GetBuildID(this HttpRequest httpRequest)
        {
            string value = "";

            try
            {
                value = httpRequest.Headers[ConfigConstants.HeaderRequest.BuildIDKey].ToString();
            }
            catch { }

            return value;
        }
    }
}
