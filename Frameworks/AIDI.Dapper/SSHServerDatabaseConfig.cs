using AIDI.Model.Systems.SSHServerDatabases;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Dapper
{
    public class SSHServerDatabaseConfig
    {
        private static IConfigurationSection _configurationSection;

        public static void Configure(IConfigurationSection configurationSection)
        {
            _configurationSection = configurationSection;

            SSHServerDatabaseConfig.SSHServerDatabase1 = SSHServerDatabaseModel.Configure(configurationSection.GetSection("CoreConnection"));
        }

        public static SSHServerDatabaseModel SSHServerDatabase1 { get; set; }
    }
}
