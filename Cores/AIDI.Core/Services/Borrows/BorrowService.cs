using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.Model.Databases.Borrows;
using AIDI.Model.Databases.Departments;
using AIDI.Model.Databases.Districts;
using AIDI.Model.Databases.Provinces;
using AIDI.Model.Systems.Permissions;
using AIDI.Model.Systems.UserConcurrentlies;
using Dapper;

namespace AIDI.Core.Services.Departments
{
    public interface IBorrowService : IEntityService<BorrowModel>
    {
        string Create(BorrowModel borrow);

        Tuple<List<BorrowModel>, int> GetList(int page, int pageSize, string userId, string keyword);

        BorrowModel Get(string id);

        bool UpdateApproveBorrow(string id);

        bool UpdateRefuseBorrow(string id);

        bool UpdatePay(string id);

        bool UpdateApprovePay(string id);

        bool UpdateRefusePay(string id);
    }

    public class BorrowService : EntityService<BorrowModel>, IBorrowService
    {
        private readonly ICacheService _iCacheService;

        public BorrowService() { }

        public BorrowService(IDbConnection db) : base(db) { }

        public BorrowService(ICacheService iCacheService)
        {
            _iCacheService = iCacheService;
        }

        public string Create(BorrowModel borrow)
        {
            string id = string.IsNullOrEmpty(borrow.ID) ? Guid.NewGuid().ToString() : borrow.ID;

            int execute = _connection.Execute("INSERT INTO Borrows (ID, [Status], UserBorrowID, RequestedDate, CreatedDate, CreatedBy, DepartmentID, UserID, [Type], ModifiedDate, ModifiedBy) VALUES (@ID, @Status, @UserBorrowID, @RequestedDate, @CreatedDate, @CreatedBy, @DepartmentID, @UserID, @Type, @ModifiedDate, @ModifiedBy)", new
            {
                ID = borrow.ID,
                Status = borrow.Status,
                UserBorrowID = borrow.UserBorrowID,
                RequestedDate = borrow.RequestedDate,
                CreatedDate = borrow.CreatedDate,
                CreatedBy = borrow.CreatedBy,
                DepartmentID = borrow.DepartmentID,
                UserID = borrow.UserID,
                Type = borrow.Type,
                ModifiedDate = borrow.ModifiedDate,
                ModifiedBy = borrow.ModifiedBy,
            });

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public BorrowModel Get(string id)
        {
            BorrowModel borrow = _connection.Query<BorrowModel>("SELECT * FROM Borrows WHERE ID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = id
            }).FirstOrDefault();

            return borrow;
        }

        public Tuple<List<BorrowModel>, int> GetList(int page, int pageSize, string userId, string keyword)
        {
            string newKeyword = StringHelper.RemoveSign4VietnameseString(keyword).ToLower().Trim();

            int total = _connection.Query<int>($"DECLARE @Result INT; EXEC SP_GetCountBorrow @UserID, @Keyword, @Result OUTPUT; SELECT @Result;", new
            {
                Keyword = newKeyword
            }).FirstOrDefault();

            List<BorrowModel> borrows = _connection.Query<BorrowModel>("EXEC SP_GetListBorrow @Page, @PageSize, @UserID, @Keyword", new
            {
                Page = page,
                PageSize = pageSize, 
                UserID = userId,
                Keyword = newKeyword
            }).ToList();

            return new Tuple<List<BorrowModel>, int>(borrows, total);
        }

        public bool UpdateApproveBorrow(string id)
        {
            int execute = _connection.Execute("UPDATE Borrows SET [Status] = @Status, ModifiedDate = @ModifiedDate WHERE ID = @ID", new
            {
                ID = id,
                Status = (int)BorrowConstants.Statuses.Borrowing,
                ModifiedDate = DateTime.Now
            });

            return execute > 0 ? true : false;
        }

        public bool UpdateApprovePay(string id)
        {
            int execute = _connection.Execute("UPDATE Borrows SET ModifiedDate = @ModifiedDate WHERE ID = @ID", new
            {
                ID = id,
                ModifiedDate = DateTime.Now
            });

            return execute > 0 ? true : false;
        }

        public bool UpdatePay(string id)
        {
            int execute = _connection.Execute("UPDATE Borrows SET ModifiedDate = @ModifiedDate WHERE ID = @ID", new
            {
                ID = id,
                ModifiedDate = DateTime.Now
            });

            return execute > 0 ? true : false;
        }

        public bool UpdateRefuseBorrow(string id)
        {
            int execute = _connection.Execute("UPDATE Borrows SET ModifiedDate = @ModifiedDate WHERE ID = @ID", new
            {
                ID = id,
                ModifiedDate = DateTime.Now
            });

            return execute > 0 ? true : false;
        }

        public bool UpdateRefusePay(string id)
        {
            int execute = _connection.Execute("UPDATE Borrows SET ModifiedDate = @ModifiedDate WHERE ID = @ID", new
            {
                ID = id,
                ModifiedDate = DateTime.Now
            });

            return execute > 0 ? true : false;
        }
    }
}
