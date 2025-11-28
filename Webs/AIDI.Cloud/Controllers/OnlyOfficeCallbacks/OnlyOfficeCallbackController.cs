using AIDI.Cloud.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.OnlyOffices;
using AIDI.Core.Services.Folders;
using AIDI.Core.Services.Users;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.CloudCDNs;
using AIDI.JS.OnlyOffices;
using AIDI.Model.Config;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Quartz.Impl.Triggers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using static AIDI.Define.ConfigConstants;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AIDI.Cloud.Controllers.OnlyOfficeCallbacks
{
    public class OnlyOfficeCallbackController : CMSController
    {
        private readonly ICore2Context _iCore2Context;
        private readonly IUserService _iUserService;
        private readonly IFolderService _iFolderService;
        private readonly ILogActionService _iLogActionService;
        private readonly IFileService _iFileService;
        private readonly IFolderRoleService _iFolderRoleService;
        private readonly IWebHostEnvironment _iWebHostEnvironment;
        private readonly IOnlyOfficeService _iOnlyOfficeService;
        private static readonly SemaphoreSlim receiveCallback = new SemaphoreSlim(1, 1);

        public OnlyOfficeCallbackController(IHttpContextAccessor accessor, ICore2Context iCore2Context, IUserService iUserService, IFolderService iFolderService, ILogActionService iLogActionService, IFileService iFileService, IFolderRoleService iFolderRoleService, IWebHostEnvironment iWebHostEnvironment, IOnlyOfficeService iOnlyOfficeService, IAppSettings iAppSettings) : base(accessor, iAppSettings)
        {
            _iCore2Context = iCore2Context;
            _iUserService = iUserService;
            _iFolderService = iFolderService;
            _iLogActionService = iLogActionService;
            _iFileService = iFileService;
            _iFolderRoleService = iFolderRoleService;
            _iWebHostEnvironment = iWebHostEnvironment;
            _iOnlyOfficeService = iOnlyOfficeService;
        }

        [HttpGet("GetFileByUniqueKey")]
        [Authorize]
        public async Task<IActionResult> GetFileByUniqueKey(string uniqueKey, string folderTime = "")
        {
            try
            {
                string rootFolder = AppDomain.CurrentDomain.BaseDirectory;

                DateTime now = DateTime.Now;

                string handleFolderTime = string.IsNullOrEmpty(folderTime) ? now.ToString("yyyy/MM/dd") : folderTime;

                string folderPath = Path.Combine(rootFolder, OnlyOfficeConstants.RootFolder, handleFolderTime, uniqueKey);

                string filePathJson = Path.Combine(folderPath, $"{uniqueKey}.json");

                if (!System.IO.File.Exists(filePathJson))
                {
                    return NotFound("File not found");
                }

                FileStream fileStreamJson = new FileStream(filePathJson, FileMode.Open, FileAccess.Read, FileShare.Read);

                using StreamReader streamReader = new StreamReader(fileStreamJson, Encoding.UTF8);

                string json = streamReader.ReadToEnd();

                OnlyOfficeReceiveCallBackJS onlyOfficeReceiveCallBackJS = JsonConvert.DeserializeObject<OnlyOfficeReceiveCallBackJS>(json);

                if (onlyOfficeReceiveCallBackJS == null)
                {
                    return NotFound("File not found");
                }

                if (string.IsNullOrEmpty(onlyOfficeReceiveCallBackJS.FilePath))
                {
                    return NotFound("File not found");
                }

                if (!System.IO.File.Exists(onlyOfficeReceiveCallBackJS.FilePath))
                {
                    return NotFound("File not found");
                }

                //FileStream fileStream = new FileStream(onlyOfficeReceiveCallBackJS.FilePath, FileMode.Open, FileAccess.Read, FileShare.Read);

                //string filePath = onlyOfficeReceiveCallBackJS.FilePath;

                //string contentType = FileUtil.GetContentType(filePath);

                //string fileName = Path.GetFileName(filePath);

                //return File(fileStream, contentType, fileName);

                string contentType = FileUtil.GetContentType(onlyOfficeReceiveCallBackJS.FilePath); // optional

                string fileName = Path.GetFileName(onlyOfficeReceiveCallBackJS.FilePath);

                return PhysicalFile(onlyOfficeReceiveCallBackJS.FilePath, contentType, fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error get file: {ex.Message}");
            }
        }

        [HttpPost("ReceiveCallback")]
        public async Task<IActionResult> ReceiveCallback([FromBody] OnlyOfficeReceiveCallBackJS onlyOfficeReceiveCallBackJS)
        {
            try
            {   
                if (onlyOfficeReceiveCallBackJS == null)
                {
                    return Ok(new { error = 0 });
                }

                Console.WriteLine("OnlyOffice callback received:");

                Console.WriteLine(JsonConvert.SerializeObject(onlyOfficeReceiveCallBackJS));

                IQueryCollection queries = HttpContext.Request.Query;

                string savePath = queries["savePath"].ToString();
                bool isPrivate = false;
                
                bool.TryParse(queries["isPrivate"].ToString(), out isPrivate);

                onlyOfficeReceiveCallBackJS.SavePath = savePath;
                onlyOfficeReceiveCallBackJS.IsPrivate = isPrivate;

                bool result = await _iOnlyOfficeService.ReceiveCallback(onlyOfficeReceiveCallBackJS);

                return Ok(new { error = 0 });
            }
            catch
            {
                return Ok(new { error = 0 });
            }
        }
    }
}
