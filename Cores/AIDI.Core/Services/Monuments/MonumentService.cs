using AIDI.Core.Caches;
using AIDI.Core.Services.Folders;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.Model.Databases.FileData;
using AIDI.Model.Databases.Files;
using AIDI.Model.Databases.Folders;
using AIDI.Model.Databases.Monuments;
using AIDI.Model.Systems.Monuments;
using AIDI.ViewModel.Staffs;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.Monuments
{
    public interface IMonumentService : IEntityService<MonumentModel>
    {
        Tuple<List<MonumentModel>, int> GetList(int page, int pageSize, string userId, int view = (int)MonumentConstants.Views.All, int? sort = null, int? type = null);

        bool Delete(MonumentModel monumentModel, IDbTransaction iDBTransaction = null);

        bool Deletes(List<string> ids);

        MonumentModel Detail(string id);

        string Create(MonumentModel monumentModel, IDbTransaction iDBTransaction = null);

        bool Update(MonumentModel monumentModel, IDbTransaction iDBTransaction = null);

        MonumentModel Get(string id);

        List<MonumentModel> Gets(List<string> ids);

        CheckPermissionMonumentModel CheckPermission(string id, string userId);

        bool Request(MonumentModel monumentModel);

        bool Verify(MonumentModel monumentModel);

        bool Refuse(MonumentModel monumentModel);

        bool Redo(MonumentModel monumentModel);

        List<string> GetUserAtLevel(int level);

        bool Publish(MonumentModel monumentModel);
    }

    public class MonumentService : EntityService<MonumentModel>, IMonumentService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public MonumentService() { }

        public MonumentService(IDbConnection db) : base(db) { }

        public MonumentService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        public CheckPermissionMonumentModel CheckPermission(string id, string userId)
        {
            CheckPermissionMonumentModel checkPermissionMonument = _iCore2Context.Query<CheckPermissionMonumentModel>("SELECT * FROM dbo.FN_CheckPermissionMonument(@ID, @UserID)", new
            {
                ID = id,
                UserID = userId
            }).FirstOrDefault();

            return checkPermissionMonument;
        }

        public string Create(MonumentModel monumentModel, IDbTransaction iDBTransaction = null)
        {
            string id = string.IsNullOrEmpty(monumentModel.ID) ? Guid.NewGuid().ToString() : monumentModel.ID;

            int execute = _iCore2Context.ExecuteWithTransaction("INSERT INTO Monuments (ID, [Name], RecognitionDecision, [Address], YearOfConstruction, Rating, Location, TypeOfMonument, PriorityMode, CreatedDate, CreatedBy, UserID, [Status], [Description], [Type]) VALUES (@ID, @Name, @RecognitionDecision, @Address, @YearOfConstruction, @Rating, @Location, @TypeOfMonument, @PriorityMode, @CreatedDate, @CreatedBy, @UserID, @Status, @Description, @Type)", new
            {
                ID = monumentModel.ID,
                Name = monumentModel.Name,
                RecognitionDecision = monumentModel.RecognitionDecision,
                Address = monumentModel.Address,
                YearOfConstruction = monumentModel.YearOfConstruction,
                Rating = monumentModel.Rating,
                Location = monumentModel.Location,
                TypeOfMonument = monumentModel.TypeOfMonument,
                PriorityMode = monumentModel.PriorityMode,
                CreatedDate = monumentModel.CreatedDate,
                CreatedBy = monumentModel.CreatedBy,
                Status = monumentModel.Status, // isDirector = publish
                Description = monumentModel.Description,
                UserID = monumentModel.UserID,
                Type = monumentModel.Type
            }, iDBTransaction);

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public bool Delete(MonumentModel monumentModel, IDbTransaction iDBTransaction)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("UPDATE Monuments SET IsDeleted = 1, DeletedDate = @DeletedDate, DeletedBy = @DeletedBy WHERE ID = @ID", new
            {
                ID = monumentModel.ID,
                DeletedDate = monumentModel.DeletedDate,
                DeletedBy = monumentModel.DeletedBy
            }, iDBTransaction);

            if (execute <= 0)
            {
                return false;
            }

            return true;
        }

        public bool Deletes(List<string> ids)
        {
            throw new NotImplementedException();
        }

        public MonumentModel Detail(string id)
        {
            MonumentModel monumentModel = _iCore2Context.Query<MonumentModel>("SELECT * FROM Monuments WHERE ID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = id
            }).FirstOrDefault();

            return monumentModel;
        }

        public MonumentModel Get(string id)
        {
            MonumentModel monumentModel = _iCore2Context.Query<MonumentModel>("SELECT * FROM Monuments WHERE ID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = id
            }).FirstOrDefault();

            return monumentModel;
        }

        public Tuple<List<MonumentModel>, int> GetList(int page, int pageSize, string userId, int view = (int)MonumentConstants.Views.All, int? sort = null, int? type = null)
        {
            int total = _connection.Query<int>($"DECLARE @Result INT; EXEC SP_GetCountMonument @UserID, @View, @Type, @Result OUTPUT; SELECT @Result;", new
            {
                UserID = userId,
                View = view,
                Type = type
            }).FirstOrDefault();

            List<MonumentModel> monuments = _connection.Query<MonumentModel>($"EXEC SP_GetListMonument @Page, @PageSize, @UserID, @View, @Sort, @Type", new
            {
                Page = page,
                PageSize = pageSize,
                UserID = userId,
                View = view,
                Sort = sort,
                Type = type
            }).ToList();

            return new Tuple<List<MonumentModel>, int>(monuments, total);
        }

        public List<MonumentModel> Gets(List<string> ids)
        {
            throw new NotImplementedException();
        }

        public List<string> GetUserAtLevel(int level)
        {
            List<string> users = _iCore2Context.Query<string>("EXEC PROC_GetUserAtLevel @Level", new
            {
                Level = level
            }).ToList();

            return users;
        }

        public bool Publish(MonumentModel monumentModel)
        {
            int execute = _iCore2Context.Execute("UPDATE Monuments SET [Status] = @Status, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy WHERE ID = @ID", new
            {
                ID = monumentModel.ID,
                ModifiedDate = monumentModel.ModifiedDate,
                ModifiedBy = monumentModel.ModifiedBy,
                Status = (int)MonumentConstants.Statues.Published
            });

            return execute > 0;
        }

        public bool Redo(MonumentModel monumentModel)
        {
            int execute = _iCore2Context.Execute("UPDATE Monuments SET [Status] = @Status, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy WHERE ID = @ID", new
            {
                ID = monumentModel.ID,
                ModifiedDate = monumentModel.ModifiedDate,
                ModifiedBy = monumentModel.ModifiedBy,
                Status = (int)MonumentConstants.Statues.Redo
            });

            return execute > 0;
        }

        public bool Refuse(MonumentModel monumentModel)
        {
            int execute = _iCore2Context.Execute("UPDATE Monuments SET [Status] = @Status, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy WHERE ID = @ID", new
            {
                ID = monumentModel.ID,
                ModifiedDate = monumentModel.ModifiedDate,
                ModifiedBy = monumentModel.ModifiedBy,
                Status = (int)MonumentConstants.Statues.NotApproved
            });

            return execute > 0;
        }

        public bool Request(MonumentModel monumentModel)
        {
            int execute = _iCore2Context.Execute("UPDATE Monuments SET [Status] = @Status, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy WHERE ID = @ID", new
            {
                ID = monumentModel.ID,
                ModifiedDate = monumentModel.ModifiedDate,
                ModifiedBy = monumentModel.ModifiedBy,
                Status = (int)MonumentConstants.Statues.PendingApproval
            });

            return execute > 0;
        }

        public bool Update(MonumentModel monumentModel, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("UPDATE Monuments SET [Name] = @Name, RecognitionDecision = @RecognitionDecision, [Address] = @Address, YearOfConstruction = @YearOfConstruction, Rating = @Rating, Location = @Location, TypeOfMonument = @TypeOfMonument, PriorityMode = @PriorityMode, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy, Status = @Status, [Description] = @Description WHERE ID = @ID", new
            {
                ID = monumentModel.ID,
                Name = monumentModel.Name,
                RecognitionDecision = monumentModel.RecognitionDecision,
                Address = monumentModel.Address,
                YearOfConstruction = monumentModel.YearOfConstruction,
                Rating = monumentModel.Rating,
                Location = monumentModel.Location,
                TypeOfMonument = monumentModel.TypeOfMonument,
                PriorityMode = monumentModel.PriorityMode,
                ModifiedDate = monumentModel.CreatedDate,
                ModifiedBy = monumentModel.CreatedBy,
                Status = monumentModel.Status,
                Description = monumentModel.Description
            }, iDBTransaction);

            if (execute <= 0)
            {
                return false;
            }

            return true;
        }

        public bool Verify(MonumentModel monumentModel)
        {
            int execute = _iCore2Context.Execute("UPDATE Monuments SET [Status] = @Status, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy WHERE ID = @ID", new
            {
                ID = monumentModel.ID,
                ModifiedDate = monumentModel.ModifiedDate,
                ModifiedBy = monumentModel.ModifiedBy,
                Status = (int)MonumentConstants.Statues.Approved
            });

            return execute > 0;
        }
    }
}
