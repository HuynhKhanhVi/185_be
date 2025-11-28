using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.JS.Websites.Menu;
using AIDI.Model.Databases.MenuManagements;
using Dapper;
using System.Collections.Generic;
using System.Linq;

namespace AIDI.Core.Services.Websites
{
    public interface IMenuManagementsService : IEntityService<MenuManagementsModel>
    {
        bool Create(MenuManagementsModel model);

        List<MenuManagementsModel> GetMenuManagements(string searchKey, int sortType);

        List<MenuManagementsModel> GetListMenu();

        bool Update(MenuManagementsModel model);

        MenuManagementsModel GetById(string id);

        bool DeleteMultiple(List<string> menuIds);

        bool ChangeActive(string menuId, bool isActive, string userId);
    }
    public class MenuManagementsService : EntityService<MenuManagementsModel>, IMenuManagementsService
    {
        private readonly ICore2Context _iCore2Context;
        public MenuManagementsService(ICore2Context iCore2Context) 
        {
            _iCore2Context = iCore2Context;
        }

        public bool Create(MenuManagementsModel model)
        {
            int exec = _iCore2Context.Execute($@"
                INSERT INTO MenuManagements (ID, Title, IsActive, Link)
                VALUES (@ID, @Title, @IsActive, @Link)
            ", new
            {
                ID = model.ID,
                Title = model.Title,
                IsActive = model.IsActive,
                Link = model.Link,
            });

            return exec > 0;
        }

        public bool Update(MenuManagementsModel model)
        {
            int exec = _iCore2Context.Execute($@"
                UPDATE MenuManagements
                SET 
                    Title = @Title,
                    Link = @Link,
                    IsActive = @IsActive
                WHERE ID = @ID;

            ", new
            {
                ID = model.ID,
                Title = model.Title,
                IsActive = model.IsActive,
                Link = model.Link,
            });

            return exec > 0;
        }

        public List<MenuManagementsModel> GetMenuManagements(string searchKey, int sortType)
        {
            List<MenuManagementsModel> result = _iCore2Context.Query<MenuManagementsModel>(
                $@"EXEC SP_GetMenus @Search, @SortType", new { Search = searchKey, SortType = sortType }
            ).ToList();

            return result;
        }

        public List<MenuManagementsModel> GetListMenu()
        {
            List<MenuManagementsModel> data = _iCore2Context.Query<MenuManagementsModel>(@$"
                SELECT * FROM MenuManagements WHERE IsActive = 1 AND ISNULL(IsDeleted, 0) = 0
            ").ToList();

            return data;
        }

        public MenuManagementsModel GetById(string id)
        {
            MenuManagementsModel data = _iCore2Context.Query<MenuManagementsModel>(
               $@"SELECT * FROM MenuManagements WHERE ID = @ID", new {ID = id}
            ).FirstOrDefault();

            return data;
        }

        //public bool DeleteMultiple(List<string> menuIds)
        //{
        //    var idsStr = string.Join(", ", menuIds.Select(id => $"'{id}'"));
        //    int exec = _iCore2Context.Execute($@"
        //        UPDATE MenuManagements
        //            SET IsDeleted = 1
        //            WHERE ID IN ({idsStr});

        //    ");
        //    return exec > 0;
        //}

        public bool DeleteMultiple(List<string> menuIds)
        {
            string sql = @"
                UPDATE MenuManagements
                SET IsDeleted = 1
                WHERE ID IN @Ids;
            ";

            int exec = _iCore2Context.Execute(sql, new
            {
                Ids = menuIds  
            });

            return exec > 0;
        }


        public bool ChangeActive(string menuId, bool isActive, string userId)
        {
            int exec = _iCore2Context.Execute($@"
               UPDATE MenuManagements
                SET
                    IsActive = @IsActive,
                    UpdatedDate = GETDATE(),
                    UpdatedBy = @UserID
                WHERE ID = @ID;

            ", new
            {
                IsActive = !isActive,
                ID = menuId,
                UserID = userId
            });

            return exec > 0;
        }
    }

    public class MenuManagementsServiceResult
    {
        public ViewCountMenuJS counts {  get; set; }
        public IEnumerable<MenuManagementsModel> data { get; set; }
    }
}