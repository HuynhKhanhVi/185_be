using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.EvaluationCriterias;
using AIDI.Define;
using AIDI.JS.EvaluationCriterias;
using AIDI.Model.Config;
using AIDI.Model.Databases.EvaluationCriterias;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace AIDI.API.Controllers.EvaluationCrierias
{
    public class EvaluationCriteriasController : CMSController
    {
        private readonly IEvaluationCriteriasService _iEvaluationCriteriasService;
        private readonly ILogActionService _iLogActionService;
        public EvaluationCriteriasController(
            IHttpContextAccessor accessor, 
            IEvaluationCriteriasService iEvaluationCriteriasService,
            ILogActionService iLogActionService
            ) : base(accessor)
        {
            _iEvaluationCriteriasService = iEvaluationCriteriasService;
            _iLogActionService = iLogActionService;
        }

        /// <summary>
        /// options tiêu chí
        /// </summary>
        [HttpGet("Options")]
        [Authorize]
        public IActionResult EvaluationCriteriasDropdown()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userID = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<EvaluationCriteriasDropdownJS> options = _iEvaluationCriteriasService.EvaluationCriteriasDropdown();

                resultJs.data = new
                {
                    options
                };

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Danh sách tiêu chí
        /// </summary>
        [HttpGet("List")]
        [Authorize(FunctionConstants.SettingCriterias, ActionConstants.View)]
        public IActionResult ListEvaluationCriterias(int sortOpt = 3)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userID = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<EvaluationCriteriasModel> list = _iEvaluationCriteriasService.ListEvaluationCriterias(sortOpt);

                resultJs.data = new
                {
                    list
                };

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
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
        [HttpPost("ChangeStatus")]
        [Authorize(FunctionConstants.SettingCriterias, ActionConstants.Edit)]
        public IActionResult ChangeStatus([FromBody] EvaluationCriteriasChangeStatusJS criteriaJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userID = CurrentUser.UserID;
                EvaluationCriteriasModel criteria = _iEvaluationCriteriasService.GetById(criteriaJS.Id);

                if (criteria == null) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.Criteria.CriteriaNotFound, headerLanguage), data: resultJs);
                }

                bool execute = _iEvaluationCriteriasService.ChangeStatus(criteriaJS.Id, criteriaJS.IsActive);

                if (!execute) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.Criteria.CriteriaFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.EvaluationCriterias, ActionConstants.Update), LogActionConstants.Content.Criterias.ChangeStatus(userID, criteriaJS.Id), DateTime.Now, HttpContext, criteriaJS.Id);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.Criteria.CriteriaChangeSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}
