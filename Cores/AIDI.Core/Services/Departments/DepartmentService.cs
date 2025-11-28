using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Databases.Departments;
using AIDI.Model.Databases.Districts;
using AIDI.Model.Databases.Provinces;
using AIDI.Model.Systems.Permissions;
using AIDI.Model.Systems.UserConcurrentlies;
using Dapper;

namespace AIDI.Core.Services.Departments
{
    public interface IDepartmentService : IEntityService<DepartmentModel>
    {
        bool CheckExist(string id);

        List<DepartmentModel> GetListDropdown_FilterFolder();

        List<DepartmentModel> GetListDepartments();

        string GetDepartmentIDPOAD();
    }

    public class DepartmentService : EntityService<DepartmentModel>, IDepartmentService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public DepartmentService() { }

        public DepartmentService(IDbConnection db) : base(db) { }

        public DepartmentService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        public bool CheckExist(string id)
        {
            int count = _connection.Query<int>("SELECT COUNT(ID) FROM Departments WHERE ID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = id
            }).FirstOrDefault();

            return count > 0 ? true : false;
        }

        public List<DepartmentModel> GetListDepartments()
        {
            List<DepartmentModel> departmentModel = _connection.Query<DepartmentModel>("SELECT * FROM Departments WHERE ISNULL(IsDeleted, 0) = 0").ToList(); 
            return departmentModel;
        }

        public List<DepartmentModel> GetListDropdown_FilterFolder()
        {
            List<DepartmentModel> departments = _connection.Query<DepartmentModel>("SELECT * FROM Departments WHERE ISNULL(IsDeleted, 0) = 0").ToList();

            return departments;
        }

        public string GetDepartmentIDPOAD()
        {
            return _iCore2Context.Query<string>(@"select top 1 ID from Departments where IsPOAD = 1 and isnull(IsDeleted,0) = 0
                    ").FirstOrDefault();
        }
    }
}
