using AIDI.Core.Caches;
using AIDI.Core.Services.Folders;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Databases.FileData;
using AIDI.Model.Databases.Files;
using AIDI.Model.Databases.Folders;
using AIDI.Model.Databases.MonumentHistories;
using AIDI.Model.Databases.Monuments;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.MonumentHistories
{
    public interface IMonumentHistoryService : IEntityService<MonumentHistoryModel>
    {
        string Verify(MonumentHistoryModel monumentHistoryModel);

        string Refuse(MonumentHistoryModel monumentHistoryModel);

        string Request(MonumentHistoryModel monumentHistoryModel);

        string Redo(MonumentHistoryModel monumentHistoryModel);

        bool Confirm(MonumentHistoryModel monumentHistoryModel);

        MonumentHistoryModel GetLastByMonument(string monumentId);

        int? GetLevelNextRequestVerify(string monumentId, string userId);

        MonumentHistoryModel GetMonumentHistoryLevel(string monumentId, string userId);

        MonumentHistoryModel GetMonumentHistoryLast(string monumentId);

        string Publish(MonumentHistoryModel monumentHistoryModel);

        List<MonumentHistoryModel> GetByMonument(string monumentId);
    }

    public class MonumentHistoryService : EntityService<MonumentHistoryModel>, IMonumentHistoryService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public MonumentHistoryService() { }

        public MonumentHistoryService(IDbConnection db) : base(db) { }

        public MonumentHistoryService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        public string Request(MonumentHistoryModel monumentHistoryModel)
        {
            string id = string.IsNullOrEmpty(monumentHistoryModel.ID) ? Guid.NewGuid().ToString() : monumentHistoryModel.ID;

            int execute = _iCore2Context.Execute("INSERT INTO MonumentHistories (ID, MonumentID, CreatedDate, CreatedBy, RequestedDate, RequestedBy, [Level], [Status]) VALUES (@ID, @MonumentID, @CreatedDate, @CreatedBy, @RequestedDate, @RequestedBy, @Level, @Status)", new
            {
                ID = id,
                MonumentID = monumentHistoryModel.MonumentID,
                CreatedDate = monumentHistoryModel.CreatedDate,
                CreatedBy = monumentHistoryModel.CreatedBy,
                RequestedDate = monumentHistoryModel.RequestedDate,
                RequestedBy = monumentHistoryModel.RequestedBy,
                Level = monumentHistoryModel.Level,
                Status = (int)MonumentConstants.Statues.PendingApproval
            });

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public string Verify(MonumentHistoryModel monumentHistoryModel)
        {
            string id = string.IsNullOrEmpty(monumentHistoryModel.ID) ? Guid.NewGuid().ToString() : monumentHistoryModel.ID;

            int execute = _iCore2Context.Execute("INSERT INTO MonumentHistories (ID, MonumentID, CreatedDate, CreatedBy, RequestedDate, RequestedBy, ConfirmedDate, ConfirmedBy, [Level], [Status]) VALUES (@ID, @MonumentID, @CreatedDate, @CreatedBy, @RequestedDate, @RequestedBy, @ConfirmedDate, @ConfirmedBy, @Level, @Status)", new
            {
                ID = id,
                MonumentID = monumentHistoryModel.MonumentID,
                CreatedDate = monumentHistoryModel.CreatedDate,
                CreatedBy = monumentHistoryModel.CreatedBy,
                RequestedDate = monumentHistoryModel.RequestedDate,
                RequestedBy = monumentHistoryModel.RequestedBy,
                ConfirmedDate = monumentHistoryModel.ConfirmedDate,
                ConfirmedBy = monumentHistoryModel.ConfirmedBy,
                Level = monumentHistoryModel.Level,
                Status = (int)MonumentConstants.Statues.Approved
            });

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public string Publish(MonumentHistoryModel monumentHistoryModel)
        {
            string id = string.IsNullOrEmpty(monumentHistoryModel.ID) ? Guid.NewGuid().ToString() : monumentHistoryModel.ID;

            int execute = _iCore2Context.Execute("INSERT INTO MonumentHistories (ID, MonumentID, CreatedDate, CreatedBy, RequestedDate, RequestedBy, ConfirmedDate, ConfirmedBy, [Level], [Status]) VALUES (@ID, @MonumentID, @CreatedDate, @CreatedBy, @RequestedDate, @RequestedBy, @ConfirmedDate, @ConfirmedBy, @Level, @Status)", new
            {
                ID = id,
                MonumentID = monumentHistoryModel.MonumentID,
                CreatedDate = monumentHistoryModel.CreatedDate,
                CreatedBy = monumentHistoryModel.CreatedBy,
                RequestedDate = monumentHistoryModel.RequestedDate,
                RequestedBy = monumentHistoryModel.RequestedBy,
                ConfirmedDate = monumentHistoryModel.ConfirmedDate,
                ConfirmedBy = monumentHistoryModel.ConfirmedBy,
                Level = monumentHistoryModel.Level,
                Status = (int)MonumentConstants.Statues.Published
            });

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public string Refuse(MonumentHistoryModel monumentHistoryModel)
        {
            string id = string.IsNullOrEmpty(monumentHistoryModel.ID) ? Guid.NewGuid().ToString() : monumentHistoryModel.ID;

            int execute = _iCore2Context.Execute("INSERT INTO MonumentHistories (ID, MonumentID, CreatedDate, CreatedBy, RequestedDate, RequestedBy, [Level], [Status], Reason) VALUES (@ID, @MonumentID, @CreatedDate, @CreatedBy, @RequestedDate, @RequestedBy, @Level, @Status, @Reason)", new
            {
                ID = id,
                MonumentID = monumentHistoryModel.MonumentID,
                CreatedDate = monumentHistoryModel.CreatedDate,
                CreatedBy = monumentHistoryModel.CreatedBy,
                RequestedDate = monumentHistoryModel.RequestedDate,
                RequestedBy = monumentHistoryModel.RequestedBy,
                Level = monumentHistoryModel.Level,
                Status = (int)MonumentConstants.Statues.NotApproved,
                Reason = monumentHistoryModel.Reason
            });

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public MonumentHistoryModel GetLastByMonument(string monumentId)
        {
            MonumentHistoryModel monumentHistoryModel = _iCore2Context.Query<MonumentHistoryModel>("SELECT TOP 1 FROM MonumentHistories WHERE MonumentID = @MonumentID ORDER BY CreatedDate DESC", new
            {
                MonumentID = monumentId
            }).FirstOrDefault();

            return monumentHistoryModel;
        }

        public int? GetLevelNextRequestVerify(string monumentId, string userId)
        {
            int levelNext = _iCore2Context.Query<int>("SELECT dbo.FN_CheckRequestVerifyMonument(@ID, @UserID)", new
            {
                ID = monumentId,
                UserID = userId
            }).FirstOrDefault();

            return levelNext;
        }

        public MonumentHistoryModel GetMonumentHistoryLevel(string monumentId, string userId)
        {
            MonumentHistoryModel monumentHistory = _iCore2Context.Query<MonumentHistoryModel>("EXEC PROC_GetMonumentHistoryLevel @ID, @UserID", new
            {
                ID = monumentId,
                UserID = userId
            }).FirstOrDefault();

            return monumentHistory;
        }

        public bool Confirm(MonumentHistoryModel monumentHistoryModel)
        {
            int execute = _iCore2Context.Execute("UPDATE MonumentHistories SET ConfirmedDate = @ConfirmedDate, ConfirmedBy = @ConfirmedBy WHERE ID = @ID", new
            {
                ID = monumentHistoryModel.ID,
                ConfirmedDate = monumentHistoryModel.ConfirmedDate,
                ConfirmedBy = monumentHistoryModel.ConfirmedBy,
            });

            if (execute <= 0)
            {
                return false;
            }

            return true;
        }

        public string Redo(MonumentHistoryModel monumentHistoryModel)
        {
            string id = string.IsNullOrEmpty(monumentHistoryModel.ID) ? Guid.NewGuid().ToString() : monumentHistoryModel.ID;

            int execute = _iCore2Context.Execute("INSERT INTO MonumentHistories (ID, MonumentID, CreatedDate, CreatedBy, RequestedDate, RequestedBy, [Level], [Status], Reason) VALUES (@ID, @MonumentID, @CreatedDate, @CreatedBy, @RequestedDate, @RequestedBy, @Level, @Status, @Reason)", new
            {
                ID = id,
                MonumentID = monumentHistoryModel.MonumentID,
                CreatedDate = monumentHistoryModel.CreatedDate,
                CreatedBy = monumentHistoryModel.CreatedBy,
                RequestedDate = monumentHistoryModel.RequestedDate,
                RequestedBy = monumentHistoryModel.RequestedBy,
                Level = monumentHistoryModel.Level,
                Status = (int)MonumentConstants.Statues.Redo,
                Reason = monumentHistoryModel.Reason
            });

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public MonumentHistoryModel GetMonumentHistoryLast(string monumentId)
        {
            MonumentHistoryModel monumentHistory = _iCore2Context.Query<MonumentHistoryModel>("EXEC PROC_GetMonumentHistoryLast @ID", new
            {
                ID = monumentId
            }).FirstOrDefault();

            return monumentHistory;
        }

        public List<MonumentHistoryModel> GetByMonument(string monumentId)
        {
            List<MonumentHistoryModel> monumentHistories = _iCore2Context.Query<MonumentHistoryModel>("SELECT * FROM MonumentHistories WHERE MonumentID = @MonumentID", new
            {
                MonumentID = monumentId
            }).ToList();

            return monumentHistories;
        }
    }
}
