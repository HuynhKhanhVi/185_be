using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Calendars;
using AIDI.Model.Databases.CalendarJoins;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.CalendarJoins
{
    public interface ICalendarJoinService : IEntityService<CalendarJoinModel>
    {
        bool Create(List<CalendarJoinModel> calendarJoins, IDbTransaction iDBTransaction);

        List<CalendarJoinModel> GetByCalendar(string calendarId);

        List<CalendarJoinModel> GetByDepartmentIds(List<string> departmentIds, string calendarID);

        CalendarJoinModel GetByUserId(string userId, string calendarId, string departmentId);

        bool CheckUserExistCalendar(string calendarId, string userId);

        CalendarJoinModel GetByCalendarUser(string calendarId, string userId);

        bool Accept(string calendarId, string userId);

        bool Refuse(string calendarId, string userId, string refuseContent);

        bool DeleteByDepartmentIds(List<string> departmentIds, string calendarId, string userId, IDbTransaction iDBTransaction = null);

        bool DeleteByUserIds(List<UserItem> userIds, string calendarId, string userId, IDbTransaction iDBTransaction = null);

        bool DeleteByCalendar(string calendarId, string userId, IDbTransaction iDBTransaction = null);

        List<CalendarJoinModel> GetByCalendarsUser(string calendarId, string userId);

        List<CalendarJoinModel> GetDepartmentJoinByCalendar(string calendarId, string userId);

        List<CalendarJoinModel> GetUserJoinByCalendar(string calendarId, string userId);
    }
    public class CalendarJoinService : EntityService<CalendarJoinModel>, ICalendarJoinService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public CalendarJoinService() { }

        public CalendarJoinService(IDbConnection db) : base(db) { }

        public CalendarJoinService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        int Version = (int)CalendarConstants.Version.Verion_1;

        public bool Accept(string calendarId, string userId)
        {
            int execute = _connection.Execute($"UPDATE {tableName(Version)} SET AcceptType = @AcceptType, AcceptDated = @AcceptDated WHERE CalendarID = @CalendarID AND UserID = @UserID", new
            {
                CalendarID = calendarId,
                UserID = userId,
                AcceptType = (int)CalendarJoinConstants.AcceptTypes.Accept,
                AcceptDated = DateTime.Now,
            });

            return execute > 0 ? true : false;
        }

        public bool Refuse(string calendarId, string userId, string refuseContent)
        {
            int execute = _connection.Execute($"UPDATE {tableName(Version)} SET AcceptType = @AcceptType, RefuseDated = @RefuseDated, RefuseContent = @RefuseContent WHERE CalendarID = @CalendarID AND UserID = @UserID", new
            {
                CalendarID = calendarId,
                UserID = userId,
                AcceptType = (int)CalendarJoinConstants.AcceptTypes.Refuse,
                RefuseDated = DateTime.Now,
                RefuseContent = refuseContent
            });

            return execute > 0 ? true : false;
        }

        public bool CheckUserExistCalendar(string calendarId, string userId)
        {
            int count = _connection.Query<int>($"SELECT COUNT(CJ.ID) FROM {tableName(Version)} AS CJ JOIN Users AS U ON U.ID = CJ.UserID JOIN Staffs AS S ON S.UserID = U.ID WHERE CJ.CalendarID = @CalendarID AND CJ.UserID = @UserID", new
            {
                CalendarId = calendarId,
                UserID = userId
            }).FirstOrDefault();

            return count > 0 ? true : false;
        }

        public bool Create(List<CalendarJoinModel> calendarJoins, IDbTransaction iDBTransaction = null)
        {
            if (calendarJoins == null) return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("DepartmentID", typeof(string));
            dt.Columns.Add("UserID", typeof(string));
            dt.Columns.Add("AcceptType", typeof(int));
            dt.Columns.Add("CalendarID", typeof(string));
            dt.Columns.Add("RefuseContent", typeof(string));
            dt.Columns.Add("RefuseDated", typeof(DateTime));
            dt.Columns.Add("AcceptDated", typeof(DateTime));
            dt.Columns.Add("IsDeleted", typeof(bool));
            dt.Columns.Add("DeletedBy", typeof(string));
            dt.Columns.Add("DeletedDate", typeof(DateTime));

            foreach (var calendar in calendarJoins)
            {
                dt.Rows.Add(
                    calendar.ID,
                    calendar.DepartmentID ?? (object)DBNull.Value,
                    calendar.UserID ?? (object)DBNull.Value,
                    calendar.AcceptType ?? (object)DBNull.Value,
                    calendar.CalendarID ?? (object)DBNull.Value,
                    null,
                    null,
                    calendar.AcceptDated ?? (object)DBNull.Value,
                    null,
                    null,
                    null
                );
            }
            var parameters = new DynamicParameters();
            parameters.Add("@ValuesCalendarJoin", dt.AsTableValuedParameter("dbo.CalendarJoinType"));
            string sp = Version == (int)CalendarConstants.Version.Verion_2 ? "dbo.SP_InsertCalendarJoinV2" : "dbo.SP_InsertCalendarJoin";
            int rowsAffected = _iCore2Context.ExecuteWithTransaction(sp, parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

        public List<CalendarJoinModel> GetByCalendar(string calendarId)
        {
            List<CalendarJoinModel> calendarJoins = _connection.Query<CalendarJoinModel>($@"
               SELECT 
                  U.ID AS UserID, 
                  U.FullName, 
                  (SELECT R.[Name] 
                      FROM Roles AS R 
                      WHERE R.ID = (SELECT TOP 1 UC.RoleID FROM UserConcurrentlies AS UC WHERE UC.UserID = U.ID)
                  ) RoleName, 
                  SF.[File] AS Avatar,
                  SF.TypeFile,
                  CJ.AcceptType, 
                  CJ.RefuseContent, 
                  D.[Name] AS DepartmentName, 
                  CJ.AcceptDated, 
                  CJ.RefuseDated, 
                  CJ.DepartmentID
                FROM {tableName(Version)} AS CJ 
                JOIN Users AS U ON U.ID = CJ.UserID 
                JOIN Staffs AS S ON S.UserID = U.ID 
                JOIN (
                    SELECT SF1.*
                    FROM StaffFiles SF1
                    WHERE SF1.TypeFile = 0 AND ISNULL(SF1.IsDeleted, 0) = 0
                ) SF ON SF.StaffID = S.ID
                LEFT JOIN Departments AS D ON D.ID = CJ.DepartmentID 
                WHERE CJ.CalendarID = @CalendarID 
                  AND ISNULL(CJ.IsDeleted, 0) = 0
            ", new
            {
                CalendarId = calendarId
            }).ToList();

            return calendarJoins;
        }

        public CalendarJoinModel GetByCalendarUser(string calendarId, string userId)
        {
            CalendarJoinModel calendarJoin = _connection.Query<CalendarJoinModel>($@"
            SELECT CJ.* 
            FROM {tableName(Version)} AS CJ 
            JOIN Users AS U ON U.ID = CJ.UserID 
            JOIN Staffs AS S ON S.UserID = U.ID 
            WHERE CJ.CalendarID = @CalendarID AND CJ.UserID = @UserID AND ISNULL(CJ.IsDeleted, 0) = 0", 
            new
            {
                CalendarId = calendarId,
                UserID = userId
            }).FirstOrDefault();

            return calendarJoin;
        }

        public List<CalendarJoinModel> GetByCalendarsUser(string calendarId, string userId)
        {
            List<CalendarJoinModel> listCalendarJoin = _connection.Query<CalendarJoinModel>($@"
            SELECT CJ.* 
            FROM {tableName(Version)} AS CJ 
            JOIN Users AS U ON U.ID = CJ.UserID 
            JOIN Staffs AS S ON S.UserID = U.ID 
            WHERE CJ.CalendarID = @CalendarID AND CJ.UserID = @UserID AND ISNULL(CJ.IsDeleted, 0) = 0", 
            new
            {
                CalendarId = calendarId,
                UserId = userId
            }).ToList();

            return listCalendarJoin;
        }

        public bool DeleteByCalendar(string calendarId, string userId, IDbTransaction iDBTransaction = null)
        {
            int count = _iCore2Context.ExecuteWithTransaction($@"
                  UPDATE CJ
                    SET 
                        CJ.IsDeleted = 1,
                        CJ.DeletedDate = @DeletedDate
                    FROM {tableName(Version)} CJ
                    INNER JOIN {tableCalendarName(Version)} C ON CJ.CalendarID = C.ID
                    WHERE CJ.CalendarID = @CalendarID
                      AND C.CreatedBy = @UserID",
            new
            {
                CalendarID = calendarId,
                UserID = userId,
                DeletedDate = DateTime.Now,
            }, iDBTransaction);

            return count > 0;
        }

        public List<CalendarJoinModel> GetDepartmentJoinByCalendar(string calendarId, string userId)
        {
            List<CalendarJoinModel> listDepartmentJoin = _connection.Query<CalendarJoinModel>($@"
            SELECT DISTINCT CL.DepartmentID, D.[Name] AS DepartmentName 
            FROM {tableName(Version)} AS CL 
            JOIN {tableCalendarName(Version)} AS C ON C.ID = CL.CalendarID 
            JOIN Departments AS D ON CL.DepartmentID = D.ID 
            WHERE  CL.CalendarID = @CalendarID AND C.CreatedBy = @UserID AND CL.DepartmentID IS NOT NULL AND ISNULL(CL.IsDeleted, 0) = 0", 
            new
            {
                CalendarID = calendarId,
                UserID = userId
            }).ToList();

            return listDepartmentJoin;
        }

        public List<CalendarJoinModel> GetUserJoinByCalendar(string calendarId, string userId)
        {
            List<CalendarJoinModel> ListUserJoin = _connection.Query<CalendarJoinModel>($@"
                SELECT DISTINCT CL.DepartmentID, D.[Name] AS DepartmentName, CL.ID, CONCAT(S.FirstName, ' ', S.LastName) AS FullName, SF.[File] As Avatar, CL.UserID
                  FROM {tableName(Version)} AS CL 
                  JOIN {tableCalendarName(Version)} AS C ON C.ID = CL.CalendarID 
                  JOIN Departments AS D ON CL.DepartmentID = D.ID
                  JOIN Staffs AS S ON S.UserID = CL.UserID
                  JOIN (
                    SELECT SF1.*
                    FROM StaffFiles SF1
                    WHERE SF1.TypeFile = 0 AND ISNULL(SF1.IsDeleted, 0) = 0
                  ) SF ON SF.StaffID = S.ID
                  WHERE CL.CalendarID = @CalendarID AND C.CreatedBy = @UserID AND CL.DepartmentID IS NOT NULL AND ISNULL(CL.IsDeleted, 0) = 0
        ", new
            {
                CalendarID = calendarId,
                UserID = userId
            }).ToList();

            return ListUserJoin;
        }

        //public bool DeleteByDepartmentIds(List<string> departmentIds, string calendarId, string userId, IDbTransaction iDBTransaction = null)
        //{
        //    var idsStr = string.Join(", ", departmentIds.Select(id => $"'{id}'"));
        //    int count = _iCore2Context.ExecuteWithTransaction($@"
        //        UPDATE CJ
        //          SET 
        //              CJ.IsDeleted = 1,
        //              CJ.DeletedDate = @DeletedDate
        //          FROM {tableName(Version)} CJ
        //          INNER JOIN {tableCalendarName(Version)} C ON CJ.CalendarID = C.ID
        //          WHERE CJ.CalendarID = @CalendarID
        //            AND C.CreatedBy = @UserID
        //            AND CJ.DepartmentID IN ({idsStr}) 
        //    ", new
        //        {
        //            CalendarId = calendarId,
        //            UserId = userId,
        //            DeletedDate = DateTime.Now,
        //    }, iDBTransaction);

        //    return count > 0;
        //}

        public bool DeleteByDepartmentIds(
            List<string> departmentIds,
            string calendarId,
            string userId,
            IDbTransaction iDBTransaction = null)
        {
            string sql = $@"
                UPDATE CJ
                SET 
                    CJ.IsDeleted = 1,
                    CJ.DeletedDate = @DeletedDate
                FROM {tableName(Version)} CJ
                INNER JOIN {tableCalendarName(Version)} C ON CJ.CalendarID = C.ID
                WHERE CJ.CalendarID = @CalendarID
                  AND C.CreatedBy = @UserID
                  AND CJ.DepartmentID IN @DepartmentIds";

            int count = _iCore2Context.ExecuteWithTransaction(sql, new
            {
                CalendarID = calendarId,
                UserID = userId,
                DeletedDate = DateTime.Now,
                DepartmentIds = departmentIds 
            }, iDBTransaction);

            return count > 0;
        }


        //public bool DeleteByUserIds(List<UserItem> userIds, string calendarId, string userId, IDbTransaction iDBTransaction = null)
        //{
        //    var ids = userIds.Select(u => u.id).ToList();
        //    var idsStr = string.Join(", ", ids.Select(id => $"'{id}'"));
        //    int count = _iCore2Context.ExecuteWithTransaction($@"
        //          UPDATE CJ
        //            SET 
        //                CJ.IsDeleted = 1,
        //                CJ.DeletedDate = @DeletedDate
        //            FROM {tableName(Version)} CJ
        //            INNER JOIN {tableCalendarName(Version)} C ON CJ.CalendarID = C.ID
        //            WHERE CJ.CalendarID = @CalendarID
        //              AND C.CreatedBy = @UserID
        //              AND CJ.UserID IN ({idsStr})
        //    ", 
        //    new
        //    {
        //        CalendarId = calendarId,
        //        UserId = userId,
        //        DeletedDate = DateTime.Now,
        //    }, iDBTransaction);

        //    return count > 0;
        //}

        public bool DeleteByUserIds(
            List<UserItem> userIds,
            string calendarId,
            string userId,
            IDbTransaction iDBTransaction = null)
        {
            var ids = userIds.Select(u => u.id).ToList();

            string sql = $@"
            UPDATE CJ
            SET 
                CJ.IsDeleted = 1,
                CJ.DeletedDate = @DeletedDate
            FROM {tableName(Version)} CJ
            INNER JOIN {tableCalendarName(Version)} C ON CJ.CalendarID = C.ID
            WHERE CJ.CalendarID = @CalendarID
              AND C.CreatedBy = @UserID
              AND CJ.UserID IN @Ids";

            int count = _iCore2Context.ExecuteWithTransaction(sql, new
            {
                CalendarID = calendarId,
                UserID = userId,
                DeletedDate = DateTime.Now,
                Ids = ids
            }, iDBTransaction);

            return count > 0;
        }


        public List<CalendarJoinModel> GetByDepartmentIds(List<string> departmentIds, string calendarID)
        {
            string sql = $@"
                SELECT *
                FROM {tableName(Version)}
                WHERE CalendarID = @CalendarID
                  AND DepartmentID IN @DepartmentIds;
            ";

            List<CalendarJoinModel> data = _connection.Query<CalendarJoinModel>(
                sql,
                new
                {
                    CalendarID = calendarID,
                    DepartmentIds = departmentIds 
                }
            ).ToList();

            return data;
        }


        public CalendarJoinModel GetByUserId(string userId, string calendarId, string departmentId)
        {
            CalendarJoinModel data = _connection.Query<CalendarJoinModel>($@"
                SELECT *
                FROM {tableName(Version)}
                WHERE CalendarID = @CalendarID AND UserID = @UserID AND DepartmentID = @DepartmentID
            ", new
            {
                CalendarID = calendarId,
                UserID = userId,
                DepartmentID = departmentId
            }).FirstOrDefault();
            return data;
        }

        private string tableName(int Version)
        {
            string calendarJoinTable = Version == (int)CalendarConstants.Version.Verion_2 ? "CalendarJoinsV2" : "CalendarJoins";
            return calendarJoinTable;
        }

        private string tableCalendarName(int Version)
        {
            string calendarJoinTable = Version == (int)CalendarConstants.Version.Verion_2 ? "CalendarsV2" : "Calendars";
            return calendarJoinTable;
        }
    }
}
