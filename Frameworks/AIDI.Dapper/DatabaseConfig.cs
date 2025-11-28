using AIDI.Model.Systems.Databases;
using Microsoft.Extensions.Configuration;

namespace AIDI.Dapper
{
    public class DatabaseConfig
    {
        private static IConfigurationSection _configurationSection;

        public static void Configure(IConfigurationSection configurationSection)
        {
            _configurationSection = configurationSection;

            DatabaseConfig.DatabaseModel1 = DatabaseModel.Configure(configurationSection.GetSection("CoreConnection"));
        }

        public static DatabaseModel DatabaseModel1 { get; set; }
    }
}
