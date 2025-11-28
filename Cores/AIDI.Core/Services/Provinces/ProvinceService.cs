using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Databases.Provinces;
using AIDI.Model.Systems.Permissions;
using AIDI.Model.Systems.UserConcurrentlies;
using Dapper;

namespace AIDI.Core.Services.Provinces
{
    public interface IProvinceService : IEntityService<ProvinceModel>
    {
        bool CheckExist(string id);
    }
    public class ProvinceService : EntityService<ProvinceModel>, IProvinceService
    {
        private readonly ICacheService _iCacheService;

        public ProvinceService() { }

        public ProvinceService(IDbConnection db) : base(db) { }

        public ProvinceService(ICacheService iCacheService)
        {
            _iCacheService = iCacheService;
        }

        public bool CheckExist(string id)
        {
            int exist = _connection.Query<int>("SELECT 1 FROM Provinces WHERE ID = @ID AND ISNULL(IsDisabled, 0) = 0", new
            {
                ID = id
            }).FirstOrDefault();

            return exist > 0 ? true : false;
        }
    }
}
