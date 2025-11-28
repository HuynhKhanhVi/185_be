using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Databases.FileData;
using AIDI.Model.Databases.UserConcurrentlies;
using Dapper;

namespace AIDI.Core.Services.UserConcurrentlies
{
    public interface IUserConcurrentlyService : IEntityService<UserConcurrentlyModel>
    {
        List<UserConcurrentlyModel> GetRoleByUser(string userId);

        bool Create(List<UserConcurrentlyModel> userConcurrentlies, IDbTransaction iDBTransaction = null);

        bool CreateBatch(List<UserConcurrentlyModel> userConcurrentlies, IDbTransaction iDBTransaction = null);

        bool DeleteByUser(string userId, IDbTransaction iDBTransaction = null);

        List<UserConcurrentlyModel> GetByUser(string userId);

        List<UserConcurrentlyModel> GetByDepartments(List<string> departmentIds);

        bool CheckExist(string departmentId, string userId);

        List<string> GetUsersByDepartmentIDs(List<string> departmentIds);

        List<UserConcurrentlyModel> GetByDepartmentsNotDelete(List<string> departmentIds);
    }
    public class UserConcurrentlyService : EntityService<UserConcurrentlyModel>, IUserConcurrentlyService
    {
        private readonly ICore2Context _iCore2Context;

        public UserConcurrentlyService() { }

        public UserConcurrentlyService(IDbConnection db) : base(db) { }

        public UserConcurrentlyService(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public bool CheckExist(string departmentId, string userId)
        {
            int count = _connection.Query<int>("SELECT COUNT(ID) FROM UserConcurrentlies WHERE DepartmentID = @DepartmentID AND UserID = @UserID", new
            {
                DepartmentID = departmentId,
                UserID = userId
            }).FirstOrDefault();

            return count > 0 ? true : false;
        }

        public bool Create(List<UserConcurrentlyModel> userConcurrentlies, IDbTransaction iDBTransaction = null)
        {
            int count = 0;

            for (int i = 0; i < userConcurrentlies.Count; i++)
            {
                if (!string.IsNullOrEmpty(_iCore2Context.Insert<UserConcurrentlyModel>(userConcurrentlies[i])))
                {
                    count++;
                }
            }

            return count == userConcurrentlies.Count ? true : false;
        }

        public bool CreateBatch(List<UserConcurrentlyModel> userConcurrentlies, IDbTransaction iDBTransaction = null)
        {
            if (userConcurrentlies == null || !userConcurrentlies.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("UserID", typeof(string));
            dt.Columns.Add("RoleID", typeof(string));
            dt.Columns.Add("DepartmentID", typeof(string));
            dt.Columns.Add("CreatedDate", typeof(DateTime));
            dt.Columns.Add("CreatedBy", typeof(string));
            dt.Columns.Add("OrganizationID", typeof(string));

            foreach (var user in userConcurrentlies)
            {
                dt.Rows.Add(
                    user.ID ?? Guid.NewGuid().ToString(),
                    user.UserID ?? (object)DBNull.Value,
                    user.RoleID ?? (object)DBNull.Value,
                    user.DepartmentID ?? (object)DBNull.Value,
                    user.CreatedDate ?? DateTime.Now,
                    user.CreatedBy ?? (object)DBNull.Value,
                    user.OrganizationID ?? (object)DBNull.Value
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@UserConcurrentlies", dt.AsTableValuedParameter("dbo.UserConcurrentlyType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction(
                "dbo.SP_InsertUserConcurrentlies",
                parameters,
                iDBTransaction,
                commandType: CommandType.StoredProcedure
            );

            return rowsAffected > 0;
        }


        public bool DeleteByUser(string userId, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("DELETE UserConcurrentlies WHERE UserID = @UserID", new
            {
                UserID = userId
            }, iDBTransaction);

            return execute >= 0 ? true : false;
        }

        //public List<UserConcurrentlyModel> GetByDepartments(List<string> departmentIds)
        //{
        //    List<UserConcurrentlyModel> userConcurrentlies = _connection.Query<UserConcurrentlyModel>($"SELECT UC.* FROM UserConcurrentlies UC left join Users U on U.ID = UC.UserID where isnull(U.IsDeleted,0) = 0 and u.[Status] = 1 and UC.DepartmentID in ({string.Join(", ", departmentIds.Select(p => "'" + p + "'"))})", new
        //    {

        //    }).ToList();

        //    return userConcurrentlies;
        //}

        //public List<UserConcurrentlyModel> GetByDepartmentsNotDelete(List<string> departmentIds)
        //{
        //    List<UserConcurrentlyModel> userConcurrentlies = _connection.Query<UserConcurrentlyModel>($@"
        //        select uc.* 
        //        from UserConcurrentlies uc
        //        join Users u on u.ID = uc.UserID
        //        WHERE ISNULL(u.IsDeleted, 0) = 0 and u.[Status] = 1 and uc.DepartmentID IN ({string.Join(", ", departmentIds.Select(p => "'" + p + "'"))})
        //    ", new
        //    {

        //    }).ToList();

        //    return userConcurrentlies;
        //}

        public List<UserConcurrentlyModel> GetByDepartments(List<string> departmentIds)
        {
            string sql = @"
                SELECT UC.*
                FROM UserConcurrentlies UC
                LEFT JOIN Users U ON U.ID = UC.UserID
                WHERE 
                    ISNULL(U.IsDeleted, 0) = 0
                    AND U.[Status] = 1
                    AND UC.DepartmentID IN @DepartmentIds;
            ";

            List<UserConcurrentlyModel> userConcurrentlies = _connection.Query<UserConcurrentlyModel>(
                sql,
                new
                {
                    DepartmentIds = departmentIds // ✅ Dapper tự expand (@DepartmentIds1, @DepartmentIds2, ...)
                }
            ).ToList();

            return userConcurrentlies;
        }

        public List<UserConcurrentlyModel> GetByDepartmentsNotDelete(List<string> departmentIds)
        {
            string sql = @"
                SELECT uc.*
                FROM UserConcurrentlies uc
                JOIN Users u ON u.ID = uc.UserID
                WHERE 
                    ISNULL(u.IsDeleted, 0) = 0
                    AND u.[Status] = 1
                    AND uc.DepartmentID IN @DepartmentIds;
            ";

            List<UserConcurrentlyModel> userConcurrentlies = _connection.Query<UserConcurrentlyModel>(
                sql,
                new
                {
                    DepartmentIds = departmentIds
                }
            ).ToList();

            return userConcurrentlies;
        }


        public List<UserConcurrentlyModel> GetByUser(string userId)
        {
            List<UserConcurrentlyModel> userConcurrentlies = _connection.Query<UserConcurrentlyModel>("SELECT R.[Name] as RoleName , D.[Name] as DepartmentName , O.[Name] as OrganizationName , U.* FROM UserConcurrentlies U with(nolock) left join Roles R with(nolock) on R.ID = U.RoleID  left join Departments D with(nolock) on D.ID = U.DepartmentID left join Organizations O with(nolock) on O.ID = U.OrganizationID WHERE U.UserID = @UserID", new
            {
                UserID = userId
            }).ToList();

            return userConcurrentlies;
        }

        public List<UserConcurrentlyModel> GetRoleByUser(string userId)
        {
            List<UserConcurrentlyModel> roles;

            string sql = $@"SELECT DISTINCT UC.RoleID, R.IsAdmin FROM UserConcurrentlies AS UC
                            JOIN Roles AS R
                            ON R.ID = UC.RoleID
                            WHERE UC.UserID = @UserID";

            roles = _connection.Query<UserConcurrentlyModel>(sql,
                new { UserID = userId }).ToList();

            return roles;
        }

        public List<string> GetUsersByDepartmentIDs(List<string> departmentIds)
        {
            List<string> userIds = _connection.Query<string>("SELECT DISTINCT UserID FROM UserConcurrentlies WHERE DepartmentID IN @DepartmentIDs", new
            {
                DepartmentIDs = departmentIds
            }).ToList();

            return userIds;
        }
    }
}
