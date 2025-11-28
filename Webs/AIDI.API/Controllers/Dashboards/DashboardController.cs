using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Dashboards;
using AIDI.Core.Services.Fields;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Dashboards;
using AIDI.Model.Config;
using AIDI.Model.Databases.Dashboards;
using AIDI.Model.Databases.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AIDI.API.Controllers.Dashboards
{
    public class DashboardController : CMSController
    {
        private readonly ISettingDashboardService _iSettingDashboardService;
        private readonly ICore2Context _iCore2Context;
        private readonly ITaskService _iTaskService;
        public DashboardController(
            IHttpContextAccessor accessor,
            ISettingDashboardService iSettingDashboardService,
            ICore2Context iCore2Context,
            ITaskService iTaskService
        ) : base(accessor)
        {
            _iSettingDashboardService = iSettingDashboardService;
            _iCore2Context = iCore2Context;
            _iTaskService = iTaskService;
        }

        /// <summary>
        /// Lấy thiết lập dashboard
        /// </summary>
        [HttpGet("Setting")]
        [Authorize]
        public IActionResult SettingDashboard()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string roleId = _iCore2Context.Query<string>($@"
                    select UC.RoleID from UserConcurrentlies UC
                    where Uc.UserID = @UserID
                ", new { UserID = userId }).FirstOrDefault();

                List<SettingDashboardsModel> setting = _iSettingDashboardService.GetSettingDashboards(roleId);

                resultJs.data = new
                {
                    setting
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
        /// Dashboard Data
        /// </summary>
        [HttpPost("Data")]
        [Authorize]
        public IActionResult DashboardData([FromBody] dashboardViewJS viewJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                int isDirector = _iCore2Context.Query<int>($@"
                    select 1 from UserConcurrentlies UC
                    left join Roles R on R.ID = UC.RoleID 
                    where Uc.UserID = @UserID and R.IsDirector = 1
                ", new
                {
                    UserID = userId,
                }).FirstOrDefault();
                
                if (isDirector == 1) 
                {
                    userId = null;
                }

                var result = new Dictionary<string, object>();

                int year = DateTime.Now.Year;

                DateTime fromTime = new DateTime(year, 1, 1, 0, 0, 0);

                DateTime toTime = new DateTime(year, 12, 31, 23, 59, 59);

                foreach (var key in viewJS.Keys)
                {
                    switch (key)
                    {
                        case DashboardConstants.OfficialDispatch:
                            result[key] = _iCore2Context.Query<ReportDispatchTaskByUserJS>($@"EXEC SP_ReportDispatchTaskByUser_Yearly @UserID", new {
                                UserID = userId
                            }).FirstOrDefault();
                            break;
                        case DashboardConstants.MonthlyUnReceivedProductivityChart:
                            result[key] = _iSettingDashboardService.GetReportProductivityByUser(CurrentUser.UserID, 1);
                            break;
                        case DashboardConstants.MonthlyReceivedProductivityChart:
                            result[key] = _iSettingDashboardService.GetReportProductivityByUser(CurrentUser.UserID, 2);
                            break;
                        case DashboardConstants.DocumentComparisonChart:
                            result[key] = _iCore2Context.Query<ReportDispatchTaskByMonthInYearJS>($@"
                                EXEC SP_ReportDispatchTaskByMonthInYear @UserID
                            ", new
                            {
                                UserID = userId
                            }).ToList();
                            break;
                        case DashboardConstants.TaskUnReceiveNotSuccess:

                            TaskLoad taskLoadUnReceive = new TaskLoad()
                            {
                                Status = (int)TaskConstants.Statuses.InProgress,
                                Page = 0,
                                PageSize = 10,
                                FromTime = fromTime,
                                ToTime = toTime,
                                ViewType = 1,
                                IsChart = 1
                            };

                            TaskServiceResult taskUnReceives = _iTaskService.GetList(taskLoadUnReceive, CurrentUser.UserID);

                            result[key] = new
                            {
                                tasks = taskUnReceives.Tasks
                            };
                            break;
                        case DashboardConstants.TaskReceiveNotSuccess:

                            TaskLoad taskLoadReceive = new TaskLoad()
                            {
                                Status = (int)TaskConstants.Statuses.InProgress,
                                Page = 0,
                                PageSize = 10,
                                FromTime = fromTime,
                                ToTime = toTime,
                                ViewType = 2,
                                IsChart = 1
                            };

                            TaskServiceResult taskReceives = _iTaskService.GetList(taskLoadReceive, CurrentUser.UserID);

                            result[key] = new
                            {
                                tasks = taskReceives.Tasks
                            };
                            break;
                        case DashboardConstants.QuarterlyReceivedWorkManagementChart:
                            result[key] = _iCore2Context.Query<ReportTaskStatusByMonth>($@"
                                EXEC SP_ReportTaskStatusByMonth @UserID, @View
                            ", new { UserID = CurrentUser.UserID, View = 2 });
                            break;
                        case DashboardConstants.QuarterlyUnReceivedWorkManagementChart:
                            result[key] = _iCore2Context.Query<ReportTaskStatusByMonth>($@"
                                EXEC SP_ReportTaskStatusByMonth @UserID, @View
                            ", new { UserID = CurrentUser.UserID, View = 1 });
                        break;
                        case DashboardConstants.DocumentCompletionChartYear:
                            result[key] = _iCore2Context.Query<ReportDispatchTaskByPeriodJS>($@"EXEC SP_ReportDispatchTaskByPeriod @UserID, @Type", new
                            {
                                UserID = userId,
                                Type = "YEAR"
                            }).FirstOrDefault();
                            break;
                        case DashboardConstants.CompletedWorkClassificationChartYear:
                            result[key] = _iCore2Context.Query<ReportDispatchTaskCompletedClassificationJS>($@"EXEC SP_ReportDispatchTaskCompletedClassification @UserID, @Type", new
                            {
                                UserID = userId,
                                Type = "YEAR"
                            }).FirstOrDefault();
                            break;
                        case DashboardConstants.DocumentCompletionChartMonth:
                            result[key] = _iCore2Context.Query<ReportDispatchTaskByPeriodJS>($@"EXEC SP_ReportDispatchTaskByPeriod @UserID, @Type", new
                            {
                                UserID = userId,
                                Type = "MONTH"
                            }).FirstOrDefault();
                            break;
                        case DashboardConstants.CompletedWorkClassificationChartMonth:
                            result[key] = _iCore2Context.Query<ReportDispatchTaskCompletedClassificationJS>($@"EXEC SP_ReportDispatchTaskCompletedClassification @UserID, @Type", new
                            {
                                UserID = userId,
                                Type = "MONTH"
                            }).FirstOrDefault();
                            break;
                        case DashboardConstants.UnReceiveJobClassificationChart:
                            result[key] = _iCore2Context.Query<ReportTasksJS>($@"EXEC SP_ReportTasksAssignedByUser @UserID", new
                            {
                                UserID = CurrentUser.UserID
                            }).FirstOrDefault();
                            break;
                        case DashboardConstants.ReceiveJobClassificationChart:
                            result[key] = string.IsNullOrEmpty(userId) ? null : _iCore2Context.Query<ReportTasksJS>($@"EXEC SP_ReportTasksReceivedByUser @UserID", new
                            {
                                UserID = userId
                            }).FirstOrDefault();
                            break;
                        default:
                            result[key] = null;
                            break;
                    }
                }

                resultJs.data = new
                {
                    result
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
    }
}
