using AIDI.API.Controllers.CMSs;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Config;
using AIDI.Model.Databases.Districts;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using AIDI.Model.Databases.Jobs;
using System.Linq;
using AIDI.Model.Databases.Departments;
using Microsoft.AspNetCore.Http;
using AIDI.Core.Authorize;
using AIDI.Core.Services.Departments;

namespace AIDI.API.Controllers
{
    public class DepartmentController : CMSController
    {
        private ICore2Context _iCore2Context;
        private readonly IDepartmentService _iDepartmentService;

        public DepartmentController(IHttpContextAccessor accessor, ICore2Context iCore2Context, IDepartmentService iDepartmentService) : base(accessor)
        {
            _iCore2Context = iCore2Context;
            _iDepartmentService = iDepartmentService;
        }

        /// <summary>
        /// Lấy danh sách phòng ban dropdown
        /// </summary>
        [HttpGet("GetListDropdown")]
        public IActionResult GetListDropdown()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<DepartmentModel> departments = _iCore2Context.Query<DepartmentModel>("EXEC SP_GetListDepartment", new
                {

                }).ToList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    departments = departments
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
        /// Lấy danh sách phòng ban dropdown
        /// </summary>
        [Authorize]
        [HttpGet("GetListDropdownByCurrentRole")]
        public IActionResult GetListDropdownByCurrentRole()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<DepartmentModel> departments = _iCore2Context.Query<DepartmentModel>("EXEC SP_GetListDepartment_ByCurrentRole @UserID", new
                {
                    UserID = CurrentUser.UserID
                }).ToList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    departments = departments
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
        /// Lấy danh sách phòng ban
        /// </summary>
        [HttpGet("GetList")]
        public IActionResult GetList()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<DepartmentModel> departments = _iCore2Context.Query<DepartmentModel>("EXEC SP_GetListDepartment", new
                {

                }).ToList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    departments = departments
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
        /// Lấy ID department POAD
        /// </summary>
        [HttpGet("GetDepartmentIDPOAD")]
        public IActionResult GetDepartmentIDPOAD()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string departmentsID = _iDepartmentService.GetDepartmentIDPOAD();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = departmentsID;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}
