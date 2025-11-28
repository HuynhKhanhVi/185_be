using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Model;
using AIDI.Model.Databases.Roles;
using Dapper;

namespace AIDI.Core.Services.Roles
{
    public interface IRoleService : IEntityService<RoleModel>
    {
        List<RoleModel> Gets(string[] ids);

        string GetRoleName(string roleID);

        string GetRoleNameByUserID(string userID);

        List<RoleModel> GetByUserID(string userId);

        string GetRoleIDByUserID(string userID);
    }

    public class RoleService : EntityService<RoleModel>, IRoleService
    {
        private readonly ICore2Context _iCore2Context;

        public RoleService(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public RoleService() { }

        public RoleService(IDbConnection db) : base(db) { }

        public List<RoleModel> Gets(string[] ids)
        {
            List<RoleModel> roleModels = _connection.Query<RoleModel>($"SELECT IsAdmin FROM Roles WHERE ID IN ({string.Join(", ", ids.Select(p => "'" + p + "'"))})").ToList();

            return roleModels;
        }

        public string GetRoleName(string roleID)
        {
            string RoleName = _connection.Query<string>("SELECT [Name] FROM Roles WHERE ID = @RoleID ", new
            {
                RoleID = roleID
            }).FirstOrDefault();

            return RoleName;
        }

        public List<RoleModel> GetByUserID(string userId)
        {
            return _connection.Query<RoleModel>($@"SELECT R.ID, R.[NAME] FROM UserConcurrentlies AS UC
                JOIN Roles AS R
                ON UC.RoleID = R.ID
                WHERE UC.UserID = @UserID
                ", new { UserID = userId }).ToList();
        }

        public string GetRoleNameByUserID(string userID) {

            return _iCore2Context.Query<string>(@"
                        SELECT Name 
                        FROM (
                            SELECT MIN(r.Level) AS MinLevel, r.ID, r.Name
                            FROM Roles r
                            JOIN UserConcurrentlies uc ON uc.RoleID = r.ID
                            WHERE uc.UserID = @UserID
                            GROUP BY r.ID, r.Name
                        ) AS Sub", new { UserID  = userID }).FirstOrDefault();
        }

        public string GetRoleIDByUserID(string userID)
        {

            return _iCore2Context.Query<string>(@"
                        SELECT ID
                        FROM (
                            SELECT MIN(r.Level) AS MinLevel, r.ID, r.Name
                            FROM Roles r
                            JOIN UserConcurrentlies uc ON uc.RoleID = r.ID
                            WHERE uc.UserID = @UserID
                            GROUP BY r.ID, r.Name
                        ) AS Sub", new { UserID = userID }).FirstOrDefault();
        }
    }
}
