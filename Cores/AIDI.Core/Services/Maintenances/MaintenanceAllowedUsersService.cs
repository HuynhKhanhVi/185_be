using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.Maintenances;
using AIDI.Model.Databases.Users;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.Maintenances
{
    public interface IMaintenanceAllowdUsersService
    {
        bool Create (List<string> userIds, string createdBy, IDbTransaction transaction);

        List<UserModel> listUsers();
        List<MaintenanceAllowedUsersModel> getListAllowed();
        bool AllowedUserMaintenanceById(string userId);
        MaintenanceAllowedUsersModel GetAllowedById(string userId);
    }
    public class MaintenanceAllowedUsersService : IMaintenanceAllowdUsersService
    {
        private readonly ICore2Context _iCore2Context;
        public MaintenanceAllowedUsersService(
            ICore2Context iCore2Context
        ) {
            _iCore2Context = iCore2Context;
        }

        public bool Create(List<string> userIds, string createdBy, IDbTransaction transaction)
        {
            string csvUserIds = string.Join(",", userIds);

            int execute = _iCore2Context.ExecuteWithTransaction($@"
                INSERT INTO MaintenanceAllowedUsers (ID, UserID, CreatedBy, CreatedDate)
                    SELECT NEWID(), value, @CreatedBy, GETDATE()
                    FROM STRING_SPLIT(@UserIDs, ',');
            ", new 
            {
                CreatedBy = createdBy,
                UserIDs = csvUserIds,
            }, transaction);

            return execute > 0;
        }

        public bool AllowedUserMaintenanceById(string userId)
        {
            MaintenanceAllowedUsersModel data = _iCore2Context.Query<MaintenanceAllowedUsersModel>($@"SELECT * FROM MaintenanceAllowedUsers WHERE UserID = @UserID", new {
                UserID = userId
        }).FirstOrDefault();

            return data != null;
        }

        public MaintenanceAllowedUsersModel GetAllowedById(string userId)
        {
            MaintenanceAllowedUsersModel data = _iCore2Context.Query<MaintenanceAllowedUsersModel>($@"SELECT * FROM MaintenanceAllowedUsers WHERE UserID = @UserID", new
            {
                UserID = userId
            }).FirstOrDefault();

            return data;
        }

        public List<UserModel> listUsers()
        {
            List<UserModel> data = _iCore2Context.Query<UserModel>(
                $@"
                   SELECT U.ID,
                    U.FullName,
                    U.UserName,
                    SF.[File] AS Avatar,
                    (
                        SELECT D.[Name]
                        FROM UserConcurrentlies UC
                        JOIN Departments D ON D.ID = UC.DepartmentID
                        WHERE UC.UserID = U.ID 
                          AND D.ID IS NOT NULL
                        FOR JSON PATH
                    ) AS Departments,
                    (
                        SELECT R.[Name]
                        FROM UserConcurrentlies UC
                        JOIN Roles R ON R.ID = UC.RoleID
                        WHERE UC.UserID = U.ID 
                          AND R.ID IS NOT NULL
                        GROUP BY R.[Name]
                        FOR JSON PATH
                    ) AS Roles 
                    FROM MaintenanceAllowedUsers AS M
                    JOIN Users AS U ON U.ID = M.UserID                    
                    JOIN Staffs AS S ON U.ID = S.UserID
                    JOIN (
                        SELECT SF1.*
                        FROM StaffFiles SF1
                        WHERE SF1.TypeFile = 0 
                          AND ISNULL(SF1.IsDeleted, 0) = 0
                    ) SF ON SF.StaffID = S.ID
                    WHERE ISNULL(U.IsDeleted, 0) = 0
                "
            ).ToList();

            return data;
        }

        public List<MaintenanceAllowedUsersModel> getListAllowed()
        {
            List<MaintenanceAllowedUsersModel> data = _iCore2Context.Query<MaintenanceAllowedUsersModel>($@"SELECT * FROM MaintenanceAllowedUsers").ToList();

            return data;
        }
    }
}