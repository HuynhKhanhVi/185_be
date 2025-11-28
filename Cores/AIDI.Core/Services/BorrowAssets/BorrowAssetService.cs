using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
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
    public interface IBorrowAssetService : IEntityService<BorrowAssetModel>
    {
        bool Create(List<BorrowAssetModel> borrowAssets);

        List<BorrowAssetModel> GetByBorrow(string borrowId);

        bool UpdateApproveBorrows(List<string> ids, string confirmedBorrowBy);

        bool UpdateRefuseBorrows(List<string> ids, string refuseBorrowBy);

        bool UpdatePays(List<string> ids);

        List<BorrowAssetModel> Gets(List<string> ids);

        bool UpdateApprovePay(List<string> ids, string confirmedPayBy);
    }

    public class BorrowAssetService : EntityService<BorrowAssetModel>, IBorrowAssetService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public BorrowAssetService() { }

        public BorrowAssetService(IDbConnection db) : base(db) { }

        public BorrowAssetService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        public bool Create(List<BorrowAssetModel> borrowAssets)
        {
            int count = 0;

            for (int i = 0; i < borrowAssets.Count; i++)
            {
                if (!string.IsNullOrEmpty(_iCore2Context.Insert<BorrowAssetModel>(borrowAssets[i])))
                {
                    count++;
                }
            }

            return count == borrowAssets.Count ? true : false;
        }

        public List<BorrowAssetModel> GetByBorrow(string borrowId)
        {
            List<BorrowAssetModel> borrowAssets = _connection.Query<BorrowAssetModel>("SELECT * FROM BorrowAssets WHERE BorrowID = @BorrowID", new
            {
                BorrowID = borrowId
            }).ToList();

            return borrowAssets;
        }

        public List<BorrowAssetModel> Gets(List<string> ids)
        {
            var borrowAssets = _connection.Query<BorrowAssetModel>(
                "SELECT * FROM BorrowAssets WHERE ID IN @Ids",
                new { Ids = ids }
            ).ToList();

            return borrowAssets;
        }

        public bool UpdateApproveBorrows(List<string> ids, string confirmedBorrowBy)
        {
            int execute = _connection.Execute(
                @"UPDATE BorrowAssets 
                  SET [Status] = @Status, 
                      ConfirmedBorrowBy = @ConfirmedBorrowBy, 
                      ConfirmedBorrowDate = @ConfirmedBorrowDate 
                  WHERE ID IN @Ids",
                new
                {
                    Ids = ids,
                    Status = (int)BorrowAssetConstants.Statues.Verified,
                    ConfirmedBorrowBy = confirmedBorrowBy,
                    ConfirmedBorrowDate = DateTime.Now
                }
            );

            return execute == ids.Count;
        }

        public bool UpdateApprovePay(List<string> ids, string confirmedPayBy)
        {
            int execute = _connection.Execute(
                @"UPDATE BorrowAssets 
          SET [Status] = @Status, 
              ConfirmedPayBy = @ConfirmedPayBy, 
              ConfirmedPayDate = @ConfirmedPayDate 
          WHERE ID IN @Ids",
                new
                {
                    Ids = ids,
                    Status = (int)BorrowAssetConstants.Statues.Paid,
                    ConfirmedPayBy = confirmedPayBy,
                    ConfirmedPayDate = DateTime.Now
                }
            );

            return execute == ids.Count;
        }

        public bool UpdatePays(List<string> ids)
        {
            int execute = _connection.Execute(
                @"UPDATE BorrowAssets 
          SET [Status] = @Status, 
              PayRequestDate = @PayRequestDate 
          WHERE ID IN @Ids",
                new
                {
                    Ids = ids,
                    Status = (int)BorrowAssetConstants.Statues.RequestPay,
                    PayRequestDate = DateTime.Now
                }
            );

            return execute == ids.Count;
        }

        public bool UpdateRefuseBorrows(List<string> ids, string refuseBorrowBy)
        {
            int execute = _connection.Execute(
                @"UPDATE BorrowAssets 
          SET [Status] = @Status, 
              RefuseBorrowBy = @RefuseBorrowBy, 
              RefuseBorrowDate = @RefuseBorrowDate 
          WHERE ID IN @Ids",
                new
                {
                    Ids = ids,
                    Status = (int)BorrowAssetConstants.Statues.Refuse,
                    RefuseBorrowBy = refuseBorrowBy,
                    RefuseBorrowDate = DateTime.Now
                }
            );

            return execute == ids.Count;
        }

    }
}
