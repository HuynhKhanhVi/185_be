using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.Model.Databases.Assets;
using AIDI.Model.Databases.Calendars;
using AIDI.Model.Databases.Districts;
using AIDI.Model.Databases.Folders;
using AIDI.Model.Databases.Provinces;
using AIDI.Model.Systems.Permissions;
using AIDI.Model.Systems.UserConcurrentlies;
using Dapper;

namespace AIDI.Core.Services.Assets
{
    public interface IAssetService : IEntityService<AssetModel>
    {
        Tuple<List<AssetModel>, int> GetList(int page, int pageSize, string keyword);

        bool CheckExist(string id);

        bool Delete(string id);

        string Create(AssetModel asset);

        bool Update(AssetModel asset);

        AssetModel Get(string id);

        List<AssetModel> Gets(List<string> ids);

        bool UpdateApproveBorrows(List<string> ids);

        bool UpdateApprovePay(List<string> ids);
    }

    public class AssetService : EntityService<AssetModel>, IAssetService
    {
        private readonly ICacheService _iCacheService;

        public AssetService() { }

        public AssetService(IDbConnection db) : base(db) { }

        public AssetService(ICacheService iCacheService)
        {
            _iCacheService = iCacheService;
        }

        public bool CheckExist(string id)
        {
            int count = _connection.Query<int>("SELECT COUNT(ID) FROM Assets WHERE ID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = id
            }).FirstOrDefault();

            return count > 0 ? true : false;
        }

        public string Create(AssetModel asset)
        {
            string id = string.IsNullOrEmpty(asset.ID) ? Guid.NewGuid().ToString() : asset.ID;

            int execute = _connection.Execute("INSERT INTO Assets (ID, [Name], [Status], [State], Code, Location, DepartmentID, Avatar, CreatedDate, CreatedBy) VALUES (@ID, @Name, @Status, @State, @Code, @Location, @DepartmentID, @Avatar, @CreatedDate, @CreatedBy)", new
            {
                ID = asset.ID,
                Name = asset.Name,
                Status = asset.Status,
                State = asset.State,
                Code = asset.Code,
                Location = asset.Location,
                DepartmentID = asset.DepartmentID,
                Avatar = asset.Avatar,
                CreatedDate = asset.CreatedDate,
                CreatedBy = asset.CreatedBy
            });

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public bool Delete(string id)
        {
            int execute = _connection.Execute("UPDATE Assets SET IsDeleted = 1 WHERE ID = @ID", new
            {
                ID = id
            });

            return execute > 0 ? true : false;
        }

        public AssetModel Get(string id)
        {
            AssetModel asset = _connection.Query<AssetModel>("SELECT * FROM Assets WHERE ID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = id
            }).FirstOrDefault();

            return asset;
        }

        public Tuple<List<AssetModel>, int> GetList(int page, int pageSize, string keyword)
        {
            string newKeyword = StringHelper.RemoveSign4VietnameseString(keyword).ToLower().Trim();

            int total = _connection.Query<int>($"DECLARE @Result INT; EXEC SP_GetCountAsset @Keyword, @Result OUTPUT; SELECT @Result;", new
            {
                Keyword = newKeyword
            }).FirstOrDefault();

            List<AssetModel> assets = _connection.Query<AssetModel>("EXEC SP_GetListAsset @Page, @PageSize, @Keyword", new
            {
                Page = page,
                PageSize = pageSize,
                Keyword = newKeyword
            }).ToList();

            return new Tuple<List<AssetModel>, int>(assets, total);
        }

        public List<AssetModel> Gets(List<string> ids)
        {
            var assets = _connection.Query<AssetModel>(
                "SELECT * FROM Assets WHERE ID IN @Ids AND ISNULL(IsDeleted, 0) = 0",
                new { Ids = ids }
            ).ToList();

            return assets;
        }


        public bool Update(AssetModel asset)
        {
            int execute = _connection.Execute("UPDATE Assets SET [Name] = @Name, [State] = @State, [Status] = @Status, [Code] = @Code, Location = @Location, DepartmentID = @DepartmentID, Avatar = @Avatar, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy WHERE ID = @ID", new
            {
                ID = asset.ID,
                Name = asset.Name,
                State = asset.State,
                Status = asset.Status,
                Code = asset.Code,
                Location = asset.Location,
                DepartmentID = asset.DepartmentID,
                Avatar = asset.Avatar,
                ModifiedDate = asset.ModifiedDate,
                ModifiedBy = asset.ModifiedBy
            });

            return execute > 0 ? true : false;
        }

        public bool UpdateApproveBorrows(List<string> ids)
        {
            int execute = _connection.Execute(
                @"UPDATE Assets 
          SET [Status] = @Status 
          WHERE ID IN @Ids",
                new
                {
                    Ids = ids,
                    Status = (int)AssetConstants.Statuses.Borrowed
                });

            return execute == ids.Count;
        }

        public bool UpdateApprovePay(List<string> ids)
        {
            int execute = _connection.Execute(
                @"UPDATE Assets 
          SET [Status] = @Status 
          WHERE ID IN @Ids",
                new
                {
                    Ids = ids,
                    Status = (int)AssetConstants.Statuses.NotUse
                });

            return execute == ids.Count;
        }

    }
}
