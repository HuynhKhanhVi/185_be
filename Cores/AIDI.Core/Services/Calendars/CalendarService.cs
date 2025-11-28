using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Calendars;
using AIDI.Model.Databases.Calendars;
using AIDI.Model.Databases.Districts;
using AIDI.Model.Databases.Folders;
using AIDI.Model.Databases.Provinces;
using AIDI.Model.Systems.Permissions;
using AIDI.Model.Systems.UserConcurrentlies;
using Dapper;
using Hangfire.States;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;

namespace AIDI.Core.Services.Calendars
{
    public interface ICalendarService : IEntityService<CalendarModel>
    {
        // Version 1
        string Create(CalendarModel calendar, IDbTransaction iDBTransaction);

        bool Update(CalendarModel calendar, IDbTransaction iDBTransaction);

        bool CheckExist(string id);

        bool DeleteById(string id);

        bool Cancel(CancelCalendarJS calendarJS);

        bool Lock(CalendarActionJS calendarJS);

        bool CancelUndo(CalendarActionJS calendarJS);

        bool UpdateEventTime(string id, string fromDate, string toDate, string userID);

        CalendarModel GetById(string id);

        List<CalendarModel> GetListCalendarDay(int joinType, int type, string day, string userId);

        List<CalendarModel> GetListCalendarMonth(int joinType, int type, int year, int month, string userId);

        List<CalendarModel> GetListCalendarWeek(int joinType, int type, string fromDate, string toDate, string userId);

        List<CalendarModel> GetCalendarsById(string id);

        // End Version 1

        // Version 2
        List<CalendarModel> GetListCalendarDayV2(int joinType, int type, string day, string userId);

        List<CalendarModel> GetListCalendarMonthV2(int joinType, int type, int year, int month, string userId);

        List<CalendarModel> GetListCalendarWeekV2(int joinType, int type, string fromDate, string toDate, string userId);

        string CreateV2(CalendarModel calendar, IDbTransaction iDBTransaction = null);

        bool UpdateEventTimeV2(string id, string fromDate, string toDate, string userID);

        CalendarModel GetByIdV2(string id);

        bool DeleteByIdV2(string id);

        bool CancelV2(CancelCalendarJS calendarJS);

        bool LockV2(CalendarActionJS calendarJS);

        bool UpdateV2(CalendarModel calendar, IDbTransaction iDBTransaction = null);

        bool CancelUndoV2(CalendarActionJS calendarJS);

        // End Version 2
    }
    public class CalendarService : EntityService<CalendarModel>, ICalendarService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public CalendarService() { }

        public CalendarService(IDbConnection db) : base(db) { }

        public CalendarService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        int Version = (int)CalendarConstants.Version.Verion_1;

        public bool CheckExist(string id)
        {
            int count = _connection.Query<int>($"SELECT COUNT(ID) FROM {tableName(Version)} WHERE ID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = id
            }).FirstOrDefault();

            return count > 0 ? true : false;
        }

        public string Create(CalendarModel calendar, IDbTransaction iDBTransaction = null)
        {
            if (calendar == null) return "";
            string id = string.IsNullOrEmpty(calendar.ID) ? Guid.NewGuid().ToString() : calendar.ID;

            int execute = _iCore2Context.ExecuteWithTransaction($@"INSERT INTO {tableName(Version)} (ID, [Name], [Type], [Description], FromTime, ToTime, Link, Place, JoinType, CreatedDate, CreatedBy)
VALUES (@ID, @Name, @Type, @Description, @FromTime, @ToTime, @Link, @Place, @JoinType, @CreatedDate, @CreatedBy)", new
            {
                ID = id,
                Name = calendar.Name,
                Type = calendar.Type,
                Description = calendar.Description,
                FromTime = calendar.FromTime,
                ToTime = calendar.ToTime,
                Link = calendar.Link,
                Place = calendar.Place,
                JoinType = calendar.JoinType,
                CreatedDate = calendar.CreatedDate,
                CreatedBy = calendar.CreatedBy
            }, iDBTransaction);

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public bool DeleteById(string id)
        {
            int execute = _connection.Execute($"UPDATE {tableName(Version)} SET IsDeleted = 1, DeletedDate = @DeletedDate WHERE ID = @ID", new
            {
                ID = id,
                DeletedDate = DateTime.Now,
            });

            return execute > 0 ? true : false;
        }

        public bool Cancel(CancelCalendarJS calendarJS)
        {
            int execute = _connection.Execute($"UPDATE {tableName(Version)} SET IsCanceled = 1, CancelReason = @CancelReason WHERE ID = @ID", new
            {
                ID = calendarJS.ID,
                CancelReason = calendarJS.CancelReason,
            });

            return execute > 0;
        }

        public bool Lock(CalendarActionJS calendarJS)
        {
            int execute = _connection.Execute($"UPDATE {tableName(Version)} SET IsLocked = 1 WHERE ID = @ID", new
            {
                ID = calendarJS.ID,
            });

            return execute > 0 ? true : false;
        }

        public bool UpdateEventTime(string id, string fromDate, string toDate, string userID)
        {
            int execute = _connection.Execute($"UPDATE {tableName(Version)} SET FromTime = @FromTime, ToTime = @ToTime WHERE ID = @ID AND CreatedBy = @UserID", new
            {
                ID = id,
                FromTime = fromDate,
                ToTime = toDate,
                UserID = userID
            });

            return execute > 0 ? true : false;
        }

        public CalendarModel GetById(string id)
        {
            CalendarModel calendar = _connection.Query<CalendarModel>($"SELECT * FROM {tableName(Version)} WHERE ID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = id
            }).FirstOrDefault();

            return calendar;
        }

        public List<CalendarModel> GetCalendarsById(string id)
        {
            List<CalendarModel> calendar = _connection.Query<CalendarModel>($"SELECT * FROM {tableName(Version)} WHERE ID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = id
            }).ToList();

            return calendar;
        }

        public List<CalendarModel> GetListCalendarDay(int joinType, int type, string day, string userId)
        {
            List<CalendarModel> calendars = _connection.Query<CalendarModel>("EXEC dbo.SP_GetListCalendarDay @JoinType, @Type, @Day, @UserID, @Version", new
            {
                JoinType = joinType,
                Day = day,
                UserID = userId,
                Type = type,
                Version
            }).ToList();

            return calendars;
        }

        public List<CalendarModel> GetListCalendarMonth(int joinType, int type, int year, int month, string userId)
        {
            List<CalendarModel> calendars = _connection.Query<CalendarModel>("EXEC dbo.SP_GetListCalendarMonth @JoinType, @Type, @Year, @Month, @UserID, @Version", new
            {
                JoinType = joinType,
                Year = year,
                Month = month,
                UserID = userId,
                Type = type,
                Version
            }).ToList();

            return calendars;
        }

        public List<CalendarModel> GetListCalendarWeek(int joinType, int type, string fromDate, string toDate, string userId)
        {
            List<CalendarModel> calendars = _connection.Query<CalendarModel>("EXEC dbo.SP_GetListCalendarWeek @JoinType, @Type, @FromDate, @ToDate, @UserID", new
            {
                JoinType = joinType,
                FromDate = fromDate,
                ToDate = toDate,
                UserID = userId,
                Type = type,
            }).ToList();

            return calendars;
        }

        public bool Update(CalendarModel calendar, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction($"UPDATE {tableName(Version)} SET [Name] = @Name, [Type] = @Type, [Description] = @Description, FromTime = @FromTime, ToTime = @ToTime, Link = @Link, Place = @Place, JoinType = @JoinType, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy WHERE ID = @ID", new
            {
                ID = calendar.ID,
                Name = calendar.Name,
                Type = calendar.Type,
                Description = calendar.Description,
                FromTime = calendar.FromTime,
                ToTime = calendar.ToTime,
                Link = calendar.Link,
                Place = calendar.Place,
                JoinType = calendar.JoinType,
                ModifiedDate = calendar.ModifiedDate,
                ModifiedBy = calendar.ModifiedBy
            }, iDBTransaction);

            return execute > 0;
        }

        public bool CancelUndo(CalendarActionJS calendarJS)
        {
            int execute = _connection.Execute($"UPDATE {tableName(Version)} SET IsCanceled = NULL, CancelReason = NULL, CancelUndoDate = @DateCurrent WHERE ID = @ID", new
            {
                ID = calendarJS.ID,
                DateCurrent = DateTime.Now,
            });

            return execute > 0;
        }

        private string tableName(int Version)
        {
            string calendarTable = Version == (int)CalendarConstants.Version.Verion_2 ? "CalendarsV2" : "Calendars";
            return calendarTable;
        }

        // Version 2
        public List<CalendarModel> GetListCalendarDayV2(int joinType, int type, string day, string userId)
        {
            List<CalendarModel> calendars = _connection.Query<CalendarModel>("EXEC dbo.SP_GetListCalendarDayV2 @JoinType, @Type, @Day, @UserID", new
            {
                JoinType = joinType,
                Day = day,
                UserID = userId,
                Type = type,
            }).ToList();

            return calendars;
        }

        public List<CalendarModel> GetListCalendarMonthV2(int joinType, int type, int year, int month, string userId)
        {
            List<CalendarModel> calendars = _connection.Query<CalendarModel>("EXEC dbo.SP_GetListCalendarMonthV2 @JoinType, @Type, @Year, @Month, @UserID", new
            {
                JoinType = joinType,
                Year = year,
                Month = month,
                UserID = userId,
                Type = type,
            }).ToList();

            return calendars;
        }

        public List<CalendarModel> GetListCalendarWeekV2(int joinType, int type, string fromDate, string toDate, string userId)
        {
            List<CalendarModel> calendars = _connection.Query<CalendarModel>("EXEC dbo.SP_GetListCalendarWeekV2 @JoinType, @Type, @FromDate, @ToDate, @UserID", new
            {
                JoinType = joinType,
                FromDate = fromDate,
                ToDate = toDate,
                UserID = userId,
                Type = type
            }).ToList();

            return calendars;
        }

        public string CreateV2(CalendarModel calendar, IDbTransaction iDBTransaction = null)
        {
            if (calendar == null) return "";
            string id = string.IsNullOrEmpty(calendar.ID) ? Guid.NewGuid().ToString() : calendar.ID;

            int execute = _iCore2Context.ExecuteWithTransaction($@"INSERT INTO CalendarsV2 (ID, [Name], [Type], [Description], FromTime, ToTime, Link, Place, JoinType, CreatedDate, CreatedBy)
                            VALUES (@ID, @Name, @Type, @Description, @FromTime, @ToTime, @Link, @Place, @JoinType, @CreatedDate, @CreatedBy)", new
            {
                ID = id,
                Name = calendar.Name,
                Type = calendar.Type,
                Description = calendar.Description,
                FromTime = calendar.FromTime,
                ToTime = calendar.ToTime,
                Link = calendar.Link,
                Place = calendar.Place,
                JoinType = calendar.JoinType,
                CreatedDate = calendar.CreatedDate,
                CreatedBy = calendar.CreatedBy
            }, iDBTransaction);

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public bool UpdateEventTimeV2(string id, string fromDate, string toDate, string userID)
        {
            int execute = _connection.Execute($"UPDATE CalendarsV2 SET FromTime = @FromTime, ToTime = @ToTime WHERE ID = @ID AND CreatedBy = @UserID", new
            {
                ID = id,
                FromTime = fromDate,
                ToTime = toDate,
                UserID = userID
            });

            return execute > 0 ? true : false;
        }

        public CalendarModel GetByIdV2(string id)
        {
            CalendarModel calendar = _connection.Query<CalendarModel>($"SELECT * FROM CalendarsV2 WHERE ID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = id
            }).FirstOrDefault();

            return calendar;
        }

        public bool DeleteByIdV2(string id)
        {
            int execute = _connection.Execute($"UPDATE CalendarsV2 SET IsDeleted = 1, DeletedDate = @DeletedDate WHERE ID = @ID", new
            {
                ID = id,
                DeletedDate = DateTime.Now,
            });

            return execute > 0 ? true : false;
        }

        public bool CancelV2(CancelCalendarJS calendarJS)
        {
            int execute = _connection.Execute($"UPDATE CalendarsV2 SET IsCanceled = 1, CancelReason = @CancelReason WHERE ID = @ID", new
            {
                ID = calendarJS.ID,
                CancelReason = calendarJS.CancelReason,
            });

            return execute > 0;
        }

        public bool LockV2(CalendarActionJS calendarJS)
        {
            int execute = _connection.Execute($"UPDATE CalendarsV2 SET IsLocked = 1 WHERE ID = @ID", new
            {
                ID = calendarJS.ID,
            });

            return execute > 0 ? true : false;
        }

        public bool UpdateV2(CalendarModel calendar, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction($"UPDATE CalendarsV2 SET [Name] = @Name, [Type] = @Type, [Description] = @Description, FromTime = @FromTime, ToTime = @ToTime, Link = @Link, Place = @Place, JoinType = @JoinType, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy WHERE ID = @ID", new
            {
                ID = calendar.ID,
                Name = calendar.Name,
                Type = calendar.Type,
                Description = calendar.Description,
                FromTime = calendar.FromTime,
                ToTime = calendar.ToTime,
                Link = calendar.Link,
                Place = calendar.Place,
                JoinType = calendar.JoinType,
                ModifiedDate = calendar.ModifiedDate,
                ModifiedBy = calendar.ModifiedBy
            }, iDBTransaction);

            return execute > 0;
        }

        public bool CancelUndoV2(CalendarActionJS calendarJS)
        {
            int execute = _connection.Execute($"UPDATE CalendarsV2 SET IsCanceled = NULL, CancelReason = NULL, CancelUndoDate = @DateCurrent WHERE ID = @ID", new
            {
                ID = calendarJS.ID,
                DateCurrent = DateTime.Now,
            });

            return execute > 0;
        }
    }
}
