using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Configurations
{
    public class SocketCoreConfig
    {
        private static IConfigurationSection _configuration;

        public static void Configure(IConfigurationSection configuration)
        {
            _configuration = configuration;
        }

        public static string Url => _configuration["Url"];
    }
}
