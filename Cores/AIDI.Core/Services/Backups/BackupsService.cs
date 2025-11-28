using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.JS.BackupLogs;
using AIDI.Model.Databases.Backups;
using Dapper;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.Backups
{
    public interface IBackupsService
    {
       Tuple<List<BackupLogsModel>, int> getList(BackupViewJS viewJS);

        Tuple<List<BackupLogsModel>, int> getHistory(BackupViewJS viewJS);
    }
    public class BackupsService : IBackupsService
    {
        private readonly ICore2Context _iCore2Context;
        public BackupsService(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public Tuple<List<BackupLogsModel>, int> getList(BackupViewJS viewJS)
        {
            DateTime? from = null;
            if (!string.IsNullOrEmpty(viewJS.fromDate))
            {
                from = DateTime.Parse(viewJS.fromDate);
            }

            DateTime? to = null;
            if (!string.IsNullOrEmpty(viewJS.toDate))
            {
                to = DateTime.Parse(viewJS.toDate);
            }

            string backupTypes = viewJS.BackupType != null && viewJS.BackupType.Length > 0
                ? string.Join(",", viewJS.BackupType)
                : null;

            int total = _iCore2Context.Query<int>($@"
                DECLARE @Result INT;
                EXEC SP_GetBackupLogsCount @BackupTypes, @FromDate, @ToDate, @Search, @Result OUTPUT;
                SELECT @Result;
            ", new
            {
                BackupTypes = backupTypes,
                FromDate = from,
                ToDate = to,
                Search = viewJS.SearchKey
            }).FirstOrDefault();

            List<BackupLogsModel> list = _iCore2Context.Query<BackupLogsModel>($@"
                EXEC SP_GetBackupLogs @Page, @PageSize, @SortType, @BackupTypes, @FromDate, @ToDate, @Search
            ", new {
                SortType = viewJS.sortType,
                BackupTypes = backupTypes,
                FromDate = from,
                ToDate = to,
                Search = viewJS.SearchKey,
                Page = viewJS.Page,
                PageSize = viewJS.PageSize,
            }).ToList();



            return new Tuple<List<BackupLogsModel>, int>(list, total);
        }

        public Tuple<List<BackupLogsModel>, int> getHistory(BackupViewJS viewJS)
        {
            DateTime? from = null;
            if (!string.IsNullOrEmpty(viewJS.fromDate))
            {
                from = DateTime.Parse(viewJS.fromDate);
            }

            DateTime? to = null;
            if (!string.IsNullOrEmpty(viewJS.toDate))
            {
                to = DateTime.Parse(viewJS.toDate);
            }

            string backupTypes = viewJS.BackupType != null && viewJS.BackupType.Length > 0
                ? string.Join(",", viewJS.BackupType)
                : null;

            int total = _iCore2Context.Query<int>($@"
                DECLARE @Result INT;
                EXEC SP_GetBackupAndRestoreLogsCount @BackupTypes, @FromDate, @ToDate, @Search, @Result OUTPUT;
                SELECT @Result;
            ", new
            {
                BackupTypes = backupTypes,
                FromDate = from,
                ToDate = to,
                Search = viewJS.SearchKey
            }).FirstOrDefault();

            List<BackupLogsModel> list = _iCore2Context.Query<BackupLogsModel>($@"
                EXEC SP_GetBackupAndRestoreLogs @Page, @PageSize, @SortType, @BackupTypes, @FromDate, @ToDate, @Search
            ", new
            {
                SortType = viewJS.sortType,
                BackupTypes = backupTypes,
                FromDate = from,
                ToDate = to,
                Search = viewJS.SearchKey,
                Page = viewJS.Page,
                PageSize = viewJS.PageSize,
            }).ToList();



            return new Tuple<List<BackupLogsModel>, int>(list, total);
        }
    }
}
