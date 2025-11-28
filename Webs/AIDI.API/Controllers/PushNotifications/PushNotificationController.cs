using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.SendEmails;
using AIDI.Core.Services.Folders;
using AIDI.Core.Services.Notifications;
using AIDI.Core.Services.PushNotifications;
using AIDI.Core.Services.Staffs;
using AIDI.Core.Services.TemplateEmails;
using AIDI.Core.Services.UserConcurrentlies;
using AIDI.Core.Services.Users;
using AIDI.Core.SignalR;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Model.Config;
using AIDI.Model.Databases.PushNotification;
using AIDI.Model.Systems.PushNotifications;
using EllipticCurve;
using FirebaseAdmin.Messaging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using WebPush;

namespace AIDI.API.Controllers.PushNotifications
{
    public class PushNotificationController : CMSController
    {
        private readonly IPushNotificationService _iPushNotificationService;

        public PushNotificationController(IHttpContextAccessor accessor, IPushNotificationService iPushNotificationService) : base(accessor)
        {
            _iPushNotificationService = iPushNotificationService;
        }

        [HttpDelete("UnSubscribe")]
        public IActionResult UnSubscribe(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return BadRequest();
                }

                _iPushNotificationService.UnSubcribe(id);

                return Json(new
                {
                   
                });
            }
            catch
            {
                return BadRequest();
            }
        }

        [Authorize]
        [HttpPost("Subscribe")]
        public IActionResult Subscribe([FromBody] WebPushNotificationModel webPushNotification)
        {
            try
            {
                if (webPushNotification == null)
                {
                    return BadRequest();
                }

                if (string.IsNullOrEmpty(webPushNotification.Token))
                {
                    return BadRequest();
                }

                string userId = CurrentUser.UserID;

                string id = Guid.NewGuid().ToString();

                string ip = HttpContext.GetIP();

                PushNotificationModel pushNotificationModel = new PushNotificationModel
                {
                    ID = id,
                    UserID = userId,
                    IP = ip,
                    CreatedDate = DateTime.Now,
                    Token = webPushNotification.Token
                };

                id = _iPushNotificationService.Subcribe(pushNotificationModel);

                if (string.IsNullOrEmpty(id))
                {
                    return BadRequest();
                }

                return Json(new
                {
                    id
                });
            }
            catch
            {
                return BadRequest();
            }
        }

        [HttpPost("SendByUserID")]
        public IActionResult SendByUserID(string userId, string title, string body)
        {
            try
            {
                _iPushNotificationService.SendByUserID(userId, 5, "Title", "Content");

                return Json(new
                {

                });
            }
            catch
            {
                return BadRequest();
            }
        }

        //[HttpGet("CreateKey")]
        //public IActionResult CreateKey()
        //{
        //    VapidDetails vapidDetails = VapidHelper.GenerateVapidKeys();

        //    Console.WriteLine("Public: " + vapidDetails.PublicKey);
        //    Console.WriteLine("Private: " + vapidDetails.PrivateKey);

        //    return Ok();
        //}
    }
}
