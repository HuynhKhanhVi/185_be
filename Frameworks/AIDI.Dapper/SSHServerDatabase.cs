using AIDI.Define;
using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Dapper
{
    public class SSHServerDatabase
    {
        public static (int status, string meessage, SshClient SshClient, uint port) ConnectSSHServer(string sshHostName, string sshUserName, string sshPassword = null,
    string sshKeyFile = null, string sshPassPhrase = null, int sshPort = 22, string databaseServer = "localhost", int databasePort = 3306)
        {
            try
            {
                // Check arguments
                if (string.IsNullOrEmpty(sshHostName))
                {
                    return (-1, "SSH Hostname không hợp lệ", null, 0);
                }

                if (string.IsNullOrEmpty(sshUserName))
                {
                    return (-2, "SSH Username không hợp lệ", null, 0);
                }

                if (string.IsNullOrEmpty(sshPassword) && string.IsNullOrEmpty(sshKeyFile))
                {
                    return (-3, "SSH Password hoặc SSH Keyfile không hợp lệ", null, 0);
                }

                if (string.IsNullOrEmpty(databaseServer))
                {
                    return (-4, "Database server không hợp lệ", null, 0);
                }

                // Define the authentication methods to use (in order)
                List<AuthenticationMethod> authenticationMethods = new List<AuthenticationMethod>();

                if (!string.IsNullOrEmpty(sshKeyFile))
                {
                    authenticationMethods.Add(new PrivateKeyAuthenticationMethod(sshUserName,
                        new PrivateKeyFile(sshKeyFile, string.IsNullOrEmpty(sshPassPhrase) ? null : sshPassPhrase)));
                }

                if (!string.IsNullOrEmpty(sshPassword))
                {
                    authenticationMethods.Add(new PasswordAuthenticationMethod(sshUserName, sshPassword));
                }

                // Connect to the SSH server
                Renci.SshNet.ConnectionInfo connectionInfo = new Renci.SshNet.ConnectionInfo(sshHostName, sshPort, sshUserName, authenticationMethods.ToArray());

                SshClient sshClient = new SshClient(connectionInfo);

                sshClient.ConnectionInfo.Timeout = TimeSpan.FromSeconds(SSHConstants.SECOND_TIME_OUT);

                sshClient.KeepAliveInterval = TimeSpan.FromDays(SSHConstants.DAY_SEND_KEEP_ALIVE_INTERVAL);

                sshClient.SendKeepAlive();

                sshClient.Connect();

                // Forward a local port to the database server and port, using the SSH server
                ForwardedPortLocal forwardedPortLocal = new ForwardedPortLocal("127.0.0.1", databaseServer, (uint)databasePort);

                sshClient.AddForwardedPort(forwardedPortLocal);

                forwardedPortLocal.Start();

                return (0, "Kết nối tới SSH Server thành công", sshClient, forwardedPortLocal.BoundPort);
            }
            catch (Exception ex)
            {
                return (-99, ex.Message, null, 0);
            }
        }
    }
}
