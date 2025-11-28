using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Departments;
using AIDI.Core.Services.EvaluationCriterias;
using AIDI.Core.Services.Notifications;
using AIDI.Core.Services.RankingAwardTitles;
using AIDI.Core.Services.RatingAwardTitleCriterias;
using AIDI.Core.Services.RatingAwardTitles;
using AIDI.Core.Services.RatingDeptFromPersonalRules;
using AIDI.Core.Services.RatingJobs;
using AIDI.Core.Services.RatingParticipants;
using AIDI.Core.Services.RatingParticipantsExclude;
using AIDI.Core.Services.RatingResults;
using AIDI.Core.Services.Ratings;
using AIDI.Core.Services.UserConcurrentlies;
using AIDI.Core.SignalR;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Notifications;
using AIDI.JS.RankingAwardTitles;
using AIDI.JS.Ratings;
using AIDI.Model.Config;
using AIDI.Model.Databases.CalendarJoins;
using AIDI.Model.Databases.Departments;
using AIDI.Model.Databases.RankingAwardTitles;
using AIDI.Model.Databases.RatingAwardTitleCriterias;
using AIDI.Model.Databases.RatingAwardTitles;
using AIDI.Model.Databases.RatingDeptFromPersonalRules;
using AIDI.Model.Databases.RatingParticipants;
using AIDI.Model.Databases.Ratings;
using AIDI.Model.Databases.UserConcurrentlies;
using AIDI.Model.Databases.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace AIDI.API.Controllers.Ratings
{
    public class RatingsController : CMSController
    {
        private readonly IRatingsService _iRatingsService;
        private readonly IRatingAwardTitlesService _iRatingAwardTitlesService;
        private readonly IRatingAwardTitleCriteriasService _iRatingAwardTitleCriteriasService;
        private readonly IRankingAwardTitlesService _iRankingAwardTitlesService;
        private readonly IEvaluationCriteriasService _iEvaluationCriteriasService;
        private readonly IRatingDeptFromPersonalRulesService _iRatingDeptFromPersonalRulesService;
        private readonly IUserConcurrentlyService _iUserConcurrentlyService;
        private readonly IDepartmentService _iDepartmentService;
        private readonly IRatingParticipantsService _iRatingParticipantsService;
        private readonly ILogActionService _iLogActionService;
        private readonly ICore2Context _iCore2Context;
        private readonly IRatingResultService _iRatingResultService;
        private readonly IRatingJobsService _iRatingJobsService;
        private readonly IRatingParticipantsExcludeService _iRatingParticipantsExcludeService;
        private readonly ISignalRHelperService _iSignalRHelperService;
        private readonly INotificationService _iNotificationService;

        public RatingsController(
            IHttpContextAccessor accessor,
            IRatingsService iRatingsService,
            ICore2Context iCore2Context,
            IRatingAwardTitlesService iRatingAwardTitlesService,
            IRankingAwardTitlesService iRankingAwardTitlesService,
            IEvaluationCriteriasService iEvaluationCriteriasService,
            IRatingAwardTitleCriteriasService iRatingAwardTitleCriteriasService,
            IRatingDeptFromPersonalRulesService iRatingDeptFromPersonalRulesService,
            IUserConcurrentlyService iUserConcurrentlyService,
            IDepartmentService iDepartmentService,
            IRatingParticipantsService iRatingParticipantsService,
            ILogActionService iLogActionService,
            IRatingResultService iRatingResultService,
            IRatingJobsService iRatingJobsService,
            IRatingParticipantsExcludeService iRatingParticipantsExcludeService,
            ISignalRHelperService iSignalRHelperService,
            INotificationService iNotificationService
        ) : base(accessor)
        {
            _iRatingsService = iRatingsService;
            _iCore2Context = iCore2Context;
            _iRatingAwardTitlesService = iRatingAwardTitlesService;
            _iRankingAwardTitlesService = iRankingAwardTitlesService;
            _iEvaluationCriteriasService = iEvaluationCriteriasService;
            _iRatingAwardTitleCriteriasService = iRatingAwardTitleCriteriasService;
            _iRatingDeptFromPersonalRulesService = iRatingDeptFromPersonalRulesService;
            _iUserConcurrentlyService = iUserConcurrentlyService;
            _iDepartmentService = iDepartmentService;
            _iRatingParticipantsService = iRatingParticipantsService;
            _iLogActionService = iLogActionService;
            _iRatingResultService = iRatingResultService;
            _iRatingJobsService = iRatingJobsService;
            _iRatingParticipantsExcludeService = iRatingParticipantsExcludeService;
            _iSignalRHelperService = iSignalRHelperService;
            _iNotificationService = iNotificationService;
        }

        /// <summary>
        /// Tạo bảng xếp hạng
        /// </summary>
        [HttpPost("Create")]
        [Authorize(FunctionConstants.SettingRankings, ActionConstants.Add)]
        public async Task<IActionResult> Create([FromBody] CreateRatingJS createJs)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string lang = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userId = CurrentUser.UserID;

                var validateResult = ValidateCreateRequest(createJs, lang);
                if (validateResult != null) return validateResult;

                // Build payload
                var payload = new RatingModel
                {
                    ID = Guid.NewGuid().ToString(),
                    Title = createJs.Title,
                    Description = createJs.Description,
                    Primary = createJs.Primary,
                    IsActive = true,
                    ApplyYear = createJs.FromTime.Year,
                    FromTime = createJs.FromTime,
                    ToTime = createJs.ToTime,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    Code = createJs.Code,
                };

                // Save transaction
                bool success = SaveRatingTransaction(createJs, payload, userId, lang, out string failMessage);
                if (!success)
                {
                    return ResponseServerExtension.Failure(this, message: failMessage, data: resultJs);
                }
                // run job
                _iRatingJobsService.NotiRankingDeadlineWarningTime(payload.ID, payload.ToTime);
                _iRatingJobsService.ScheduleDailyCalculation(payload.ID, payload.ToTime);

                if (payload.Primary)
                {
                    _iRatingJobsService.TurnOffFrameBySetting(payload.ID, payload.ToTime);
                }

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.Rating, ActionConstants.Create), LogActionConstants.Content.Rating.Create(userId, payload.ID), DateTime.Now, HttpContext, payload.ID);

                resultJs.data = null;
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                // add thong bao
                return ResponseServerExtension.Success(this,
                    message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.CreateSuccessfully, lang),
                    data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Cập nhật bảng xếp hạng
        /// </summary>
        [HttpPut("Update")]
        [Authorize(FunctionConstants.SettingRankings, ActionConstants.Edit)]
        public async Task<IActionResult> Update([FromBody] UpdateRatingJS updateRatingJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userID = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                #region validate
                RatingModel rating = _iRatingsService.GetRating(updateRatingJS.ID);
                if (rating == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.RateNotFound, headerLanguage), data: resultJs);
                }

                if (rating.IsClosed)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.Closed, headerLanguage), data: resultJs);
                }

                if (rating.CreatedBy != userID)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.UserNotRole, headerLanguage), data: resultJs);
                }

                if (rating.IsActive)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.CannotUpdate, headerLanguage), data: resultJs);
                }

                // check exist name and code
                bool checkName = _iRatingsService.CheckExistNameOnUpdate(updateRatingJS.ID, updateRatingJS.Title);
                if (checkName)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.HasNameExist, headerLanguage), data: resultJs);
                }

                bool checkCode = _iRatingsService.CheckExistCodeOnUpdate(updateRatingJS.ID, updateRatingJS.Code);
                if (checkCode)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.HasCodeExist, headerLanguage), data: resultJs);
                }

                // Check fromTime & toTime
                int currentYear = DateTime.Now.Year;
                if (updateRatingJS.FromTime.Year != currentYear)
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.FromTimeNotCurrent, headerLanguage), data: resultJs);

                if (updateRatingJS.ToTime.Year < currentYear)
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.ToTimeNotLargeCurrent, headerLanguage), data: resultJs);

                if (updateRatingJS.FromTime > updateRatingJS.ToTime)
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.ToTimeMoreThanFromTime, headerLanguage), data: resultJs);
                // Check primary
                if (updateRatingJS.Primary && _iRatingsService.CheckExistPrimaryOnUpdate(updateRatingJS.ID, updateRatingJS.FromTime.Year))
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.HasPrimaryExist, headerLanguage), data: resultJs);

                if (CountYearsInclusive(updateRatingJS.FromTime, updateRatingJS.ToTime) > 1 && updateRatingJS.Primary)
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.CannotPrimary, headerLanguage), data: resultJs);

                // Check award cá nhân
                if (updateRatingJS.AwardPersonalIds == null || !updateRatingJS.AwardPersonalIds.Any())
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardEmptyPersonal, headerLanguage), data: resultJs);

                foreach (var c in updateRatingJS.AwardPersonalCriterias ?? new List<AwardCriteriaPersonal>())
                {
                    if (updateRatingJS.AwardPersonalIds.Contains(c.AwardId) && string.IsNullOrWhiteSpace(c.CriteriaId))
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardCriteriaEmpty, headerLanguage), data: resultJs);
                }

                // Check award phòng ban
                if (updateRatingJS.AwardDepartmentIds == null || !updateRatingJS.AwardDepartmentIds.Any())
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardEmptyDepartment, headerLanguage), data: resultJs);

                foreach (var a in updateRatingJS.AwardDepartmentCrietiras ?? new List<AwardCriteriaDepartment>())
                {
                    if (updateRatingJS.AwardDepartmentIds.Contains(a.AwardId) && string.IsNullOrWhiteSpace(a.AwardPersonalId))
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.AwardCriteriaEmpty, headerLanguage), data: resultJs);
                }

                // Check tồn tại trong hệ thống
                if (_iRankingAwardTitlesService.CheckAward(updateRatingJS.AwardPersonalIds).Count != updateRatingJS.AwardPersonalIds.Count ||
                    _iRankingAwardTitlesService.CheckAward(updateRatingJS.AwardDepartmentIds).Count != updateRatingJS.AwardDepartmentIds.Count)
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.NotFoundAward, headerLanguage), data: resultJs);

                // Lấy danh sách CriteriaId hợp lệ từ DB
                var validCriteriaIds = _iEvaluationCriteriasService
                    .CheckCriteria(updateRatingJS.AwardPersonalCriterias.Select(x => x.CriteriaId).ToList())
                    .Select(c => c.ID)
                    .ToList();

                // Kiểm tra tất cả criteriaId trong request có nằm trong danh sách hợp lệ không
                var isAllValid = updateRatingJS.AwardPersonalCriterias
                    .All(x => validCriteriaIds.Contains(x.CriteriaId));

                if (!isAllValid)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.CriteriaNotFoundAward, headerLanguage), data: resultJs);
                }
                #endregion

                RatingModel payload = new RatingModel()
                {
                    Title = updateRatingJS.Title,
                    Description = updateRatingJS.Description,
                    Primary = updateRatingJS.Primary,
                    ApplyYear = updateRatingJS.FromTime.Year,
                    FromTime = updateRatingJS.FromTime,
                    ToTime = updateRatingJS.ToTime,
                    ModifiedBy = userID,
                    Code = updateRatingJS.Code,
                };

                var currentPersonalAwards = _iRatingAwardTitlesService.GetRatingById(updateRatingJS.ID, "Personal");
                var currentDeptAwards = _iRatingAwardTitlesService.GetRatingById(updateRatingJS.ID, "Department");
                var allAwardCriterias = _iRatingAwardTitleCriteriasService.GetByRatingId(updateRatingJS.ID, "Personal");
                var allDeptRules = _iRatingDeptFromPersonalRulesService.GetAllByRatingId(updateRatingJS.ID);
                var currentParticipants = _iRatingParticipantsService.GetByRatingId(updateRatingJS.ID);
                var depts = _iDepartmentService.GetListDepartments();
                var users = _iUserConcurrentlyService.GetByDepartmentsNotDelete(depts.Select(d => d.ID).ToList());

                #region Save transaction
                string failMessage;
                bool success = UpdateRatingTransaction(
                                updateRatingJS,
                                payload,
                                userID,
                                headerLanguage,
                                currentPersonalAwards,
                                currentDeptAwards,
                                allAwardCriterias,
                                allDeptRules,
                                currentParticipants,
                                depts,
                                users,
                                out failMessage
                            );

                if (!success)
                    return ResponseServerExtension.Failure(this, message: failMessage, data: resultJs);
                #endregion
                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.Rating, ActionConstants.Update), LogActionConstants.Content.Rating.Update(userID, updateRatingJS.ID), DateTime.Now, HttpContext, updateRatingJS.ID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = null;
                return ResponseServerExtension.Success(this,
                    message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.UpdateSuccessfully, headerLanguage),
                    data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Chi tiết bảng xếp hạng
        /// </summary>
        [HttpGet("Detail")]
        [Authorize(FunctionConstants.SettingRankings, ActionConstants.View)]
        public IActionResult Detail(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                RatingModel rating = _iRatingsService.GetRating(id);
                if (rating == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.RateNotFound, headerLanguage), data: resultJs);
                }

                // Lấy danh hiệu cá nhân
                List<RankingAwardTitlesModel> ratingTitlesP = _iRatingAwardTitlesService.GetForRatingDetailById(id, "Personal");
                // Lấy danh hiệu phòng ban
                List<RankingAwardTitlesModel> ratingTitlesD = _iRatingAwardTitlesService.GetForRatingDetailById(id, "Department");
                // Lấy tiêu chí của danh hiệu cá nhân
                List<AwardCriteriaPersonal> awardCriteriaPersonals = _iRatingAwardTitleCriteriasService.GetAwardCriteriaPersonals(id);
                // Lấy tiêu chí của danh hiệu phòng ban
                List<AwardCriteriaDepartment> awardCriteriaDepartments = _iRatingDeptFromPersonalRulesService.GetById(id);
                // Lấy user bị loại trừ
                List<UserModel> userExcludes = _iRatingParticipantsExcludeService.GetRatingParticipantExclude(id);

                resultJs.data = new
                {
                    name = rating.Title,
                    code = rating.Code,
                    primary = rating.Primary ? 1 : 2,
                    selectItemsPersonal = ratingTitlesP,
                    selectItemsDept = ratingTitlesD,
                    awardPersonalCriterias = awardCriteriaPersonals,
                    awardPersonalCriteriasDept = awardCriteriaDepartments,
                    fromTime = rating.FromTime,
                    toTime = rating.ToTime,
                    userExcludes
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
        /// Danh sách bảng xếp hạng
        /// </summary>
        [HttpPost("List")]
        [Authorize(FunctionConstants.SettingRankings, ActionConstants.View)]
        public IActionResult List([FromBody] RatingFilterJS payload)
        {
            try
            {
                payload.page = payload.page > 1 ? payload.page : 1;
                payload.pageSize = payload.pageSize > 1 ? payload.pageSize : PageSizeConstants.RATING;

                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Tuple<List<RatingModel>, int> data = _iRatingsService.GetAll(payload.page, payload.pageSize, payload.searchName, payload.fromDate, payload.toDate, payload.primaryOpt, payload.isActiveOpt, payload.sortOption);

                List<RatingModel> ratingLists = data.Item1;
                int total = data.Item2;

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    ratingLists,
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
        /// Danh sách bảng xếp hạng cho cá nhân xem
        /// </summary>
        [HttpPost("ListForUser")]
        [Authorize(FunctionConstants.Rating, ActionConstants.View)]
        public IActionResult ListForUser(
           [FromBody] RatingFilterJS payload
        )
        {
            try
            {
                payload.page = payload.page > 1 ? payload.page : 1;
                payload.pageSize = payload.pageSize > 1 ? payload.pageSize : PageSizeConstants.RATING;
                string userID = CurrentUser.UserID;
                int isDirector = _iCore2Context.Query<int>($@"
                    select 1 from UserConcurrentlies UC
                    left join Roles R on R.ID = UC.RoleID 
                    where Uc.UserID = @UserID and R.IsDirector = 1
                ", new
                {
                    UserID = userID,
                }).FirstOrDefault();
                string currentUserId = userID;
                if (isDirector == 1)
                {
                    currentUserId = "";
                }
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Tuple<List<RatingModel>, int> data = _iRatingsService.GetAllForUser(payload.page, payload.pageSize, payload.searchName, payload.sortOption, payload.fromDate, payload.toDate, payload.primaryOpt, currentUserId);

                List<RatingModel> ratingLists = data.Item1;
                int total = data.Item2;

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    ratingLists,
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
        /// Thay đổi trạng thái
        /// </summary>
        [HttpPatch("ChangeStatus")]
        [Authorize(FunctionConstants.SettingRankings, ActionConstants.Edit)]
        public IActionResult ChangeStatus(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userID = CurrentUser.UserID;

                RatingModel rating = _iRatingsService.GetRating(id);
                if (rating == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.RateNotFound, headerLanguage), data: resultJs);
                }

                if (rating.CreatedBy != userID)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.UserNotRole, headerLanguage), data: resultJs);
                }

                //int currentYear = DateTime.Now.Year;

                //if ((rating.ApplyYear == currentYear && rating.Primary) && !rating.IsClosed)
                //{
                //    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.CannotChangeStatus, headerLanguage), data: resultJs);
                //}

                bool active = !rating.IsActive;

                bool execute = _iRatingsService.ChangeStatus(id, userID, active);
                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.ChangeFailure, headerLanguage), data: resultJs);
                }

                if (!active)
                {
                    _iRatingJobsService.Cancel(id, (int)RatingJobsConstant.Type.ScheduleEveryDay);
                    _iRatingJobsService.Cancel(id, (int)RatingJobsConstant.Type.SendRankingDeadlineWarning);
                    if (rating.Primary) 
                    {
                       if (!rating.IsClosed) _iRatingJobsService.Cancel(id, (int)RatingJobsConstant.Type.DisableFrame);
                    }
                }
                else
                {
                    if (!rating.IsClosed)
                    {
                        _iRatingJobsService.ScheduleDailyCalculation(id, rating.ToTime);
                        _iRatingJobsService.NotiRankingDeadlineWarningTime(id, rating.ToTime);
                        if (rating.Primary)
                        {
                            _iRatingJobsService.TurnOffFrameBySetting(id, rating.ToTime);
                        }
                    }
                }

                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.Rating, ActionConstants.Update), LogActionConstants.Content.Rating.ChangeStatus(userID, id), DateTime.Now, HttpContext, id);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.ChangeSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Xóa bảng xếp hạng
        /// </summary>
        [HttpDelete("Delete")]
        [Authorize(FunctionConstants.SettingRankings, ActionConstants.Delete)]
        public IActionResult Delete(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userID = CurrentUser.UserID;
                RatingModel rating = _iRatingsService.GetRating(id);
                if (rating == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.RateNotFound, headerLanguage), data: resultJs);
                }

                if (userID != rating.CreatedBy)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.UserNotRole, headerLanguage), data: resultJs);
                }

                if (rating.IsClosed)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.Closed, headerLanguage), data: resultJs);
                }

                if (rating.IsActive)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.CannotDelete, headerLanguage), data: resultJs);
                }

                bool execute = _iRatingsService.Delete(id);
                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.DeleteFailure, headerLanguage), data: resultJs);
                }

                _iRatingJobsService.Cancel(id, (int)RatingJobsConstant.Type.ScheduleEveryDay);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.DeleteSuccessfully, headerLanguage), data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Xem toàn bộ bảng xếp hạng cá nhân
        /// </summary>
        [HttpGet("ViewAllPersonal")]
        [Authorize(FunctionConstants.Rating, ActionConstants.View)]
        public IActionResult ViewAllPersonal(
            int page = 1,
            int pageSize = PageSizeConstants.RATING,
            string ratingId = "",
            string name = "",
            string awardTitleId = "",
            string roleId = "",
            string departmentId = ""
        )
        {
            try
            {
                page = page > 1 ? page : 1;
                pageSize = pageSize > 1 ? pageSize : PageSizeConstants.RATING;

                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Tuple<List<RatingViewPersonalJS>, int> data = _iRatingResultService.GetAllPersonal(page, pageSize, ratingId, name, awardTitleId, roleId, departmentId);

                List<RatingViewPersonalJS> ratingResult = data.Item1;
                int total = data.Item2;
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    ratingResult,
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
        /// Xem toàn bộ bảng xếp hạng phòng ban
        /// </summary>
        [HttpGet("ViewAllDepartment")]
        [Authorize(FunctionConstants.Rating, ActionConstants.View)]
        public IActionResult ViewAllDepartment(
           int page = 1,
           int pageSize = PageSizeConstants.RATING,
           string ratingId = "",
           string awardTitleId = "",
           string departmentId = ""
        )
        {
            try
            {
                page = page > 1 ? page : 1;
                pageSize = pageSize > 1 ? pageSize : PageSizeConstants.RATING;

                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Tuple<List<RatingViewDepartmentJS>, int> data = _iRatingResultService.GetAllDepartment(page, pageSize, ratingId, awardTitleId, departmentId);

                List<RatingViewDepartmentJS> ratingResult = data.Item1;
                int total = data.Item2;
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    ratingResult,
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
        /// Chi tiết cá nhân
        /// </summary>
        [HttpGet("DetailPersonal")]
        [Authorize(FunctionConstants.Rating, ActionConstants.View)]
        public IActionResult DetailPersonal(string ratingId, string userId, string awardId, string departmentId)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<RatingDetailViewPersonalJS> ratingPersonal = _iRatingResultService.DetailPersonalByUserId(ratingId, userId, awardId, departmentId);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    ratingPersonal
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
        /// Chi tiết phòng ban
        /// </summary>
        [HttpGet("DetailDepartment")]
        [Authorize(FunctionConstants.Rating, ActionConstants.View)]
        public IActionResult DetailDepartment(string ratingId, string departmentId, string awardId)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<RatingDetailViewDepartmentJS> ratingDepartment = _iRatingResultService.DetailDepartmentByDepartmentId(ratingId, departmentId, awardId);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    ratingDepartment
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
        /// Lấy danh hiệu bởi id bảng xếp hạng
        /// </summary>
        [HttpGet("AwardByRatingId")]
        [Authorize(FunctionConstants.Rating, ActionConstants.View)]
        public IActionResult GetAwardsByRatingId(string ratingId, string targetType)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<RankingAwardTitlesModel> ratingAward = _iRatingAwardTitlesService.GetById(ratingId, targetType);
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    ratingAward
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
        /// Lấy khung danh hiệu
        /// </summary>
        [HttpGet("GetAvatarFrame")]
        public IActionResult GetAvatarFrame(string userId)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                AvatarFrameJS avatarFrame = _iRatingsService.getAvatarFrame(userId);
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    avatarFrame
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
        /// Chốt bảng xếp hạng
        /// </summary>
        [HttpPatch("Final")]
        [Authorize(FunctionConstants.SettingRankings, ActionConstants.Edit)]
        public IActionResult Final(string ratingId)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userID = CurrentUser.UserID;
                RatingModel rating = _iRatingsService.GetRating(ratingId);
                if (rating == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.RateNotFound, headerLanguage), data: resultJs);
                }

                if (rating.CreatedBy != userID)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.UserNotRole, headerLanguage), data: resultJs);
                }
                bool execute = _iRatingJobsService.Final(ratingId, rating.Primary);
                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.FinalFailure, headerLanguage), data: resultJs);
                }

                // khởi tạo job tắt dựa vào thời điểm chốt time
                if (rating.Primary)
                {
                    _iRatingJobsService.TurnOffFrameBySetting(ratingId, DateTime.Now);
                }

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.FinalSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Xem toàn bộ danh hiệu của nhân viên
        /// </summary>
        [HttpGet("ViewAwardByUserId")]
        [Authorize(FunctionConstants.Awards, ActionConstants.View)]
        public IActionResult ViewAwardByUserId(
           int page = 1,
           int pageSize = PageSizeConstants.RANKINGAWARDTITLES,
           string type = "",
           int sortOption = 3
        )
        {
            try
            {
                page = page > 1 ? page : 1;
                pageSize = pageSize > 1 ? pageSize : PageSizeConstants.RATING;
                string userId = CurrentUser.UserID;
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Tuple<List<ViewRankingAwardTitlesJS>, int> data = _iRatingResultService.GetAllAwardByUserId(page, pageSize, userId, sortOption, type);

                List<ViewRankingAwardTitlesJS> awards = data.Item1;
                int total = data.Item2;
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    awards,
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

        [HttpPost("TurnAvatarFrame")]
        [Authorize(FunctionConstants.Awards, ActionConstants.Edit)]
        public async Task<IActionResult> TurnAvatarFrame([FromBody] TurnAvatarJS updatejs)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userID = CurrentUser.UserID;

                RatingModel rating = _iRatingsService.GetRating(updatejs.ratingId);
                if (rating == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.RateNotFound, headerLanguage), data: resultJs);
                }

                int currentYear = DateTime.Now.Year;

                if (!rating.IsFrameVisible)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.ExpriedIsFrameVisible, headerLanguage), data: resultJs);
                }

                if (rating.ApplyYear != currentYear)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.NotCurrentYear, headerLanguage), data: resultJs);
                }

                if (!rating.IsClosed)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.NotClosed, headerLanguage), data: resultJs);
                }

                if (!rating.Primary)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.NotPrimary, headerLanguage), data: resultJs);
                }

                int execute = _iRatingsService.ChangeStatusFrameByUser(userID, updatejs.ratingId, updatejs.awardTitleId, updatejs.targetType, updatejs.isFrameVisible);
                if (execute <= 0)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.ChangeFrameFailure, headerLanguage), data: resultJs);
                }

                await _iSignalRHelperService.SendNotificationForLoadAvatar(CurrentUser.UserID, "LOAD AVATAR");

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.ChangeFrameSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("ViewDetailRatingByAward")]
        public IActionResult ViewDetailRatingByAward(
           int page = 1, int pageSize = PageSizeConstants.RATING, string awardTitleId = "", string targetType = "", bool isAdmin = false
        )
        {
            try
            {
                page = page > 1 ? page : 1;
                pageSize = pageSize > 1 ? pageSize : PageSizeConstants.RATING;

                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userID = isAdmin ? null : CurrentUser.UserID;

                RankingAwardTitlesModel awardInfo = _iRankingAwardTitlesService.GetDetailAwardById(awardTitleId);

                Tuple<List<RatingViewDetailByAward>, int> data = _iRatingsService.GetDetailRatingByAward(page, pageSize, userID, awardTitleId, targetType);

                List<RatingViewDetailByAward> ratingResult = data.Item1;
                int total = data.Item2;
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    awardInfo,
                    ratingResult,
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

        #region Validation
        private IActionResult? ValidateCreateRequest(CreateRatingJS createJs, string lang)
        {
            // Check trùng tên
            if (_iRatingsService.CheckExistName(createJs.Title))
                return Failure(LanguageConstants.KeyFiles.Rate.HasNameExist, lang);

            // Check trùng code
            if (_iRatingsService.CheckExistCode(createJs.Code))
                return Failure(LanguageConstants.KeyFiles.Rate.CodeExist, lang);

            // Check fromTime & toTime
            int currentYear = DateTime.Now.Year;
            if (createJs.FromTime.Year != currentYear)
                return Failure(LanguageConstants.KeyFiles.Rate.FromTimeNotCurrent, lang);

            if (createJs.ToTime.Year < currentYear)
                return Failure(LanguageConstants.KeyFiles.Rate.ToTimeNotLargeCurrent, lang);

            if (createJs.FromTime > createJs.ToTime)
                return Failure(LanguageConstants.KeyFiles.Rate.ToTimeMoreThanFromTime, lang);

            // Check primary
            if (createJs.Primary && _iRatingsService.CheckExistPrimary(createJs.FromTime.Year))
                return Failure(LanguageConstants.KeyFiles.Rate.HasPrimaryExist, lang);

            if (CountYearsInclusive(createJs.FromTime, createJs.ToTime) > 1 && createJs.Primary)
                return Failure(LanguageConstants.KeyFiles.Rate.CannotPrimary, lang);

            // Check award cá nhân
            if (createJs.AwardPersonalIds == null || !createJs.AwardPersonalIds.Any())
                return Failure(LanguageConstants.KeyFiles.Rate.AwardEmptyPersonal, lang);

            foreach (var c in createJs.AwardPersonalCriterias ?? new List<AwardCriteriaPersonal>())
            {
                if (createJs.AwardPersonalIds.Contains(c.AwardId) && string.IsNullOrWhiteSpace(c.CriteriaId))
                    return Failure(LanguageConstants.KeyFiles.Rate.AwardCriteriaEmpty, lang);
            }

            // Check award phòng ban
            if (createJs.AwardDepartmentIds == null || !createJs.AwardDepartmentIds.Any())
                return Failure(LanguageConstants.KeyFiles.Rate.AwardEmptyDepartment, lang);

            foreach (var a in createJs.AwardDepartmentCrietiras ?? new List<AwardCriteriaDepartment>())
            {
                if (createJs.AwardDepartmentIds.Contains(a.AwardId) && string.IsNullOrWhiteSpace(a.AwardPersonalId))
                    return Failure(LanguageConstants.KeyFiles.Rate.AwardCriteriaEmpty, lang);
            }

            // Check tồn tại trong hệ thống
            if (_iRankingAwardTitlesService.CheckAward(createJs.AwardPersonalIds).Count != createJs.AwardPersonalIds.Count ||
                _iRankingAwardTitlesService.CheckAward(createJs.AwardDepartmentIds).Count != createJs.AwardDepartmentIds.Count)
                return Failure(LanguageConstants.KeyFiles.Rate.NotFoundAward, lang);

            // Lấy danh sách CriteriaId hợp lệ từ DB
            var validCriteriaIds = _iEvaluationCriteriasService
                .CheckCriteria(createJs.AwardPersonalCriterias.Select(x => x.CriteriaId).ToList())
                .Select(c => c.ID)
                .ToList();

            // Kiểm tra tất cả criteriaId trong request có nằm trong danh sách hợp lệ không
            var isAllValid = createJs.AwardPersonalCriterias
                .All(x => validCriteriaIds.Contains(x.CriteriaId));

            if (!isAllValid)
            {
                return Failure(LanguageConstants.KeyFiles.Rate.CriteriaNotFoundAward, lang);
            }
            return null;
        }

        private IActionResult Failure(string key, string lang)
        {
            return ResponseServerExtension.Failure(this,
                message: LanguageService.TranslateFile(key, lang),
                data: new ResultJs());
        }
        #endregion

        #region Transaction Save
        private bool SaveRatingTransaction(CreateRatingJS createJs, RatingModel payload, string userId, string lang, out string failMessage)
        {
            failMessage = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.CreateFailure, lang);
            string ratingId = null;

            // Transaction chỉ lưu dữ liệu gốc
            using (var tran = _iCore2Context.BeginTransaction())
            {
                try
                {
                    ratingId = _iRatingsService.Create(payload, tran);
                    if (string.IsNullOrEmpty(ratingId))
                    {
                        tran.Rollback();
                        return false;
                    }

                    // 1. Award Titles
                    var ratingATM = BuildRatingAwardTitles(createJs, ratingId);
                    if (!_iRatingAwardTitlesService.Create(ratingATM, tran))
                    {
                        tran.Rollback();
                        return false;
                    }

                    // 2. Award Title Criterias (Personal)
                    var ratingATC = BuildRatingAwardTitleCriterias(createJs, ratingATM, userId);
                    if (!_iRatingAwardTitleCriteriasService.Create(ratingATC, tran))
                    {
                        tran.Rollback();
                        return false;
                    }

                    // 3. Department Rules
                    var ratingDeptRules = BuildRatingDeptRules(createJs, ratingATM);
                    if (!_iRatingDeptFromPersonalRulesService.Create(ratingDeptRules, tran))
                    {
                        tran.Rollback();
                        return false;
                    }

                    // 4. Participants
                    var participants = BuildRatingParticipants(ratingId, createJs.userExcludes);
                    if (!_iRatingParticipantsService.Create(participants, tran))
                    {
                        tran.Rollback();
                        return false;
                    }

                    if (createJs.userExcludes != null)
                    {
                        if (createJs.userExcludes.Any())
                        {
                            if (!_iRatingParticipantsExcludeService.Insert(ratingId, createJs.userExcludes, tran))
                            {
                                tran.Rollback();
                                return false;
                            }
                        }
                    }

                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    return false;
                }
            }


            try
            {
                bool executeSS = _iRatingsService.SnapShotRatingTaskResults(ratingId);
                bool executeCPR = executeSS && _iRatingsService.CalculatePersonalResults(ratingId);
                bool executeCDR = executeCPR && _iRatingsService.CalculateDepartmentResults(ratingId);

                if (!executeSS || !executeCPR || !executeCDR)
                {
                    failMessage = "Lưu thành công nhưng tính toán snapshot/calculate thất bại.";
                    return false;
                }

                List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                List<string> listUser = new List<string>();
                var participants = BuildRatingParticipants(ratingId, createJs.userExcludes);

                List<UserModel> directors = _iCore2Context.Query<UserModel>($@"select u.* from Users u
                        join Roles r on u.RoleID = r.ID and r.IsDirector = 1 and ISNULL(u.IsDeleted, 0) = 0").ToList();

                if (directors.Any())
                {
                    foreach (var director in directors) 
                    {
                        participants.Add(new RatingParticipantsModel
                        {
                            UserID = director.ID
                        });
                    }
                }

                foreach (RatingParticipantsModel item in participants)
                {
                    if (!notificationCreateJS.Any(x => x.To == item.UserID))
                    {
                        string notiID = Guid.NewGuid().ToString();

                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.RatingTitle, lang),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.RatingCreateContent, lang).Replace("{0}", $"{createJs.Title}"),
                            Type = (int)NotificationsConstants.Type.Rating,
                            RefID = ratingId,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = item.UserID,
                            UniqueKey = FunctionConstants.Rankings
                        };
                        notificationCreateJS.Add(objNoti);
                        NotificationCreateJS objSendNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.RatingTitle, lang),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.RatingCreateContent, lang).Replace("{0}", $"{createJs.Title}"),
                            Type = (int)NotificationsConstants.Type.Calendar,
                            RefID = ratingId,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.Rankings
                        };

                        // Gửi thông báo
                        _iSignalRHelperService.SendSingleNotification(item.UserID, objSendNoti);
                    }
                }
                _iNotificationService.CreateBatch(notificationCreateJS);

                return true;
            }
            catch (Exception ex)
            {
                LogServerService.LogError($"[SaveRatingTransaction] Snapshot/Calculate error: {ex}");
                failMessage = "Lưu thành công nhưng xảy ra lỗi khi tính toán kết quả.";
                return false;
            }
        }

        private List<RatingAwardTitlesModel> BuildRatingAwardTitles(CreateRatingJS createJs, string ratingId)
        {
            var result = new List<RatingAwardTitlesModel>();
            foreach (var at in createJs.AwardPersonalIds)
            {
                result.Add(new RatingAwardTitlesModel
                {
                    ID = Guid.NewGuid().ToString(),
                    RatingID = ratingId,
                    AwardTitleID = at,
                    TargetType = "Personal"
                });
            }
            foreach (var at in createJs.AwardDepartmentIds)
            {
                result.Add(new RatingAwardTitlesModel
                {
                    ID = Guid.NewGuid().ToString(),
                    RatingID = ratingId,
                    AwardTitleID = at,
                    TargetType = "Department"
                });
            }
            return result;
        }

        private List<RatingAwardTitleCriteriasModel> BuildRatingAwardTitleCriterias(CreateRatingJS createJs, List<RatingAwardTitlesModel> atm, string userId)
        {
            return createJs.AwardPersonalCriterias.Select(c => new RatingAwardTitleCriteriasModel
            {
                ID = Guid.NewGuid().ToString(),
                CriteriaID = c.CriteriaId,
                AwardTitleID = c.AwardId,
                Operator = c.Operator,
                TargetValue = c.TargetValue,
                CreatedBy = userId,
                RatingAwardTitleID = atm.First(x => x.AwardTitleID == c.AwardId && x.TargetType == "Personal").ID
            }).ToList();
        }

        private List<RatingDeptFromPersonalRulesModel> BuildRatingDeptRules(CreateRatingJS createJs, List<RatingAwardTitlesModel> atm)
        {
            return createJs.AwardDepartmentCrietiras.Select(c => new RatingDeptFromPersonalRulesModel
            {
                ID = Guid.NewGuid().ToString(),
                DeptAward_RAT_ID = atm.FirstOrDefault(x => x.AwardTitleID == c.AwardId && x.TargetType == "Department")?.ID,
                PersonalAward_RAT_ID = atm.FirstOrDefault(x => x.AwardTitleID == c.AwardPersonalId && x.TargetType == "Personal")?.ID,
                Operator = c.Operator,
                TargetValue = c.TargetValue
            }).ToList();
        }

        private List<RatingParticipantsModel> BuildRatingParticipants(string ratingId, List<string> usersExclude)
        {
            var result = new List<RatingParticipantsModel>();
            var depts = _iDepartmentService.GetListDepartments();
            var users = _iUserConcurrentlyService.GetByDepartmentsNotDelete(depts.Select(d => d.ID).ToList());
            var filteredUsers = users;
            // check user excludes
            if (usersExclude != null)
            {
                filteredUsers = users.Where(x => !usersExclude.Contains(x.UserID)).ToList();
            }

            if (filteredUsers != null)
            {
                result.AddRange(filteredUsers.Select(u => new RatingParticipantsModel
                {
                    ID = Guid.NewGuid().ToString(),
                    RatingID = ratingId,
                    DepartmentID = u.DepartmentID,
                    UserID = u.UserID
                }));
            }

            result.AddRange(depts.Select(d => new RatingParticipantsModel
            {
                ID = Guid.NewGuid().ToString(),
                RatingID = ratingId,
                DepartmentID = d.ID
            }));

            return result;
        }
        #endregion

        #region Transaction Update Save
        private bool UpdateRatingTransaction(UpdateRatingJS updateJs,
            RatingModel payload,
            string userId,
            string lang,
            List<RatingAwardTitlesModel> currentPersonalAwards,
            List<RatingAwardTitlesModel> currentDeptAwards,
            List<RatingAwardTitleCriteriasModel> allAwardCriterias,
            List<RatingDeptFromPersonalRulesModel> allDeptRules,
            List<RatingParticipantsModel> currentParticipants,
            List<DepartmentModel> depts,
            List<UserConcurrentlyModel> users,
            out string failMessage)
        {
            failMessage = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.UpdateFailure, lang);

            using (var tran = _iCore2Context.BeginTransaction())
            {
                try
                {
                    // 1. Update Rating info
                    bool executeRating = _iRatingsService.Update(updateJs.ID, payload, tran);
                    if (!executeRating)
                    {
                        tran.Rollback();
                        return false;
                    }

                    // 2. Sync Award Titles
                    if (!SyncAwardTitle(updateJs, currentPersonalAwards, currentDeptAwards, userId, tran))
                    {
                        tran.Rollback();
                        return false;
                    }

                    // 3. Sync Award Criterias (Personal + Department)
                    if (!SyncAwardCriterias(updateJs, userId, currentPersonalAwards, currentDeptAwards, allAwardCriterias, allDeptRules, tran))
                    {
                        tran.Rollback();
                        return false;
                    }

                    // 4. Sync Participants
                    if (!SyncParticipants(updateJs.ID, currentParticipants, depts, users, updateJs.userExcludes, tran))
                    {
                        tran.Rollback();
                        return false;
                    }

                    tran.Commit();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    LogServerService.LogError($"[UpdateRatingTransaction] Error: {ex}");
                    return false;
                }
            }

            try
            {
                bool executeSS = _iRatingsService.SnapShotRatingTaskResults(updateJs.ID);
                bool executeCPR = executeSS && _iRatingsService.CalculatePersonalResults(updateJs.ID);
                bool executeCDR = executeCPR && _iRatingsService.CalculateDepartmentResults(updateJs.ID);

                if (!executeSS || !executeCPR || !executeCDR)
                {
                    failMessage = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.UpdateFailure, lang);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                LogServerService.LogError($"[UpdateRatingTransaction] Snapshot/Calculate error: {ex}");
                failMessage = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Rate.UpdateFailure, lang);
                return false;
            }
        }

        private bool SyncAwardTitle(UpdateRatingJS request,
            List<RatingAwardTitlesModel> currentPersonal,
            List<RatingAwardTitlesModel> currentDept,
            string userId,
            IDbTransaction tran
        )
        {
            // --- Personal ---
            var toAddPersonal = request.AwardPersonalIds.Except(currentPersonal.Select(x => x.AwardTitleID)).ToList();
            var toRemovePersonal = currentPersonal.Where(x => !request.AwardPersonalIds.Contains(x.AwardTitleID)).ToList();

            foreach (var add in toAddPersonal)
            {
                var model = new RatingAwardTitlesModel
                {
                    ID = Guid.NewGuid().ToString(),
                    RatingID = request.ID,
                    AwardTitleID = add,
                    TargetType = "Personal",
                };
                if (!_iRatingAwardTitlesService.Create(new List<RatingAwardTitlesModel> { model }, tran)) return false;
                currentPersonal.Add(model);
            }

            foreach (var remove in toRemovePersonal)
            {
                if (!_iRatingAwardTitlesService.Delete(remove.ID, tran)) return false;
                _iRatingAwardTitleCriteriasService.DeleteByRatingAwardTitleId(remove.ID, tran);
                _iRatingDeptFromPersonalRulesService.DeleteByAwardId(remove.ID, tran);

                currentPersonal.Remove(remove);
            }

            // --- Department ---
            var toAddDept = request.AwardDepartmentIds.Except(currentDept.Select(x => x.AwardTitleID)).ToList();
            var toRemoveDept = currentDept.Where(x => !request.AwardDepartmentIds.Contains(x.AwardTitleID)).ToList();

            foreach (var add in toAddDept)
            {
                var model = new RatingAwardTitlesModel
                {
                    ID = Guid.NewGuid().ToString(),
                    RatingID = request.ID,
                    AwardTitleID = add,
                    TargetType = "Department",
                };
                if (!_iRatingAwardTitlesService.Create(new List<RatingAwardTitlesModel> { model }, tran)) return false;

                currentDept.Add(model);
            }

            foreach (var remove in toRemoveDept)
            {
                if (!_iRatingAwardTitlesService.Delete(remove.ID, tran)) return false;
                _iRatingDeptFromPersonalRulesService.DeleteByAwardId(remove.ID, tran);
                currentDept.Remove(remove);
            }

            return true;
        }

        private bool SyncAwardCriterias(UpdateRatingJS request, string userId,
            List<RatingAwardTitlesModel> allPersonalRats,
            List<RatingAwardTitlesModel> allDeptRats,
            List<RatingAwardTitleCriteriasModel> allAwardCriterias,
            List<RatingDeptFromPersonalRulesModel> allDeptRules,
            IDbTransaction tran)
        {
            var groupedPersonal = (request.AwardPersonalCriterias ?? new List<AwardCriteriaPersonal>())
                .GroupBy(x => x.AwardId);

            foreach (var group in groupedPersonal)
            {
                var rat = allPersonalRats.FirstOrDefault(x => x.AwardTitleID == group.Key);
                if (rat == null) continue;

                var existing = allAwardCriterias.Where(x => x.RatingAwardTitleID == rat.ID).ToList();

                // --- Pass 1: Add/Update ---
                foreach (var c in group)
                {
                    var exist = existing.FirstOrDefault(x => x.CriteriaID == c.CriteriaId);
                    if (exist == null)
                    {
                        var model = new RatingAwardTitleCriteriasModel
                        {
                            ID = Guid.NewGuid().ToString(),
                            RatingAwardTitleID = rat.ID,
                            CriteriaID = c.CriteriaId,
                            AwardTitleID = c.AwardId,
                            Operator = c.Operator,
                            TargetValue = c.TargetValue,
                            CreatedBy = userId,
                            CreatedDate = DateTime.Now
                        };
                        if (!_iRatingAwardTitleCriteriasService.Create(new List<RatingAwardTitleCriteriasModel> { model }, tran))
                            return false;

                        // Bổ sung vào list tạm để Pass 2 thấy luôn
                        allAwardCriterias.Add(model);
                    }
                    else
                    {
                        exist.Operator = c.Operator;
                        exist.TargetValue = c.TargetValue;
                        exist.ModifiedBy = userId;
                        exist.ModifiedDate = DateTime.Now;
                        if (!_iRatingAwardTitleCriteriasService.Update(exist, tran))
                            return false;
                    }
                }

                // --- Pass 2: Delete ---
                var requestCriteriaIds = group.Select(p => p.CriteriaId).ToList();
                existing = allAwardCriterias.Where(x => x.RatingAwardTitleID == rat.ID).ToList();

                foreach (var ex in existing)
                {
                    if (!requestCriteriaIds.Contains(ex.CriteriaID))
                    {
                        if (!_iRatingAwardTitleCriteriasService.Delete(ex.ID, tran)) return false;
                    }
                }
            }

            // ============================
            // --- Department ---
            // ============================

            var groupedDept = (request.AwardDepartmentCrietiras ?? new List<AwardCriteriaDepartment>())
                .GroupBy(x => x.AwardId);

            foreach (var group in groupedDept)
            {
                var deptRat = allDeptRats.FirstOrDefault(d => d.AwardTitleID == group.Key);
                if (deptRat == null) continue;

                var existing = allDeptRules.Where(x => x.DeptAward_RAT_ID == deptRat.ID).ToList();

                // --- Pass 1: Add/Update ---
                foreach (var c in group)
                {
                    var personalRat = allPersonalRats.FirstOrDefault(p => p.AwardTitleID == c.AwardPersonalId);
                    if (personalRat == null) continue;

                    var exist = existing.FirstOrDefault(x => x.PersonalAward_RAT_ID == personalRat.ID);
                    if (exist == null)
                    {
                        var model = new RatingDeptFromPersonalRulesModel
                        {
                            ID = Guid.NewGuid().ToString(),
                            DeptAward_RAT_ID = deptRat.ID,
                            PersonalAward_RAT_ID = personalRat.ID,
                            Operator = c.Operator,
                            TargetValue = c.TargetValue
                        };
                        if (!_iRatingDeptFromPersonalRulesService.Create(new List<RatingDeptFromPersonalRulesModel> { model }, tran))
                            return false;

                        // Bổ sung vào list để Pass 2 thấy luôn
                        allDeptRules.Add(model);
                    }
                    else
                    {
                        exist.Operator = c.Operator;
                        exist.TargetValue = c.TargetValue;
                        if (!_iRatingDeptFromPersonalRulesService.Update(exist, tran)) return false;
                    }
                }

                // --- Pass 2: Delete ---
                var requestPairs = group.Select(p => new { p.AwardId, p.AwardPersonalId }).ToList();
                existing = allDeptRules.Where(x => x.DeptAward_RAT_ID == deptRat.ID).ToList();

                foreach (var ex in existing)
                {
                    var deptAward = allDeptRats.FirstOrDefault(d => d.ID == ex.DeptAward_RAT_ID);
                    var personalAward = allPersonalRats.FirstOrDefault(p => p.ID == ex.PersonalAward_RAT_ID);

                    if (deptAward == null || personalAward == null) continue;

                    bool stillExist = requestPairs.Any(k =>
                        k.AwardId == deptAward.AwardTitleID &&
                        k.AwardPersonalId == personalAward.AwardTitleID);

                    if (!stillExist)
                    {
                        if (!_iRatingDeptFromPersonalRulesService.Delete(ex.ID, tran)) return false;
                    }
                }
            }

            return true;
        }

        private bool SyncParticipants(string ratingId,
            List<RatingParticipantsModel> current,
            List<DepartmentModel> depts,
            List<UserConcurrentlyModel> users,
            List<string> userExcludes,
            IDbTransaction tran)
        {
            var newList = new List<RatingParticipantsModel>();

            // 1. Build participants theo users (loại bỏ user trong exclude payload)
            if (users != null)
            {
                var filteredUsers = users
                    .Where(u => userExcludes == null || !userExcludes.Contains(u.UserID))
                    .ToList();

                newList.AddRange(filteredUsers.Select(u => new RatingParticipantsModel
                {
                    ID = Guid.NewGuid().ToString(),
                    RatingID = ratingId,
                    DepartmentID = u.DepartmentID,
                    UserID = u.UserID
                }));
            }

            // 2. Add participants cho tất cả phòng ban
            newList.AddRange(depts.Select(d => new RatingParticipantsModel
            {
                ID = Guid.NewGuid().ToString(),
                RatingID = ratingId,
                DepartmentID = d.ID
            }));

            // 3. So sánh với current để tìm toAdd và toRemove
            var toAdd = newList
                .Where(n => !current.Any(c => c.UserID == n.UserID && c.DepartmentID == n.DepartmentID))
                .ToList();

            var toRemove = current
                .Where(c => !newList.Any(n => n.UserID == c.UserID && n.DepartmentID == c.DepartmentID))
                .ToList();

            // 4. Update RatingParticipants
            if (toAdd.Any() && !_iRatingParticipantsService.Create(toAdd, tran))
                return false;

            foreach (var rem in toRemove)
            {
                if (!_iRatingParticipantsService.Delete(rem.ID, tran))
                    return false;
            }

            // 5. Đồng bộ bảng RatingParticipantsExclude (xoá hết rồi insert lại theo payload)
            if (!_iRatingParticipantsExcludeService.DeleteByRatingId(ratingId, tran))
                return false;

            if (userExcludes != null && userExcludes.Any())
            {
                if (!_iRatingParticipantsExcludeService.Insert(ratingId, userExcludes, tran))
                    return false;
            }

            return true;
        }


        #endregion

        private int CountYearsInclusive(DateTime from, DateTime to) => (to.Year - from.Year) + 1;
    }
}
