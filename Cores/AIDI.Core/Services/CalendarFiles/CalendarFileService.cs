using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Databases.CalendarFiles;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.CalendarFiles
{
    public interface ICalendarFileService : IEntityService<CalendarFileModel>
    {
        bool Create(List<CalendarFileModel> calendarFiles, IDbTransaction iDBTransaction);

        List<CalendarFileModel> GetByCalendar(string calendarId);

        void DeleteByCalendar(string calendarId);

        bool Deletes(List<string> ids, IDbTransaction iDBTransaction);
    }
    public class CalendarFileService : EntityService<CalendarFileModel>, ICalendarFileService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public CalendarFileService() { }

        public CalendarFileService(IDbConnection db) : base(db) { }

        public CalendarFileService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        int Version = (int)CalendarConstants.Version.Verion_1;

        public bool Create(List<CalendarFileModel> calendarFiles, IDbTransaction iDBTransaction = null)
        {
            if (calendarFiles == null) return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("File", typeof(string));
            dt.Columns.Add("FileName", typeof(string));
            dt.Columns.Add("CalendarID", typeof(string));
            dt.Columns.Add("IsDeleted", typeof(int));
            dt.Columns.Add("Extension", typeof(string));
            dt.Columns.Add("Size", typeof(int));
            dt.Columns.Add("Type", typeof(int));

            foreach (var file in calendarFiles)
            {
                dt.Rows.Add(
                    file.ID,
                    file.File ?? (object)DBNull.Value,
                    file.FileName ?? (object)DBNull.Value,
                     file.CalendarID ?? (object)DBNull.Value,
                    null,
                    file.Extension ?? (object)DBNull.Value,
                    file.Size ?? (object)DBNull.Value,
                    file.Type ?? (object)DBNull.Value
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@CalendarFiles", dt.AsTableValuedParameter("dbo.CalendarFileType"));
            string sp = Version == (int)CalendarConstants.Version.Verion_2 ? "SP_InsertCalendarFilesV2" : "dbo.SP_InsertCalendarFiles";
            int rowsAffected = _iCore2Context.ExecuteWithTransaction(sp, parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

        public void DeleteByCalendar(string calendarId)
        {
            _connection.Execute($"UPDATE {tableName(Version)} SET IsDeleted = 1 WHERE CalendarID = @CalendarID", new
            {
                CalendarID = calendarId
            });
        }

        //public bool Deletes(List<string> ids, IDbTransaction iDBTransaction = null)
        //{
        //    var unionIds = string.Join(", ", ids.Select(p => "'" + p + "'"));
        //    int execute = _iCore2Context.ExecuteWithTransaction($@"
        //        UPDATE {tableName(Version)} 
        //        SET IsDeleted = 1 
        //        WHERE ID IN @UnionIds", new
        //    {
        //        UnionIds = unionIds
        //    }, iDBTransaction);

        //    return execute == ids.Count;
        //}

        public bool Deletes(List<string> ids, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction($@"
                UPDATE {tableName(Version)}
                SET IsDeleted = 1
                WHERE ID IN @Ids",
                        new
                        {
                            Ids = ids
                        },
                        iDBTransaction
                    );

            return execute == ids.Count;
        }



        public List<CalendarFileModel> GetByCalendar(string calendarId)
        {
            List<CalendarFileModel> calendarFiles = _connection.Query<CalendarFileModel>($"SELECT * FROM {tableName(Version)} WHERE CalendarID = @CalendarID AND ISNULL(IsDeleted, 0) = 0", new
            {
                CalendarID = calendarId
            }).ToList();

            return calendarFiles;
        }

        private string tableName(int Version)
        {
            string calendarJoinTable = Version == (int)CalendarConstants.Version.Verion_2 ? "CalendarFilesV2" : "CalendarFiles";
            return calendarJoinTable;
        }
    }
}
