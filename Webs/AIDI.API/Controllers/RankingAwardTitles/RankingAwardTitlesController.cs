using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.RankingAwardTitles;
using AIDI.Core.Services.RatingAwardTitles;
using AIDI.Define;
using AIDI.JS.RankingAwardTitles;
using AIDI.Model.Config;
using AIDI.Model.Databases.RankingAwardTitles;
using AIDI.Model.Databases.RatingAwardTitles;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace AIDI.API.Controllers.RankingAwardTitles
{
    public class RankingAwardTitlesController : CMSController
    {
        private readonly IRankingAwardTitlesService _iRankingAwardTitlesService;
        private readonly IRatingAwardTitlesService _iRatingAwardTitlesService;
        private readonly ILogActionService _iLogActionService;
        public RankingAwardTitlesController(
            IHttpContextAccessor accessor, 
            IRankingAwardTitlesService iRankingAwardTitlesService,
            ILogActionService iLogActionService,
            IRatingAwardTitlesService iRatingAwardTitlesService
        ) : base(accessor)
        {
            _iRankingAwardTitlesService = iRankingAwardTitlesService;
            _iLogActionService = iLogActionService;
            _iRatingAwardTitlesService = iRatingAwardTitlesService;
        }

        /// <summary>
        /// Tạo danh hiệu xếp hạng
        /// </summary>
        [HttpPost("Create")]
        [Authorize(FunctionConstants.SettingAwards, ActionConstants.Add)]
        public IActionResult Create([FromBody] CreateRankingAwardTitlesJS createJS) 
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userID = CurrentUser.UserID;

                bool checkExistCode = _iRankingAwardTitlesService.CheckCodeExist(createJS.Code, createJS.RankType);

                if (checkExistCode)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.CodeHasAlready, headerLanguage), data: resultJs);
                }

                bool checkExistName = _iRankingAwardTitlesService.CheckNameExist(createJS.Name, createJS.RankType);

                if (checkExistName) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.NameHasAlready, headerLanguage), data: resultJs);
                }

                string id = Guid.NewGuid().ToString();

                RankingAwardTitlesModel rankingAM = new RankingAwardTitlesModel
                {
                    ID = id,
                    Name = createJS.Name,
                    Description = createJS.Description,
                    Ribbon = createJS.Ribbon,
                    AvatarFrame = createJS.AvatarFrame,
                    Condition = createJS.Condition,
                    CreatedBy = userID,
                    Note = createJS.Note,
                    RankType = createJS.RankType,
                    IsActive = true,
                    AwardTitleCode = createJS.Code,
                };

                bool execute = _iRankingAwardTitlesService.Create(rankingAM);
                
                if (!execute) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.CreatedFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.AwardTitles, ActionConstants.Create), LogActionConstants.Content.RankingAwardTitles.Create(userID, id), DateTime.Now, HttpContext, id);

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.CreatedSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex) 
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Sửa danh hiệu xếp hạng
        /// </summary>
        [HttpPut("Update")]
        [Authorize(FunctionConstants.SettingAwards, ActionConstants.Edit)]
        public IActionResult Update([FromBody] UpdateRankingAwardTitlesJS updateJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userID = CurrentUser.UserID;
                RankingAwardTitlesModel rankingAM = _iRankingAwardTitlesService.GetById(updateJS.ID);
                if (rankingAM == null) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.RankingAwardTitlesNotFound, headerLanguage), data: resultJs);
                }

                bool checkExistCode = _iRankingAwardTitlesService.CheckCodeExistOnUpdate(updateJS.Code, updateJS.ID, updateJS.RankType);
                if (checkExistCode)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.CodeHasAlready, headerLanguage), data: resultJs);
                }
                bool checkExistName = _iRankingAwardTitlesService.CheckNameExistOnUpdate(updateJS.Name, updateJS.ID, updateJS.RankType);
                if (checkExistName) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.NameHasAlready, headerLanguage), data: resultJs);
                }
                if (rankingAM.CreatedBy != userID)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.UserNotRole, headerLanguage), data: resultJs);
                }
                // Nếu chưa có bảng xếp hạng nào dùng thì cho đổi phân loại ngược lại thì không
                List<RatingAwardTitlesModel> checkExists = _iRatingAwardTitlesService.CheckExistByRankingId(updateJS.ID);
                if (checkExists.Count > 0)
                {
                    if (rankingAM.RankType != updateJS.RankType)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.UpdatedFailure, headerLanguage), data: resultJs);
                    }
                }

                RankingAwardTitlesModel payload = new RankingAwardTitlesModel 
                {
                    ID = updateJS.ID,
                    Name = updateJS.Name,
                    Ribbon = updateJS.Ribbon,
                    AvatarFrame = updateJS.AvatarFrame,
                    Condition = updateJS.Condition,
                    Note = updateJS.Note,
                    RankType = updateJS.RankType,
                    ModifiedBy = userID,
                    ModifiedDate = DateTime.Now,
                    Description = updateJS.Description,
                    AwardTitleCode = updateJS.Code,
                };

                bool execute = _iRankingAwardTitlesService.Update(payload);

                if (!execute) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.UpdatedFailure, headerLanguage), data: resultJs);
                }
                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.AwardTitles, ActionConstants.Update), LogActionConstants.Content.RankingAwardTitles.Update(userID, updateJS.ID), DateTime.Now, HttpContext, updateJS.ID);
                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.UpdatedSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Chi tiết danh hiệu
        /// </summary>
        [HttpGet("Detail")]
        [Authorize(FunctionConstants.SettingAwards, ActionConstants.View)]
        public IActionResult Detail(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                RankingAwardTitlesModel rankAM = _iRankingAwardTitlesService.GetById(id);

                resultJs.data = new
                {
                    rankAM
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
        /// Danh sách danh hiệu
        /// </summary>
        [HttpGet("GetList")]
        [Authorize(FunctionConstants.SettingAwards, ActionConstants.View)]
        public IActionResult GetList(int page = 1, int pageSize = PageSizeConstants.RANKINGAWARDTITLES, string searchName = "", int RankType = 0, int SortOpt = 3)
        {
            try
            {
                page = page > 1 ? page : 1;
                pageSize = pageSize > 1 ? pageSize : PageSizeConstants.RANKINGAWARDTITLES;

                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Tuple<List<RankingAwardTitlesModel>, int> data = _iRankingAwardTitlesService.GetAll(page, pageSize, searchName, RankType, SortOpt);

                List<RankingAwardTitlesModel> rankingATs = data.Item1;
                int total = data.Item2;
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    rankingATs,
                    total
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
        /// Danh sách danh hiệu không xóa
        /// </summary>
        [HttpGet("GetListNotDelete")]
        [Authorize(FunctionConstants.SettingAwards, ActionConstants.View)]
        public IActionResult GetListNotDelete(int page = 1, int pageSize = PageSizeConstants.RANKINGAWARDTITLES, string searchName = "", int RankType = 0)
        {
            try
            {
                page = page > 1 ? page : 1;
                pageSize = pageSize > 1 ? pageSize : PageSizeConstants.RANKINGAWARDTITLES;

                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Tuple<List<RankingAwardTitlesModel>, int> data = _iRankingAwardTitlesService.GetAllFrame(page, pageSize, searchName, RankType);

                List<RankingAwardTitlesModel> rankingATs = data.Item1;
                int total = data.Item2;
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    rankingATs,
                    total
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
        /// Xóa danh hiệu
        /// </summary>
        [HttpDelete("Delete")]
        [Authorize(FunctionConstants.SettingAwards, ActionConstants.Delete)]
        public IActionResult Delete(string id) 
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userID = CurrentUser.UserID;
                RankingAwardTitlesModel rankingAM = _iRankingAwardTitlesService.GetById(id);
                if (rankingAM == null) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.RankingAwardTitlesNotFound, headerLanguage), data: resultJs);
                }

                if (userID != rankingAM.CreatedBy) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.UserNotRole, headerLanguage), data: resultJs);
                }

                // validate check rule Rankings used
                List<RatingAwardTitlesModel> listCheck = _iRatingAwardTitlesService.CheckExistByRankingId(id);
                if (listCheck.Count > 0)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.CannotDelete, headerLanguage), data: resultJs);
                }

                bool execute = _iRankingAwardTitlesService.Delete(id);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.DeletedFailure, headerLanguage), data: resultJs);
                }
                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.AwardTitles, ActionConstants.Delete), LogActionConstants.Content.RankingAwardTitles.Delete(userID, id), DateTime.Now, HttpContext, id);
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.DeletedSuccessfully, headerLanguage), data: resultJs);
            }
            catch(Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Thay đổi trạng thái danh hiệu
        /// </summary>
        [HttpPatch("ChangeStatus")]
        [Authorize(FunctionConstants.SettingAwards, ActionConstants.Edit)]
        public IActionResult ChangeStatus(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userID = CurrentUser.UserID;

                RankingAwardTitlesModel rankingAM = _iRankingAwardTitlesService.GetById(id);
                if (rankingAM == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.RankingAwardTitlesNotFound, headerLanguage), data: resultJs);
                }

                if (rankingAM.CreatedBy != userID)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.UserNotRole, headerLanguage), data: resultJs);
                }

                bool execute = _iRankingAwardTitlesService.ChangeStatus(id, userID);
                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.ChangeFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.AwardTitles, ActionConstants.Update), LogActionConstants.Content.RankingAwardTitles.ChangeStatus(userID, id), DateTime.Now, HttpContext, id);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardTitles.ChangeSuccessfully, headerLanguage), data: resultJs);
            }
            catch(Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}