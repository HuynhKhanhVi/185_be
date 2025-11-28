using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Configurations;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogLogins;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Providers;
using AIDI.Core.SendEmails;
using AIDI.Core.Services.Notifications;
using AIDI.Core.Services.Staffs;
using AIDI.Core.Services.Users;
using AIDI.Core.SignalR;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Auths;
using AIDI.JS.Notifications;
using AIDI.JS.SendEmails;
using AIDI.Model.Config;
using AIDI.Model.Databases.LogModels;
using AIDI.Model.Databases.Staffs;
using AIDI.Model.Databases.Users;
using AIDI.Model.Systems.TemplateSendEmails;
using AIDI.Model.Systems.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using xNet;
using static AIDI.Define.LanguageConstants.KeyFiles;
using static Emgu.Util.Platform;
using HttpMethod = System.Net.Http.HttpMethod;

namespace AIDI.API.Controllers.Auths
{
    public class AuthController : CMSController
    {
        private readonly ICore2Context _iCore2Context;
        private readonly IUserService _iUserService;
        private readonly ILogLoginService _iLogLoginService;
        private readonly IStaffService _iStaffService;
        private readonly INotificationService _iNotificationService;
        private readonly ISignalRHelperService _iSignalRHelperService;
        private readonly IEmailSender _iEmailProvider;
        private readonly IConfiguration _iConfiguration;

        public AuthController(IHttpContextAccessor accessor, ICore2Context iCore2Context, IUserService iUserService, ILogLoginService iLogLoginService, IStaffService iStaffService, INotificationService iNotificationService, ISignalRHelperService iSignalRHelperService, IEmailSender emailProvider, IConfiguration iConfiguration) : base(accessor)
        {
            _iCore2Context = iCore2Context;
            _iUserService = iUserService;
            _iLogLoginService = iLogLoginService;
            _iStaffService = iStaffService;
            _iNotificationService = iNotificationService;
            _iSignalRHelperService = iSignalRHelperService;
            _iEmailProvider = emailProvider;
            _iConfiguration = iConfiguration;
        }

        [HttpPost("Logout")]
        public IActionResult Logout([FromBody] AuthLogOutJS authLogOutJS, IHttpClientFactory iHttpClientFactory)
        {
            try
            {
                if (authLogOutJS == null)
                {
                    return ResponseServerExtension.Failure(this, message: "Data invalid");
                }

                if (string.IsNullOrEmpty(authLogOutJS.AccessToken))
                {
                    return ResponseServerExtension.Failure(this, message: "Access token is empty");
                }

                if (string.IsNullOrEmpty(authLogOutJS.RefreshToken))
                {
                    return ResponseServerExtension.Failure(this, message: "Refresh token is empty");
                }

                // Thu hồi refresh token trên IdentityServer
                HttpClient httpClient = iHttpClientFactory.CreateClient();

                string baseApiIdentityServer = _iConfiguration["ApiConfiguration:IdentityServerBaseUrl"];
                string clientIdWeb = _iConfiguration["ApiConfiguration:ClientIds:Web"];
                string secretWeb = _iConfiguration["ApiConfiguration:Secrets:Web"];

                HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, $"{baseApiIdentityServer}/connect/revocation");

                httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue(
                    "Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientIdWeb}:{secretWeb}"))
                );

                httpRequestMessage.Content = new System.Net.Http.FormUrlEncodedContent(new Dictionary<string, string>
                {
                    { "token", authLogOutJS.RefreshToken },
                    { "token_type_hint", "refresh_token" }
                });

                HttpResponseMessage httpResponseMessage = httpClient.Send(httpRequestMessage);

                if (httpResponseMessage.IsSuccessStatusCode)
                {

                }

                JwtMiddleware.RevokeAccessToken(authLogOutJS.AccessToken);

                return ResponseServerExtension.Success(this, message: "Logout successfully", data: null);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Dùng để đăng nhập trên CMS
        /// </summary>
        /// <param name="signInJS"></param>
        /// <returns></returns>
        [HttpPost("SignIn")]
        public IActionResult SignIn([FromBody] SignInJS signInJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                if (signInJS == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.DataInvalid, headerLanguage));
                }

                if (string.IsNullOrEmpty(signInJS.UserName))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.SignIn.EmptyUsername, headerLanguage));
                }

                if (string.IsNullOrEmpty(signInJS.Password))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.SignIn.EmptyPassword, headerLanguage));
                }

                UserModel user = _iUserService.GetByUserName(signInJS.UserName);

                if (user == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.SignIn.UserNotFound, headerLanguage));
                }

                if (user.Status == (int)UserConstants.Statuses.Disable)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.SignIn.Block, headerLanguage));
                }

                if (user.Status == (int)UserConstants.Statuses.DisableTemporary)
                {
                    string message = LanguageService.TranslateFile(LanguageConstants.KeyFiles.SignIn.BlockTemporary);

                    if (user.BlockFromDate != null && user.BlockToDate != null)
                    {
                        TimeSpan timeSpan = user.BlockToDate.Value - user.BlockFromDate.Value;

                        message = message.Replace("{0}", $"{timeSpan.TotalMinutes} minutes");
                    }
                    else
                    {
                        message = message.Replace(" {0} ", " ");
                    }

                    return ResponseServerExtension.Failure(this, message: message);
                }

                string passwordHash = PasswordUtil.CreateMD5Hash(signInJS.Password);

                if (passwordHash != user.PasswordHash)
                {
                    BlockUserModel blockUser = _iUserService.GetCacheBlock(user.ID);

                    if (blockUser == null)
                    {
                        blockUser = new BlockUserModel();
                    }

                    blockUser.BlockType = (int)UserConstants.BlockTypes.WrongPassword;
                    blockUser.Times = blockUser.Times + 1;
                    blockUser.UserID = user.ID;

                    if (blockUser.Times >= ConfigConstants.User.MaxTimeWrongPassword)
                    {
                        _iUserService.BlockTemporaryWrongPassword(user.ID);

                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.SignIn.Block, headerLanguage));
                    }
                    else
                    {
                        _iUserService.SetCacheBlock(blockUser);
                    }

                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.SignIn.WrongPassword, headerLanguage));
                }

                string ip = HttpContext.GetIP();

                string appVersion = HttpContext.Request.GetAppVersion();
                string deviceId = HttpContext.Request.GetDeviceID();
                string deviceName = HttpContext.Request.GetDeviceName();
                string systemVersion = HttpContext.Request.GetSystemVersion();
                string systemOS = HttpContext.Request.GetSystemOS();
                string buildId = HttpContext.Request.GetBuildID();

                _iLogLoginService.SaveLog(new LogLoginModel
                {
                    UserID = user.ID,
                    IP = ip,
                    LoginDate = DateTime.Now,
                    AppVersion = appVersion,
                    DeviceID = deviceId,
                    DeviceName = deviceName,
                    SystemVersion = systemVersion,
                    SystemOS = systemOS,
                    BuildID = buildId
                });

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = _iUserService.Authenticate(user, ip, SiteKeyConfig.UrlAppMobile);

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.SignIn.Successfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        public class ListAdminJS
        {
            public string? adminId { get; set; }
            public string? emailPersonal { get; set; }
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordJS forgotJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                if (string.IsNullOrEmpty(forgotJS.Email))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ForgotPassword.EmailEmpty, headerLanguage));
                }

                // check email already exist in system
                StaffModel staff = _iStaffService.CheckStaffByEmail(forgotJS.Email);

                if (staff == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ForgotPassword.NotExistEmail, headerLanguage));
                }


                List<ListAdminJS> adminIds = _iCore2Context.Query<ListAdminJS>($@"
                                    select u.ID as adminId, s.EmailPersonal from Users u
                                    join Roles r on u.RoleID = r.ID and r.IsAdmin = 1
                                    left join Staffs s on u.ID = s.UserID
                                    where ISNULL(u.IsDeleted,0) = 0 and u.[Status] = 1"
                                ).ToList();

                List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                string content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.AccountContent, headerLanguage).Replace("{0}", $"{staff.FirstName} {staff.LastName} ({staff.Email})");


                #region Send email to admin
                string subject = "Thông báo";
                string contentEmail = "aloalo alo";

                #endregion

                foreach (var admin in adminIds)
                {
                    string notiID = Guid.NewGuid().ToString();
                    NotificationCreateJS objNoti = new NotificationCreateJS
                    {
                        ID = notiID,
                        Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.AccountTitle, headerLanguage),
                        Content = content,
                        Type = (int)NotificationsConstants.Type.System,
                        RefID = staff.ID,
                        Time = DateTime.Now,
                        From = "System",
                        To = admin.adminId,
                        UniqueKey = FunctionConstants.Staff
                    };

                    notificationCreateJS.Add(objNoti);

                    NotificationCreateJS objSendNoti = new NotificationCreateJS
                    {
                        ID = notiID,
                        Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.AccountTitle, headerLanguage),
                        Content = content,
                        Type = (int)NotificationsConstants.Type.System,
                        RefID = staff.ID,
                        Time = DateTime.Now,
                        From = "System",
                        To = null,
                        UniqueKey = FunctionConstants.Staff,
                    };

                    await _iEmailProvider.SendEmailAsync(
                                admin.emailPersonal,
                                "Đặt lại mật khẩu",
                                 content);

                    // Gửi thông báo
                    await _iSignalRHelperService.SendSingleNotification(admin.adminId, objSendNoti);
                }

                _iNotificationService.CreateBatch(notificationCreateJS);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = null;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ForgotPassword.SendRequestSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}
