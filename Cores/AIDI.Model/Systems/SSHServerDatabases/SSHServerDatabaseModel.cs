using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Systems.SSHServerDatabases
{
    public class SSHServerDatabaseModel
    {
        public string SSHServer { get; set; }

        public string SSHUserName { get; set; }

        public string SSHPassword { get; set; }

        public string DatabaseServer { get; set; }

        public string DatabaseUserName { get; set; }

        public string DatabasePassword { get; set; }

        public string DatabaseName { get; set; }

        public static SSHServerDatabaseModel Configure(IConfigurationSection configurationSection)
        {
            SSHServerDatabaseModel sshServerDatabaseModel = new SSHServerDatabaseModel();

            sshServerDatabaseModel.SSHServer = configurationSection["SSHServer"];
            sshServerDatabaseModel.SSHUserName = configurationSection["SSHUserName"];
            sshServerDatabaseModel.SSHPassword = configurationSection["SSHPassword"];
            sshServerDatabaseModel.DatabaseServer = configurationSection["DatabaseServer"];
            sshServerDatabaseModel.DatabaseUserName = configurationSection["DatabaseUserName"];
            sshServerDatabaseModel.DatabasePassword = configurationSection["DatabasePassword"];
            sshServerDatabaseModel.DatabaseName = configurationSection["DatabaseName"];

            return sshServerDatabaseModel;
        }
    }
}
