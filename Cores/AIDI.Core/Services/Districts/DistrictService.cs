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
using AIDI.Model.Systems.Permissions;
using AIDI.Model.Systems.UserConcurrentlies;
using Dapper;

namespace AIDI.Core.Services.Provinces
{
    public interface IDistrictService : IEntityService<DistrictModel>
    {
        bool CheckExist(string id);
    }
    public class DistrictService : EntityService<DistrictModel>, IDistrictService
    {
        private readonly ICacheService _iCacheService;

        public DistrictService() { }

        public DistrictService(IDbConnection db) : base(db) { }

        public DistrictService(ICacheService iCacheService)
        {
            _iCacheService = iCacheService;
        }

        public bool CheckExist(string id)
        {
            int exist = _connection.Query<int>("SELECT 1 FROM Districts WHERE ID = @ID AND ISNULL(IsDisabled, 0) = 0", new
            {
                ID = id
            }).FirstOrDefault();

            return exist > 0 ? true : false;
        }
    }
}
