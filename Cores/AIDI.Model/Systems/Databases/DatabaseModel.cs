using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Systems.Databases
{
    public class DatabaseModel
    {
        public string DatabaseServer { get; set; }

        public string DatabaseUserName { get; set; }

        public string DatabasePassword { get; set; }

        public string DatabaseName { get; set; }

        public uint DatabasePort { get; set; }

        public static DatabaseModel Configure(IConfigurationSection configurationSection)
        {
            DatabaseModel databaseModel = new DatabaseModel();

            databaseModel.DatabaseServer = configurationSection["DatabaseServer"];
            databaseModel.DatabasePort = Convert.ToUInt32(configurationSection["DatabasePort"]);
            databaseModel.DatabaseUserName = configurationSection["DatabaseUserName"];
            databaseModel.DatabasePassword = configurationSection["DatabasePassword"];
            databaseModel.DatabaseName = configurationSection["DatabaseName"];

            return databaseModel;
        }
    }
}
