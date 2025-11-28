using AIDI.Core.Configurations;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.SignalR;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.JS.Maintenances;
using AIDI.Model.Databases.Maintenances;
using AIDI.Model.Databases.Users;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.Maintenances
{
    public class AllowedUserJS
    {
        public string Id { get; set; }
        public bool IsEnabled { get; set; }
    }
    public interface IMaintenanceSessionsService
    {
        bool Create(MaintenanceSessionsModel model, IDbTransaction IDbTran);

        MaintenanceSessionsModel CheckRecord(DateTime? startTime, DateTime? endTime, string excludeId = null);

        MaintenanceSessionsModel CheckEmergency();

        Tuple<List<MaintenanceUserViewJS>, int> ListUsersMapMaintenance(int page = 1, int pageSize = 20, string keywords = "");

        MaintenanceSessionsModel CheckActiveScheduled();

        MaintenanceSessionsModel GetById(string id);

        bool Update(MaintenanceSessionsModel model);

        Tuple<List<MaintenanceViewJS>, int> ListMaintenance(int page = 1, int pageSize = 20, string keywords = "");

        MaintenanceSessionsModel GetDetail(string sessionId);

        MaintenanceSessionsModel GetMaintenanceActive();

        bool FinishMaintenanceManual(string sessionId, string userId, string results, IDbTransaction transaction);

        bool FinishMaintenanceScheduled(string sessionId, string userId, DateTime endTime);

        bool ExtendMaintenanceSession(string sessionId, string userId, DateTime endTime, string ExtendReason);

        Tuple<List<MaintenanceSessionsModel>, int> ListHistoryMaintenance(int page = 1, int pageSize = 20);

        bool AllowedUser(List<string> userIds, string userId);

        bool DeletedUser(List<string> userIds);

        bool TurnOnOrOffMaintenance(string sessionId, bool isActive, string reason = "", bool isFinished = false);

        Task<bool> DisableOrEnableUserAsync(AllowedUserJS obj, string token);

        Task<bool> LogoutAll(string createdBy);


        MaintenanceSessionsModel GetCountDownTrue();
    }
    public class MaintenanceSessionsService : IMaintenanceSessionsService
    {
        private readonly ICore2Context _iCore2Context;
        private readonly ApiConfiguration _apiConfiguration;
        private readonly ISignalRHelperService _signalRHelperService;
        private readonly IConfiguration _configuration;
        private readonly IMaintenanceAllowdUsersService _iMaintenanceAllowdUsersService;


        public MaintenanceSessionsService(
            ICore2Context iCore2Context,
            IOptions<ApiConfiguration> apiConfig, ISignalRHelperService signalRHelperService,
            IConfiguration configuration,
            IMaintenanceAllowdUsersService iMaintenanceAllowdUsersService
        )
        {
            _iCore2Context = iCore2Context;
            _apiConfiguration = apiConfig.Value;
            _signalRHelperService = signalRHelperService;
            _configuration = configuration;
            _iMaintenanceAllowdUsersService = iMaintenanceAllowdUsersService;
        }

        public bool Create(MaintenanceSessionsModel model, IDbTransaction IDbTran)
        {
            int execute = _iCore2Context.ExecuteWithTransaction($@"
                 INSERT INTO MaintenanceSessions
                    (ID, Description, StartTime, EndTime, IsActive, CreatedBy, CreatedDate, MaintenanceType, IsFinished)
                    VALUES (@ID, @Description, @StartTime, @EndTime, @IsActive, @CreatedBy, GETDATE(), @MaintenanceType, @IsFinished);
            ", model, IDbTran);

            return execute > 0;
        }

        public MaintenanceSessionsModel CheckRecord(DateTime? startTime, DateTime? endTime, string excludeId = null)
        {
            MaintenanceSessionsModel data = _iCore2Context.Query<MaintenanceSessionsModel>($@"
                SELECT *
                FROM MaintenanceSessions
                WHERE (StartTime < @EndTime) 
                  AND (EndTime   > @StartTime)
                  AND ISNULL(IsFinished, 0) = 0
                  AND MaintenanceType = 2
                  AND (@ExcludeId IS NULL OR ID <> @ExcludeId)
            ", new
            {
                StartTime = startTime,
                EndTime = endTime,
                ExcludeId = excludeId
            }).FirstOrDefault();

            return data;
        }

        public MaintenanceSessionsModel CheckEmergency()
        {
            MaintenanceSessionsModel data = _iCore2Context.Query<MaintenanceSessionsModel>(
                $@"
                    SELECT * 
                    FROM MaintenanceSessions 
                    WHERE ISNULL(IsFinished, 0) = 0 
                    AND MaintenanceType = 1
                    AND IsActive = 1
                "
            ).FirstOrDefault();

            return data;
        }

        public MaintenanceSessionsModel CheckActiveScheduled()
        {
            return _iCore2Context.Query<MaintenanceSessionsModel>(@"
                    SELECT TOP 1 *
                    FROM MaintenanceSessions 
                    WHERE ISNULL(IsFinished, 0) = 0
                      AND MaintenanceType = @Type
                      AND IsActive = 1
                ", new { Type = (int)MaintenanceConstants.MaintenanceType.Scheduled }).FirstOrDefault();
        }

        public Tuple<List<MaintenanceUserViewJS>, int> ListUsersMapMaintenance(int page = 1, int pageSize = 20, string keywords = "")
        {
            string newKeyWord = StringHelper.RemoveSign4VietnameseString(keywords).ToLower().Trim();
            int total = _iCore2Context.Query<int>($@"
                DECLARE @Result INT; EXEC SP_GetCountUsersForMaintenance @Keywords, @Result OUTPUT; SELECT @Result;
            ", new
            {
                Keywords = keywords
            }).FirstOrDefault();

            List<MaintenanceUserViewJS> data = _iCore2Context.Query<MaintenanceUserViewJS>($@"
                EXEC SP_GetListUsersForMaintenance @Page, @PageSize, @Keywords
            ", new
            {
                Page = page,
                PageSize = pageSize,
                Keywords = keywords
            }).ToList();

            return new Tuple<List<MaintenanceUserViewJS>, int>(data, total);
        }

        public MaintenanceSessionsModel GetById(string id)
        {
            MaintenanceSessionsModel data = _iCore2Context.Query<MaintenanceSessionsModel>($@"
                    SELECT * FROM MaintenanceSessions WHERE ID = @ID
                ", new
            {
                ID = id
            }).FirstOrDefault();

            return data;
        }

        public bool Update(MaintenanceSessionsModel model)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@SessionId", model.ID);
            parameters.Add("@Description", model.Description);
            parameters.Add("@StartTime", model.StartTime);
            parameters.Add("@EndTime", model.EndTime);
            parameters.Add("@UpdatedBy", model.UpdatedBy);
            parameters.Add("@UpdatedDate", model.UpdatedDate);
            parameters.Add("@RowsAffected", dbType: DbType.Int32, direction: ParameterDirection.Output);

            _iCore2Context.Execute(
                "SP_UpdateMaintenanceSession",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            int rows = parameters.Get<int>("@RowsAffected");
            return rows > 0;
        }

        public Tuple<List<MaintenanceViewJS>, int> ListMaintenance(int page = 1, int pageSize = 20, string keywords = "")
        {
            string newKeyWord = StringHelper.RemoveSign4VietnameseString(keywords).ToLower().Trim();
            int total = _iCore2Context.Query<int>($@"
                DECLARE @Result INT; EXEC SP_GetMaintenanceSessionsCount @Keywords, @Result OUTPUT; SELECT @Result;
            ", new
            {
                Keywords = keywords
            }).FirstOrDefault();

            List<MaintenanceViewJS> data = _iCore2Context.Query<MaintenanceViewJS>($@"
                EXEC SP_GetMaintenanceSessions @Page, @PageSize, @Keywords
            ", new
            {
                Page = page,
                PageSize = pageSize,
                Keywords = keywords
            }).ToList();

            return new Tuple<List<MaintenanceViewJS>, int>(data, total);
        }

        public MaintenanceSessionsModel GetDetail(string sessionId)
        {
            MaintenanceSessionsModel data = _iCore2Context.Query<MaintenanceSessionsModel>($@"
                select ms.StartTime, ms.EndTime, CASE 
                    WHEN ms.IsFinished = 1 THEN 2
                    WHEN ms.IsActive   = 1 THEN 1
                    ELSE 0
                    END AS [Status],
                    r.[Name] as RoleName,
                    u.FullName,
                    ms.[Description],
                    ms.Results,
                    ms.ID,
                    ms.CreatedBy,
                    ms.MaintenanceType,
                    ISNULL(ms.Results, ms.CancelReason) AS ResultNote
                from MaintenanceSessions ms
                left join Users u on u.ID = ms.CreatedBy and u.[Status] = 1 and ISNULL(u.IsDeleted,0) = 0 
                left join UserConcurrentlies uc on uc.UserID = u.ID
                left join Roles r on r.ID = uc.RoleID
                where ms.ID = @SessionID
            ", new { SessionID = sessionId }).FirstOrDefault();

            return data;
        }

        public MaintenanceSessionsModel GetMaintenanceActive()
        {
            MaintenanceSessionsModel session = _iCore2Context.Query<MaintenanceSessionsModel>($@"
                select *
                from MaintenanceSessions
                where IsActive = 1 and IsFinished = 0 
            ").FirstOrDefault();

            return session;
        }

        public bool FinishMaintenanceManual(string sessionId, string userId, string results, IDbTransaction transaction)
        {
            int execute = _iCore2Context.ExecuteWithTransaction($@"
                UPDATE MaintenanceSessions
                SET 
                    IsActive    = 0,
                    IsFinished  = 1,
                    EndTime     = ISNULL(EndTime, GETDATE()),
                    UpdatedBy   = @UserID,
                    UpdatedDate = GETDATE(),
                    Results = @Results
                WHERE ID = @SessionID;
            ", new { SessionID = sessionId, UserID = userId, Results = results }, transaction);

            return execute > 0;
        }

        public bool FinishMaintenanceScheduled(string sessionId, string userId, DateTime endTime)
        {
            int execute = _iCore2Context.Execute($@"
                UPDATE MaintenanceSessions
                SET 
                    IsActive    = 0,
                    IsFinished  = 1,
                    EndTime     = @EndTime,
                    UpdatedBy   = @UserID,
                    UpdatedDate = GETDATE()
                WHERE ID = @SessionID;
            ", new { SessionID = sessionId, UserID = userId, EndTime = endTime });

            return execute > 0;
        }

        public bool ExtendMaintenanceSession(string sessionId, string userId, DateTime endTime, string extendReason)
        {
            int execute = _iCore2Context.Execute($@"
                UPDATE MaintenanceSessions
                SET 
                    ExtendReason = @ExtendReason,
                    EndTime      = @EndTime,
                    UpdatedBy    = @UserID,
                    UpdatedDate  = GETDATE()
                WHERE ID = @SessionID;
            ", new { SessionID = sessionId, UserID = userId, EndTime = endTime, ExtendReason = extendReason });

            return execute > 0;
        }

        public Tuple<List<MaintenanceSessionsModel>, int> ListHistoryMaintenance(int page = 1, int pageSize = 20)
        {
            int total = _iCore2Context.Query<int>($@"
                DECLARE @Result INT; EXEC SP_GetCountHistoryMaintenance @Keywords, @Result OUTPUT; SELECT @Result;
            ", new
            {
                Keywords = ""
            }).FirstOrDefault();

            List<MaintenanceSessionsModel> data = _iCore2Context.Query<MaintenanceSessionsModel>($@"
                EXEC SP_GetListHistoryMaintenance @Page, @PageSize, @Keywords
            ", new
            {
                Page = page,
                PageSize = pageSize,
                Keywords = ""
            }).ToList();

            return new Tuple<List<MaintenanceSessionsModel>, int>(data, total);
        }

        public bool AllowedUser(List<string> userIds, string userId)
        {
            string json = JsonConvert.SerializeObject(userIds);
            int exec = _iCore2Context.Execute($@"
                INSERT INTO MaintenanceAllowedUsers (UserID, CreatedBy, CreatedDate)
                SELECT value as UserID, @CreatedBy, GETDATE()
                FROM OPENJSON(@json)
            ", new
            {
                json,
                CreatedBy = userId
            });

            return exec > 0;
        }

        public bool DeletedUser(List<string> userIds)
        {
            string json = JsonConvert.SerializeObject(userIds);
            int exec = _iCore2Context.Execute($@"
                DELETE M
                FROM MaintenanceAllowedUsers M
                JOIN OPENJSON(@json) j ON M.UserID = j.value;
            ", new
            {
                json
            });

            return exec > 0;
        }

        public bool TurnOnOrOffMaintenance(string sessionId, bool isActive, string reason = "", bool isFinished = false)
        {

            string sql = @"
                    UPDATE MaintenanceSessions
                    SET IsActive = @IsActive, IsFinished = @IsFinished";

            // nếu có lý do thì thêm CancelReason
            if (!string.IsNullOrEmpty(reason))
            {
                sql += ", CancelReason = @Reason";
            }

            sql += " WHERE ID = @SessionId";

            int exec = _iCore2Context.Execute(sql, new
            {
                IsActive = isActive,
                Reason = reason,
                SessionId = sessionId,
                IsFinished = isFinished
            });

            return exec > 0;
        }

        public async Task<bool> DisableOrEnableUserAsync(AllowedUserJS obj, string token)
        {
            var apiConfiguration = _configuration.GetSection(nameof(ApiConfiguration)).Get<ApiConfiguration>();
            using var httpClient = new System.Net.Http.HttpClient
            {
                BaseAddress = new Uri(apiConfiguration.AdminApiUlr)
            };

            // Set bearer token thủ công
            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            // Serialize body
            var jsonContent = JsonConvert.SerializeObject(obj);
            var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            // Call API
            var response = await httpClient.PostAsync(ApiServerContanst.USER_UPDATE, httpContent);

            if (response.IsSuccessStatusCode)
            {
                if (!obj.IsEnabled)
                {
                    await _signalRHelperService.SendNotificationForLogout(obj.Id, "LOGOUT");
                }
                return true;
            }

            return false;
        }

        public async Task<bool> LogoutAll(string createdBy)
        {
            try
            {
                List<UserModel> usersAll = _iCore2Context.Query<UserModel>(
                     "EXEC SP_GetListUserDropdownWithInfo @FullRole",
                     new { FullRole = 1 }
                     ).ToList();
                foreach (UserModel u in usersAll)
                {
                    if (u.ID != createdBy)
                    {
                        await _signalRHelperService.SendNotificationForLogout(u.ID, "LOGOUT");
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return false;
            }
        }

        public MaintenanceSessionsModel GetCountDownTrue()
        {
            MaintenanceSessionsModel data = _iCore2Context.Query<MaintenanceSessionsModel>($@"
                    SELECT * FROM MaintenanceSessions WHERE IsCountDown = 1
                ").FirstOrDefault();

            return data;
        }
    }
}
