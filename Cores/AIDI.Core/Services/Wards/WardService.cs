using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Databases.Districts;
using AIDI.Model.Databases.Provinces;
using AIDI.Model.Databases.Wards;
using AIDI.Model.Systems.Permissions;
using AIDI.Model.Systems.UserConcurrentlies;
using Dapper;

namespace AIDI.Core.Services.Provinces
{
    public interface IWardService : IEntityService<WardModel>
    {
        bool CheckExist(string id);
    }

    public class WardService : EntityService<WardModel>, IWardService
    {
        private readonly ICacheService _iCacheService;

        public WardService() { }

        public WardService(IDbConnection db) : base(db) { }

        public WardService(ICacheService iCacheService)
        {
            _iCacheService = iCacheService;
        }

        public bool CheckExist(string id)
        {
            int exist = _connection.Query<int>("SELECT 1 FROM Wards WHERE ID = @ID AND ISNULL(IsDisabled, 0) = 0", new
            {
                ID = id
            }).FirstOrDefault();

            return exist > 0 ? true : false;
        }
    }
}
