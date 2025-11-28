using AIDI.Core.Services.Permissions;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Chats;
using AIDI.JS.Notifications;
using AIDI.Model.Config;
using AIDI.Model.Databases.PushNotification;
using AIDI.Model.Systems.PushNotifications;
using EllipticCurve;
using FirebaseAdmin.Messaging;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.X9;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using WebPush;
using static Google.Rpc.Help.Types;
using AngleSharp;
using AngleSharp.Html.Parser;
using AngleSharp.Html.Dom;

namespace AIDI.Core.Services.PushNotifications
{
    public interface IPushNotificationService : IEntityService<PushNotificationModel>
    {
        string Subcribe(PushNotificationModel pushNotificationModel);

        List<PushNotificationModel> GetByUserID(string userId);

        bool SendByUserID(string userId, int type, string title, string content, object data = null);

        Task<bool> SendByUserIDs(List<string> userIds, int type, string title, string content, object data = null);

        bool UnSubcribe(string id);
    }

    public class PushNotificationService : EntityService<PushNotificationModel>, IPushNotificationService
    {
        private readonly IAppSettings _iAppSettings;
        private readonly ICore2Context _iCore2Context;

        public PushNotificationService(ICore2Context iCore2Context, IAppSettings iAppSettings)
        {
            _iCore2Context = iCore2Context;
            _iAppSettings = iAppSettings;
        }

        public List<PushNotificationModel> GetByUserID(string userId)
        {
            List<PushNotificationModel> pushNotifications = _iCore2Context.Query<PushNotificationModel>("SELECT * FROM PushNotifications WHERE UserID = @UserID AND ISNULL(Token, '') != ''", new
            {
                UserID = userId
            }).ToList();

            return pushNotifications;
        }

        public List<PushNotificationModel> GetByUserIDs(List<string> userIds)
        {
            List<PushNotificationModel> pushNotifications = _iCore2Context.Query<PushNotificationModel>("SELECT * FROM PushNotifications WHERE UserID IN @UserID AND ISNULL(Token, '') != ''", new
            {
                UserID = userIds
            }).ToList();

            return pushNotifications;
        }

        public bool SendByUserID(string userId, int type, string title, string content, object data)
        {
            List<PushNotificationModel> pushNotificationModels = GetByUserID(userId);

            for (int i = 0; i < pushNotificationModels.Count; i++)
            {
                try
                {
                    //PushNotificationModel pushNotificationModel = pushNotificationModels[i];    

                    //PushSubscription pushSubscription = new PushSubscription
                    //{
                    //    Endpoint = pushNotificationModel.EndPoint,
                    //    Auth = pushNotificationModel.Auth,
                    //    P256DH = pushNotificationModel.P256DH
                    //};

                    //VapidDetails vapidDetails = new VapidDetails(
                    //    _iAppSettings.UrlCMS,
                    //    _iAppSettings.WebPushNotificationPublicKey,
                    //    _iAppSettings.WebPushNotificationPrivateKey
                    //);

                    //WebPushClient webPushClient = new WebPushClient();

                    //string payload = JsonConvert.SerializeObject(new
                    //{
                    //    title = title,
                    //    body = body
                    //});

                    //webPushClient.SendNotification(pushSubscription, payload, vapidDetails);
                    // Data-only: no "notification" block to ensure SW receives it

                    Message message = new Message
                    {
                        Token = pushNotificationModels[i].Token,
                        Webpush = new WebpushConfig
                        {
                            // fcm_options.link is used by Chrome to open when clicking notification
                            FcmOptions = new WebpushFcmOptions { Link = _iAppSettings.UrlCMS },
                            Headers = new Dictionary<string, string>
                            {
                                // TTL 1 ngày (tùy chỉnh)
                                ["TTL"] = "86400"
                            }
                        },
                        Data = new Dictionary<string, string>
                        {
                            // Your SW can read these fields to showNotification
                            ["title"] = title,
                            ["body"] = content,
                            ["icon"] = _iAppSettings.UrlCMS + "logo.png",
                            ["type"] = type.ToString(),
                            ["data"] = data != null ? JsonConvert.SerializeObject(data) : ""
                            // ["icon"] = "https://localhost:3000/logo.png",
                            // ["link"] = "https://localhost:3000"
                        }
                    };

                    FirebaseMessaging.DefaultInstance.SendAsync(message);
                }
                catch { }
            }

            return true;
        }

        public async Task<bool> SendByUserIDs(List<string> userIds, int type, string title, string content, object data)
        {
            try
            {
                List<PushNotificationModel> pushNotificationModels = GetByUserIDs(userIds);

                for (int i = 0; i < pushNotificationModels.Count; i++)
                {
                    HtmlParser htmlParser = new HtmlParser();
                    IHtmlDocument iHTMLDocument = htmlParser.ParseDocument(content);

                    content = iHTMLDocument.Body?.TextContent?.Trim() ?? content;

                    htmlParser = new HtmlParser();
                    iHTMLDocument = htmlParser.ParseDocument(title);

                    title = iHTMLDocument.Body?.TextContent?.Trim() ?? title;

                    Message message = new Message
                    {
                        Token = pushNotificationModels[i].Token,
                        Webpush = new WebpushConfig
                        {
                            // fcm_options.link is used by Chrome to open when clicking notification
                            FcmOptions = new WebpushFcmOptions { Link = "https://localhost:3000" },
                            Headers = new Dictionary<string, string>
                            {
                                // TTL 1 ngày (tùy chỉnh)
                                ["TTL"] = "86400"
                            }
                        },
                        Data = new Dictionary<string, string>
                        {
                            // Your SW can read these fields to showNotification
                            ["title"] = title,
                            ["body"] = content,
                            ["icon"] = _iAppSettings.UrlCMS + "logo.png",
                            ["type"] = type.ToString(),
                            ["data"] = data != null ? JsonConvert.SerializeObject(data) : ""
                            // ["icon"] = "https://localhost:3000/logo.png",
                            // ["link"] = "https://localhost:3000"
                        }
                    };

                    FirebaseMessaging.DefaultInstance.SendAsync(message);
                }
            }
            catch
            {
                
            }

            return true;
        }

        public string Subcribe(PushNotificationModel pushNotificationModel)
        {
            string id = string.IsNullOrEmpty(pushNotificationModel.ID) ? Guid.NewGuid().ToString() : pushNotificationModel.ID;

            int execute = _iCore2Context.Execute("INSERT INTO PushNotifications (ID, UserID, EndPoint, P256DH, Auth, [IP], CreatedDate, Token) VALUES (@ID, @UserID, @EndPoint, @P256DH, @Auth, @IP, @CreatedDate, @Token)", new
            {
                ID = id,
                UserID = pushNotificationModel.UserID,
                EndPoint = pushNotificationModel.EndPoint,
                P256DH = pushNotificationModel.P256DH,
                Auth = pushNotificationModel.Auth,
                IP = pushNotificationModel.IP,
                CreatedDate = pushNotificationModel.CreatedDate,
                Token = pushNotificationModel.Token
            });

            if (execute > 0)
            {
                return id;
            }

            return "";
        }

        public bool UnSubcribe(string id)
        {
            return _iCore2Context.Execute("DELETE PushNotifications WHERE ID = @ID", new
            {
                ID = id
            }) > 0;
        }
    }
}
