using AIDI.Model.Systems.Backups;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AIDI.Model.Config
{
    public interface IAppSettings
    {
        string Secret { get; set; }

        string UrlHost { get; set; }

        string UrlReact { get; set; }

        string UrlCMS { get; set; }

        bool SendEmail { get; set; }

        bool SiteMapAutoUpdate { get; set; }

        bool IsCountView { get; set; }

        string Redis { get; set; }

        string EmailMask { get; set; }

        string EmailAccount { get; set; }

        string EmailPassword { get; set; }

        string TwilioACCOUNTSID { get; set; }

        string TwilioAUTHTOKEN { get; set; }

        string TwilioPhone { get; set; }

        bool IsLoginMutiple { get; set; }

        public string ServerKeyPushNotificationFCM { get; set; }

        public string ApplicationId { get; set; }

        public string UrlClient { get; set; }

        public List<string> Languages { get; set; }

        public string ServerNameFileCloud { get; set; }

        public List<string> CloudCDNs { get; set; }

        public string SecretXorCrypt { get; set; }

        public int MinuteXorCrypt { get; set; }

        public string PathFFMPEG { get; set; }

        public string PathBlender { get; set; }

        public string PathScriptGlbToThumbnail { get; set; }

        public string SecretKeyAES2 { get; set; }

        public SendMailAppSettingModel SendEmailConfig { get; set; }

        public List<string> SendEmails { get; set; }

        public string PathPython { get; set; }

        public string PathFFmpegVoice { get; set; }

public List<string> DomainOrIPWhitelists { get; set; }

        RabbitMQSettingModel RabbitMQ { get; set; }

        public List<BackupModel> Backups { get; set; }

        public string WebPushNotificationPublicKey { get; set; }

        public string WebPushNotificationPrivateKey { get; set; }
    }

    public class AppSettings : IAppSettings
    {
        public string Secret { get; set; }

        public string UrlHost { get; set; }

        public string UrlCMS { get; set; }

        public bool SendEmail { get; set; }

        public bool SiteMapAutoUpdate { get; set; }

        public bool IsCountView { get; set; }

        public string Redis { get; set; }

        public string EmailMask { get; set; }

        public string EmailAccount { get; set; }

        public string EmailPassword { get; set; }

        public string TwilioACCOUNTSID { get; set; }

        public string TwilioAUTHTOKEN { get; set; }

        public string TwilioPhone { get; set; }

        public string UrlReact { get; set; }

        public bool IsLoginMutiple { get; set; }

        public string ServerKeyPushNotificationFCM { get; set; }

        public string ApplicationId { get; set; }

        public string UrlClient { get; set; }

        public List<string> Languages { get; set; }

        public string ServerNameFileCloud { get; set; }

        public List<string> CloudCDNs { get; set; }

        public string SecretXorCrypt { get; set; }

        public int MinuteXorCrypt { get; set; }

        public string PathFFMPEG { get; set; }

        public string PathBlender { get; set; }

        public string PathScriptGlbToThumbnail { get; set; }

        public string SecretKeyAES2 { get; set; }

        public SendMailAppSettingModel SendEmailConfig { get; set; }

        public List<string> SendEmails { get; set; }

        public string PathPython { get; set; }

        public string PathFFmpegVoice { get; set; }

 public RabbitMQSettingModel RabbitMQ { get; set; }

        public List<BackupModel> Backups { get; set; }
 public List<string> DomainOrIPWhitelists { get; set; }

        public string WebPushNotificationPublicKey { get; set; }

        public string WebPushNotificationPrivateKey { get; set; }
    }
}
