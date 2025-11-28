using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Configurations
{
    public class SiteKeyConfig
    {
        private static IConfigurationSection _configuration;

        public static void Configure(IConfigurationSection configuration)
        {
            _configuration = configuration;
        }

        public static string UrlAPI => _configuration["IssUser:API"];

        public static string UrlAppMobile => _configuration["IssUser:AppMobile"];

        public static string Token => _configuration["Secret"];
    }
}
