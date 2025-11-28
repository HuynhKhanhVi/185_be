using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Databases.BorrowAssetHistories;
using AIDI.Model.Databases.BorrowAssets;
using AIDI.Model.Databases.Borrows;
using AIDI.Model.Databases.Departments;
using AIDI.Model.Databases.Districts;
using AIDI.Model.Databases.FileData;
using AIDI.Model.Databases.Provinces;
using AIDI.Model.Systems.Permissions;
using AIDI.Model.Systems.UserConcurrentlies;
using Dapper;
using static AIDI.Define.LanguageConstants.KeyFiles;

namespace AIDI.Core.Services.Departments
{
    public interface IBorrowAssetHistoryService : IEntityService<BorrowAssetHistoryModel>
    {
        string Create(BorrowAssetHistoryModel borrowAssetHistory);
    }

    public class BorrowAssetHistoryService : EntityService<BorrowAssetHistoryModel>, IBorrowAssetHistoryService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public BorrowAssetHistoryService() { }

        public BorrowAssetHistoryService(IDbConnection db) : base(db) { }

        public BorrowAssetHistoryService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        public string Create(BorrowAssetHistoryModel borrowAssetHistory)
        {
            string id = string.IsNullOrEmpty(borrowAssetHistory.ID) ? Guid.NewGuid().ToString() : borrowAssetHistory.ID;

            int execute = _connection.Execute("INSERT INTO BorrowAssetHistories (ID, RequestedDate, ReasonRefusePay, RefusePayDate, RefuseBy, BorrowID) VALUES (@ID, @RequestedDate, @ReasonRefusePay, @RefusePayDate, @RefuseBy, @BorrowID)", new
            {
                ID = borrowAssetHistory.ID,
                RequestedDate = borrowAssetHistory.RequestedDate,
                ReasonRefusePay = borrowAssetHistory.ReasonRefusePay,
                RefusePayDate = borrowAssetHistory.RefusePayDate,
                RefuseBy = borrowAssetHistory.RefuseBy,
                BorrowID = borrowAssetHistory.BorrowID
            });

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }
    }
}
