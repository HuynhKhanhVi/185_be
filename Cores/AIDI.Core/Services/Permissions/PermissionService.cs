using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Config;
using AIDI.Model.Databases.Permissions;
using AIDI.Model.Databases.UserConcurrentlies;
using Dapper;

namespace AIDI.Core.Services.Permissions
{
    public interface IPermissionService : IEntityService<PermissionModel>
    {
        List<PermissionModel> GetCachePermissionByRole(List<UserConcurrentlyModel> userConcurrentlies);

        List<PermissionModel> GetCachePermissionByRole(List<string> roleIds);

        bool CheckHavePermissionByFuntionAction(IEnumerable<string> roleIds, string function, string action);

        void ClearCache(string id);

        List<PermissionsConfig> GetPermissionsByUserId(string userId);

        List<PermissionsList> GetListPermissionByRoleAndDepartment(string roleId, string departmnetId);

        bool UpdatePermission(string departmentID, string roleID, string action, string functionID, string userID);

        bool ClonePermission(string newDepartmentID, string newRoleID, string oldDepartmentID, string oldRoleID, string userID);

    }
    public class PermissionService : EntityService<PermissionModel>, IPermissionService
    {
        private readonly ICacheService _iCacheService;

        public PermissionService() { }

        public PermissionService(IDbConnection db) : base(db) { }

        public PermissionService(ICacheService iCacheService)
        {
            _iCacheService = iCacheService;
        }

        public List<PermissionModel> GetCachePermissionByRole(List<UserConcurrentlyModel> userConcurrentlies)
        {
            CacheService cacheService = new CacheService();

            List<PermissionModel> permisions;

            string roleKey = string.Format(CacheKeyConstants.User.Permission, string.Join("|", userConcurrentlies.Select(p => p.RoleID)));

            Dictionary<string, List<PermissionModel>> roleCacheKey = _iCacheService.Get<Dictionary<string, List<PermissionModel>>>(roleKey);

            if (roleCacheKey != null)
            {
                permisions = roleCacheKey.First().Value;
            }
            else
            {
                string sql = $@"SELECT F.UniqueKey AS FunctionUniqueKey, A.UniqueKey AS ActionUniqueKey, F.[Path] FROM [Permissions] AS P
                                JOIN Functions AS F
                                ON F.ID = P.FunctionID
                                JOIN Actions AS A
                                ON A.ID = P.ActionID
                                WHERE P.RoleID IN ({string.Join(", ", userConcurrentlies.Select(p => "'" + p.RoleID + "'"))})";

                permisions = _connection.Query<PermissionModel>(sql,
                    new { }).ToList();

                roleCacheKey = new Dictionary<string, List<PermissionModel>>
                {
                    { roleKey, permisions}
                };

                cacheService.Set(roleKey, roleCacheKey, CacheTimes.OneWeek);
            }

            return permisions;
        }

        public void ClearCache(string id)
        {
            string roleKey = string.Format(CacheKeyConstants.User.Permission, id);

            new CacheService().ClearStartsWith(roleKey);
        }

        public List<PermissionModel> GetCachePermissionByRole(List<string> roleIds)
        {
            CacheService cacheService = new CacheService();

            List<PermissionModel> permisions;

            string roleKey = string.Format(CacheKeyConstants.User.Permission, string.Join("|", roleIds));

            Dictionary<string, List<PermissionModel>> roleCacheKey = _iCacheService.Get<Dictionary<string, List<PermissionModel>>>(roleKey);

            if (roleCacheKey != null)
            {
                permisions = roleCacheKey.First().Value;
            }
            else
            {
                string sql = $@"SELECT DISTINCT F.UniqueKey AS FunctionUniqueKey, A.UniqueKey AS ActionUniqueKey, F.[Path] FROM [Permissions] AS P
                                JOIN Functions AS F
                                ON F.ID = P.FunctionID
                                JOIN Actions AS A
                                ON A.ID = P.ActionID
                                WHERE P.RoleID IN ({string.Join(", ", roleIds.Select(p => "'" + p + "'"))})";

                permisions = _connection.Query<PermissionModel>(sql,
                    new { }).ToList();

                roleCacheKey = new Dictionary<string, List<PermissionModel>>
                {
                    { roleKey, permisions}
                };

                cacheService.Set(roleKey, roleCacheKey, CacheTimes.OneWeek);
            }

            return permisions;
        }

        public bool CheckHavePermissionByFuntionAction(IEnumerable<string> roleIds, string function, string action)
        {
            bool check = false;

            CacheService cacheService = new CacheService();
            List<AIDI.Model.Systems.Permissions.PermissionModel> permisions;

            string roleKey = string.Format(CacheKeyConstants.User.Permission, string.Join("|", roleIds));

            Dictionary<string, List<AIDI.Model.Systems.Permissions.PermissionModel>> roleCacheKey = _iCacheService.Get<Dictionary<string, List<AIDI.Model.Systems.Permissions.PermissionModel>>>(roleKey);

            if (roleCacheKey != null)
            {
                permisions = roleCacheKey.First().Value ?? new List<AIDI.Model.Systems.Permissions.PermissionModel>();

                check = permisions.FirstOrDefault(p => p.FunctionUniqueKey == function && p.ActionUniqueKey == action) != null ? true : false;
            }
            else
            {
                string sql = $@"SELECT DISTINCT COUNT(1) FROM [Permissions] AS P
                                JOIN Functions AS F
                                ON F.ID = P.FunctionID
                                JOIN Actions AS A
                                ON A.ID = P.ActionID
                                WHERE P.RoleID IN (@RoleIDs)
								AND F.UniqueKey = @FunctionUniqueKey
								AND A.UniqueKey = @ActionUniqueKey";

                int count = _connection.Query<int>(sql,
                    new
                    {
                        RoleIDs = string.Join(", ", roleIds.Select(p => "'" + p + "'")),
                        FunctionUniqueKey = function,
                        ActionUniqueKey = action
                    }).FirstOrDefault();

                check = count > 0 ? true : false;
            }

            return check;
        }

        public List<PermissionsConfig> GetPermissionsByUserId(string userId)
        {
            List<PermissionsConfig> permissions = new List<PermissionsConfig>();
            permissions = _connection.Query<PermissionsConfig>($"exec SP_GetPermissions_By_UserID @UserID", new { UserID = userId }).ToList();
            return permissions;
        }

        public List<PermissionsList> GetListPermissionByRoleAndDepartment(string roleId, string departmnetId)
        {
            List<PermissionsList> permissionsLists = new List<PermissionsList>();
            permissionsLists = _connection.Query<PermissionsList>($"exec SP_GetPermissionsList @DepartmentID, @RoleID", new { DepartmentID = departmnetId, RoleID = roleId }).ToList();
            return permissionsLists;
        }


        public bool UpdatePermission(string departmentID, string roleID, string action, string functionID, string userID)
        {
             int excute =  _connection.Execute($@"SP_Update_Permission @DepartmentID, @RoleID, @FunctionID, @Action, @UserID",
                new
                {
                    DepartmentID = departmentID,
                    RoleID = roleID,
                    Action = action,
                    FunctionID = functionID,
                    UserID = userID
                });

            return excute > 0;
        }

        public bool ClonePermission(string newDepartmentID, string newRoleID, string oldDepartmentID, string oldRoleID, string userID)
        {
            return _connection.Execute($@"SP_ClonePermissions @OldRoleID, @OldDepartmentID, @NewRoleID, @NewDepartmentID, @UserID",
                new
                {
                    OldRoleID = oldRoleID,
                    OldDepartmentID = oldDepartmentID,
                    NewRoleID = newRoleID,
                    NewDepartmentID = newDepartmentID,
                    UserID = userID
                }) > 0;
        }
    }
}
