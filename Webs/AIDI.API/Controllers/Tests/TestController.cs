using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.CloudCDNs;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Providers;
using AIDI.Core.SendEmails;
using AIDI.Core.Services.Folders;
using AIDI.Core.Services.Users;
using AIDI.Dapper.Interfaces;
using AIDI.Model.Systems.SendEmails;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AIDI.API.Controllers.Tests
{
    public class TestController : CMSController
    {
        private readonly IEmailProvider _iEmailProvider;
        private readonly ISendEmailQueueService _iSendEmailQueueService;
        private readonly ICloudCDNDeleteQueueService _iCloudCDNDeleteQueueService;

        public TestController(IHttpContextAccessor accessor, IEmailProvider iEmailProvider, ISendEmailQueueService iSendEmailQueueService, ICloudCDNDeleteQueueService iCloudCDNDeleteQueueService  ) : base(accessor)
        {
            _iEmailProvider = iEmailProvider;
            _iSendEmailQueueService = iSendEmailQueueService;
            _iCloudCDNDeleteQueueService = iCloudCDNDeleteQueueService;
        }

        [HttpGet("Test")]
        //[Authorize]
        public async Task<IActionResult> Test()
        {
            //  ResultSendEmailModel resultSend = await _iEmailProvider.SendEmails("Subject", "PlainText", "<h1>Hello</h1>", new System.Collections.Generic.List<string>() { "buihuuloc002244@gmail.com" }, null, null, null);

            // await _iEmailProvider.SendGrid("buihuuloc002244@gmail.com", "a", "b");

            //_iEmailProvider.SendEmail2s(null, CurrentUser.UserID, "Subject", "<h1>Hello</h1>", new System.Collections.Generic.List<string>() { "buihuuloc002244@gmail.com" }, true, new System.Collections.Generic.List<PathFileSendEmailModel>()
            //{
            //    new PathFileSendEmailModel() { Type = Define.SendEmailConstants.PathFileTypes.Global, Path = "https://t4.ftcdn.net/jpg/13/89/17/79/360_F_1389177954_9jRTCRAmBjQZuNk8JolaPlLJREQ97NH8.jpg" }
            //}, null, null);

            //await _iSendEmailQueueService.QueueSendEmailTask(new JS.SendEmails.SendEmailJS
            //{
            //    Subject = "Subject",
            //   IsBodyHTML = true,
            //   Content = "<h1>Hello</h1>",
            //   From = "tranduyphong27121995@gmail.com",
            //   Tos = new System.Collections.Generic.List<string>() { "buihuuloc002244@gmail.com" },
            //   IsPostFile = false
            //});

            await _iCloudCDNDeleteQueueService.QueueDeleteTask(new JS.CloudCDNs.DeleteFileJS
            {
                PathFiles = new System.Collections.Generic.List<JS.CloudCDNs.DeleteFileItemJs>()
                {
                    new JS.CloudCDNs.DeleteFileItemJs()
                    {
                        PathFile = "storages\\2025\\07\\02\\3156c8cf-6b66-491f-b933-8a36dd6145e8\\chua_giac_vien_thumbnail_2025_07_02_16_00_41.jpg",
                        IsPrivate = true
                    },
                    new JS.CloudCDNs.DeleteFileItemJs()
                    {
                        PathFile = "storages\\2025\\07\\02\\3156c8cf-6b66-491f-b933-8a36dd6145e8\\chua_giac_vien_thumbnail_2025_07_02_16_24_53.jpg",
                        IsPrivate = true
                    }
                }
            });

            return Ok();
        }
    }
}
