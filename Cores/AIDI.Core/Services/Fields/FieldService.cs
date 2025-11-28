using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Databases.Districts;
using AIDI.Model.Databases.Fields;
using AIDI.Model.Databases.Provinces;
using AIDI.Model.Systems.Permissions;
using AIDI.Model.Systems.UserConcurrentlies;
using Dapper;

namespace AIDI.Core.Services.Fields
{
    public interface IFieldService : IEntityService<FieldModel>
    {
        List<FieldModel> GetList();

        List<FieldModel> GetListDropdown();
    }
    public class FieldService : EntityService<FieldModel>, IFieldService
    {
        private readonly ICacheService _iCacheService;

        public FieldService() { }

        public FieldService(IDbConnection db) : base(db) { }

        public FieldService(ICacheService iCacheService)
        {
            _iCacheService = iCacheService;
        }

        public List<FieldModel> GetList()
        {
            List<FieldModel> fields = _connection.Query<FieldModel>("EXEC SP_GetListField", new
            {
                
            }).ToList();

            return fields;
        }

        public List<FieldModel> GetListDropdown()
        {
            List<FieldModel> fields = _connection.Query<FieldModel>("EXEC SP_GetListFieldDropdown", new
            {

            }).ToList();

            return fields;
        }
    }
}
