using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIDI.Redis
{
    public static class ConfigRedis
    {
        private static IConfigurationSection _configurationSection;

        public static void Configure(IConfigurationSection configurationSection)
        {
            _configurationSection = configurationSection;
        }

        public static string ConnectionString => _configurationSection["UrlRedis"];
    }
}
