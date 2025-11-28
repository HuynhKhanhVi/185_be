using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Websites;
using AIDI.Define;
using AIDI.JS.Websites.Menu;
using AIDI.Model.Config;
using AIDI.Model.Databases.MenuManagements;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace AIDI.API.Controllers.MenuManagements
{
    public class MenuManagementsController : CMSController
    {
        private readonly IMenuManagementsService _iMenuManagementService;
        public MenuManagementsController(
            IHttpContextAccessor accessor,
            IMenuManagementsService iMenuManagementService
        ) : base(accessor)
        {
            _iMenuManagementService = iMenuManagementService;
        }
        /// <summary>
        /// Lấy menu cho cms
        /// </summary>
        [HttpGet("GetListMenu")]
        [Authorize(FunctionConstants.MenuWebsites, ActionConstants.View)]
        public IActionResult GetListMenuForCMS(string searchKey = "", int sortType = 3)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<MenuManagementsModel> menus = _iMenuManagementService.GetMenuManagements(searchKey, sortType);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    menus
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex) 
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
        /// <summary>
        /// Lấy menu cho landing page
        /// </summary>
        [HttpGet("ListMenus")]
        public IActionResult ListMenus()
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<MenuManagementsModel> menus = _iMenuManagementService.GetListMenu();

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    menus
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
        /// <summary>
        /// Tạo menu
        /// </summary>
        [HttpPost("Create")]
        [Authorize]
        public IActionResult Create([FromBody] CreateMenuJS createJS) 
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userId = CurrentUser.UserID;

                MenuManagementsModel payload = new MenuManagementsModel()
                {
                    ID = Guid.NewGuid().ToString(),
                    IsActive = true,
                    Link = createJS.Link,
                    Title = createJS.Title,
                    CreatedDate = DateTime.Now,
                    CreatedBy = userId
                };

                bool exec = _iMenuManagementService.Create(payload);
                if (!exec) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.Menu.CreatedFailure, headerLanguage), data: resultJs);
                }
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.Menu.CreatedSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
        /// <summary>
        /// Cập nhật menu
        /// </summary>
        [HttpPut("Update")]
        [Authorize]
        public IActionResult Update([FromBody] UpdateMenuJS updateJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userId = CurrentUser.UserID;

                MenuManagementsModel checkExist = _iMenuManagementService.GetById(updateJS.ID);
                if (checkExist == null) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.Menu.NotFound, headerLanguage), data: resultJs);
                }

                MenuManagementsModel payload = new MenuManagementsModel()
                {
                    ID = updateJS.ID,
                    IsActive = updateJS.IsActive,
                    Link = updateJS.Link,
                    Title = updateJS.Title,
                    UpdatedDate = DateTime.Now,
                    UpdatedBy = userId
                };

                bool exec = _iMenuManagementService.Update(payload);
                if (!exec)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.Menu.UpdatedFailure, headerLanguage), data: resultJs);
                }
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.Menu.UpdatedSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
        /// <summary>
        /// Thay đổi trạng thái
        /// </summary>
        [HttpPatch("ChangeStatus")]
        [Authorize]
        public IActionResult ChangeStatus(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                MenuManagementsModel checkExist = _iMenuManagementService.GetById(id);
                if (checkExist == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.Menu.NotFound, headerLanguage), data: resultJs);
                }

                bool exec = _iMenuManagementService.ChangeActive(id, checkExist.IsActive, CurrentUser.UserID);
                if (!exec)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.Menu.ActiveFailure, headerLanguage), data: resultJs);
                }
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.Menu.ActiveSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex) 
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
        /// <summary>
        /// Xóa menu multiple
        /// </summary>
        [HttpPost("Delete")]
        [Authorize]
        public IActionResult Delete([FromBody] DeleteMenuJS menuJS) 
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                bool exec = _iMenuManagementService.Delete(menuJS.ids);

                if (!exec)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.Menu.DeleteFailure, headerLanguage), data: resultJs);
                }
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.Menu.DeleteSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("GetById")]
        [Authorize]
        public IActionResult GetById(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                MenuManagementsModel menu = _iMenuManagementService.GetById(id);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    menu
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch(Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}
