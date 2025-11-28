using AIDI.Core.Caches;
using AIDI.Dapper.Interfaces;
using AIDI.Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AIDI.Model.Databases.Staffs;
using Dapper;
using AIDI.ViewModel.Staffs;
using AIDI.Helpers;
using AIDI.Model.Databases.Roles;
using AIDI.Model.Databases.Users;

namespace AIDI.Core.Services.Staffs
{
    public interface IStaffService : IEntityService<StaffModel>
    {
        string Create(StaffModel staffModel, IDbTransaction iDBTransaction = null);

        bool Delete(string id, string userId);

        bool UpdateUserID(string id, string userId);

        Tuple<List<StaffViewModel>, int> GetList(int page, int pageSize, string keyword);

        StaffViewModel GetDetail(string id);

        StaffViewModel GetDetailByUser(string userId);

        bool Update(StaffModel staffModel, IDbTransaction iDBTransaction = null);

        Role GetRoleInfoByUserID(string userID);

        List<string> GetGmailsByUserIDs(List<string> userIds);

        string GetUserIDByStaffID(string staffID);

        string GetAvatarByUserID(string userID);

        List<StaffModel> GetListDropdown_FilterFolder();

        List<string> GetUserIDs();

        StaffModel CheckStaffByEmail(string email);
    }

    public class StaffService : EntityService<StaffModel>, IStaffService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public StaffService() { }

        public StaffService(IDbConnection db) : base(db) { }

        public StaffService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        public Tuple<List<StaffViewModel>, int> GetList(int page, int pageSize, string keyword)
        {
            string newKeyword = StringHelper.RemoveSign4VietnameseString(keyword).ToLower().Trim();

            int total = _connection.Query<int>($"DECLARE @Result INT; EXEC SP_GetCountStaff @Keyword, @Result OUTPUT; SELECT @Result;", new
            {
                Keyword = newKeyword
            }).FirstOrDefault();

            List<StaffViewModel> staffs = _connection.Query<StaffViewModel>($"EXEC SP_GetListStaff @Page, @PageSize, @Keyword", new
            {
                Page = page,
                PageSize = pageSize,
                Keyword = newKeyword
            }).ToList();

            return new Tuple<List<StaffViewModel>, int>(staffs, total);
        }

        public string Create(StaffModel staffModel, IDbTransaction iDBTransaction = null)
        {
            string id = string.IsNullOrEmpty(staffModel.ID) ? Guid.NewGuid().ToString() : staffModel.ID;

            int execute = _iCore2Context.ExecuteWithTransaction("INSERT INTO Staffs (ID, FirstName, LastName, PhoneNumber, Email, Avatar, ProvinceID, DistrictID, WardID, Address, UserID, CreatedDate, CreatedBy, Stamp, Sign, SignEncrypted, StampEncrypted) VALUES (@ID, @FirstName, @LastName, @PhoneNumber, @Email, @Avatar, @ProvinceID, @DistrictID, @WardID, @Address, @UserID, @CreatedDate, @CreatedBy, @Stamp, @Sign, @SignEncrypted, @StampEncrypted)", new
            {
                ID = id,
                FirstName = staffModel.FirstName,
                LastName = staffModel.LastName,
                PhoneNumber = staffModel.PhoneNumber,
                Email = staffModel.Email,
                Avatar = staffModel.Avatar,
                ProvinceID = staffModel.ProvinceID,
                DistrictID = staffModel.DistrictID,
                WardID = staffModel.WardID,
                Address = staffModel.Address,
                UserID = staffModel.UserID,
                CreatedDate = staffModel.CreatedDate,
                CreatedBy = staffModel.CreatedBy,
                Stamp = staffModel.Stamp,
                Sign = staffModel.Sign,
                SignEncrypted = staffModel.SignEncrypted,
                StampEncrypted = staffModel.StampEncrypted
            }, iDBTransaction);

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public bool Delete(string id, string userId)
        {
            int execute = _connection.Execute("UPDATE Users SET IsDeleted = 1, DeletedDate = @DeletedDate, @DeletedBy = @DeletedBy WHERE ID = (SELECT S.UserID FROM Staffs AS S WHERE S.ID = @ID)", new
            {
                ID = id,
                DeletedDate = DateTime.Now,
                DeletedBy = userId
            });

            return execute > 0 ? true : false;
        }

        public bool UpdateUserID(string id, string userId)
        {
            int execute = _connection.Execute("UPDATE Staffs SET UserID = @UserID WHERE ID = @ID", new
            {
                UserID = userId,
                ID = id
            });

            return execute > 0 ? true : false;
        }

        public StaffViewModel GetDetail(string id)
        {
            StaffViewModel staff = _connection.Query<StaffViewModel>(@"
                SELECT U.Status, U.UserName, U.FullName, P.[Name] as ProvinceName, D.[Name] as DistrictName, W.[Name] as WardName, S.* ,
                (
                        SELECT 
                            sf.*
                        FROM StaffFiles sf
                        WHERE sf.StaffID = s.ID AND ISNULL(sf.IsDeleted ,0) = 0
                        FOR JSON PATH
                    ) AS StaffFiles
                FROM Staffs AS S 
                JOIN Users AS U ON U.ID = S.UserID 
                left join Provinces P on P.ID = S.ProvinceID 
                left join Districts D on D.ID = S.DistrictID 
                left join Wards W on W.ID = S.WardID 
                WHERE ISNULL(U.IsDeleted, 0) = 0 
	                AND S.ID =  @ID",
                    new
                    {
                        ID = id
                    }).FirstOrDefault();

            return staff;
        }

        public StaffViewModel GetDetailByUser(string userId)
        {
            StaffViewModel staff = _connection.Query<StaffViewModel>(@"
            SELECT U.Status, U.UserName, U.FullName, S.*, (
                SELECT 
                    sf.*
                FROM StaffFiles sf
                WHERE sf.StaffID = s.ID AND ISNULL(sf.IsDeleted ,0) = 0
                FOR JSON PATH
            ) AS StaffFiles FROM Staffs AS S JOIN Users AS U ON U.ID = S.UserID WHERE ISNULL(U.IsDeleted, 0) = 0 AND U.ID = @UserID", new
                    {
                        UserID = userId
                    }).FirstOrDefault();

            return staff;
        }

        public bool Update(StaffModel staffModel, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("UPDATE Staffs SET FirstName = @FirstName, LastName = @LastName, PhoneNumber = @PhoneNumber, Email = @Email, Avatar = @Avatar, ProvinceID = @ProvinceID, DistrictID = @DistrictID, WardID = @WardID, Address = @Address, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy, Stamp = @Stamp, Sign = @Sign, SignEncrypted = @SignEncrypted, StampEncrypted = @StampEncrypted WHERE ID = @ID", new
            {
                ID = staffModel.ID,
                FirstName = staffModel.FirstName,
                LastName = staffModel.LastName,
                PhoneNumber = staffModel.PhoneNumber,
                Email = staffModel.Email,
                Avatar = staffModel.Avatar,
                ProvinceID = staffModel.ProvinceID,
                DistrictID = staffModel.DistrictID,
                WardID = staffModel.WardID,
                Address = staffModel.Address,
                ModifiedDate = staffModel.ModifiedDate,
                ModifiedBy = staffModel.ModifiedBy,
                Stamp = staffModel.Stamp,
                Sign = staffModel.Sign,
                SignEncrypted = staffModel.SignEncrypted,
                StampEncrypted = staffModel.StampEncrypted
            }, iDBTransaction);

            return execute > 0 ? true : false;
        }

        public Role GetRoleInfoByUserID(string userID)
        {
            Role roleInfo = _connection.Query<Role>(@"
            SELECT TOP 1 U.ID, U.FullName, R.Name AS RoleName, R.Level, R.CanAssignTask, R.CanReceiveTask, R.IsDirector, R.IsViceDirector, D.IsPOAD 
            FROM UserConcurrentlies UC WITH (NOLOCK) 
            left JOIN Roles R WITH (NOLOCK) ON R.ID = UC.RoleID 
            left JOIN Users U WITH (NOLOCK) ON U.ID = UC.UserID 
            left JOIN Departments D  WITH (NOLOCK) ON D.ID = UC.DepartmentID 
            WHERE UC.UserID = @userID 
            ORDER BY R.Level ASC, D.IsPOAD desc", new
            {
                userID = userID
            }).FirstOrDefault();
            return roleInfo;
        }

        public List<string> GetGmailsByUserIDs(List<string> userIds)
        {
            List<string> gmails = _connection.Query<string>("SELECT DISTINCT Email FROM Staffs WHERE UserID IN @UserIDs", new
            {
                UserIDs = userIds
            }).ToList();

            return gmails;
        }

        public string GetUserIDByStaffID(string staffID)
        {
            return _connection.Query<string>("SELECT UserID FROM Staffs WHERE ID = @StaffID", 
                new { StaffID = staffID }).FirstOrDefault();
        }

        public string GetAvatarByUserID(string userID)
        {
            string avatar = _connection.Query<string>(@"select SF.[File] from Staffs S 
                    LEFT JOIN StaffFiles SF (NOLOCK) ON S.ID = SF.StaffID AND SF.TypeFile = 0 AND ISNULL(SF.IsDeleted, 0) = 0 
                    where S.UserID = @UserID", new
            {
                UserID = userID
            }).FirstOrDefault();

            return avatar;
        }

        public List<StaffModel> GetListDropdown_FilterFolder()
        {
            List<StaffModel> users = _iCore2Context.Query<StaffModel>("SELECT S.ID, (S.FirstName + ' ' + S.LastName) AS FullName, U.ID AS UserID FROM [185_IDS].dbo.Users AS U LEFT JOIN Staffs AS S ON U.ID = S.UserID WHERE ISNULL(U.IsEnabled, 0) = 1").ToList();

            return users;
        }

        public List<string> GetUserIDs()
        {
            List<string> userIds = _iCore2Context.Query<string>("SELECT S.UserID FROM Staffs AS S LEFT JOIN [185_IDS].dbo.Users AS U ON S.UserID = U.ID WHERE IsEnabled = 1").ToList();

            return userIds;
        }

        public StaffModel CheckStaffByEmail(string email)
        {
            StaffModel data = _iCore2Context.Query<StaffModel>($@"SELECT * FROM Staffs WHERE Email = @Email", new {Email = email}).FirstOrDefault();

            return data;
        }
    }
}
