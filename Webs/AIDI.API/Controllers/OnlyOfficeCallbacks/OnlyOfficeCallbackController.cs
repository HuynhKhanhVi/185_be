using AIDI.API.Controllers.CMSs;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Services.Folders;
using AIDI.Core.Services.Users;
using AIDI.Dapper.Interfaces;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Net.Http;
using AIDI.JS.OnlyOffices;
using static System.Runtime.InteropServices.JavaScript.JSType;
using AIDI.Define;
using static AIDI.Define.ConfigConstants;
using Newtonsoft.Json;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using AIDI.Core.OnlyOffices;
using System.Threading;
using Quartz.Impl.Triggers;
using AIDI.Core.Utils;
using System.Text;
using AIDI.Core.Authorize;

namespace AIDI.API.Controllers.OnlyOfficeCallbacks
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

        public OnlyOfficeCallbackController(IHttpContextAccessor accessor, ICore2Context iCore2Context, IUserService iUserService, IFolderService iFolderService, ILogActionService iLogActionService, IFileService iFileService, IFolderRoleService iFolderRoleService, IWebHostEnvironment iWebHostEnvironment, IOnlyOfficeService iOnlyOfficeService) : base(accessor)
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

                FileStream fileStream = new FileStream(onlyOfficeReceiveCallBackJS.FilePath, FileMode.Open, FileAccess.Read, FileShare.Read);

                string filePath = onlyOfficeReceiveCallBackJS.FilePath;

                string contentType = FileUtil.GetContentType(filePath);

                string fileName = Path.GetFileName(filePath);

                return File(fileStream, contentType, fileName);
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

                onlyOfficeReceiveCallBackJS.SavePath = savePath;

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
