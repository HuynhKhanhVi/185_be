
using FluentFTP;
using System;
using System.Net;

namespace AIDI.FTP
{
    public class FtpProvider : FtpContext
    {
        private string _serverDetails;

        public FtpProvider(RemoteSystemSetting setting)
        {
            _serverDetails = FtpHelper.ServerDetails(setting.Host, setting.Port.ToString(), setting.UserName, setting.Type);

            FtpClient = new FtpClient(setting.Host, setting.Port, new NetworkCredential(setting.UserName, setting.Password));

            // FtpClient.ValidateCertificate += OnValidateCertificate;

            FtpClient.DataConnectionType = FtpDataConnectionType.PASV;
            FtpClient.RetryAttempts = 3;
            FtpClient.SocketKeepAlive = true;

            // FtpClient.EncryptionMode = FtpEncryptionMode.Explicit;
            // FtpClient.SslProtocols
            // FtpClient.Port = setting.Port;
        }

        public override string ServerDetails()
        {
            return _serverDetails;
        }
    }
}
