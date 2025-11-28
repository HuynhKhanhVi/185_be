using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.JS.Websites.Menu;
using AIDI.Model.Databases.MenuManagements;
using AIDI.Model.Databases.News;
using AIDI.Model.Databases.NewsFile;
using AIDI.Model.Databases.WebSitePages;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using static Google.Protobuf.Reflection.SourceCodeInfo.Types;

namespace AIDI.Core.Services.Websites
{
    public interface INewManagementsService : IEntityService<WebSitePagesModel>
    {
        bool Create(WebSitePagesModel model);
        //List<MenuManagementsModel> GetMenuManagements(string searchKey, int sortType);
        List<WebSitePagesModel> GetListWebSitePages();
        List<NewModel> GetNews(string searchKey, int sortType);
        bool CreateNews(NewModel model, IDbTransaction dbTransaction = null);
        bool updateNews(NewModel model, IDbTransaction dbTransaction = null);
        bool CreateBatch(List<NewsFileModel> newFileModels, IDbTransaction iDBTransaction = null, string taskResultID = null);
        NewModel GetById(string id);
        NewModel GetDetailById(string id);
        // bool Update(MenuManagementsModel model);
        bool DeleteBatch(List<string> newFileIds, IDbTransaction iDBTransaction = null);
        bool DeleteMultiple(List<string> newsIds);
        bool ChangeActive(string newID, bool isActive);
    }
    public class NewManagementsService : EntityService<WebSitePagesModel>, INewManagementsService
    {
        private readonly ICore2Context _iCore2Context;
        public NewManagementsService(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public bool Create(WebSitePagesModel model)
        {
            int exec = _iCore2Context.Execute($@"
                INSERT INTO WebSitePages (TitlePage, CreatedDate, [Key])
                VALUES (@TitlePage, GETDATE(), @Key)
            ", new
            {
                TitlePage = model.TitlePage,
                Key = model.Key,
            });

            return exec > 0;
        }

        public List<WebSitePagesModel> GetListWebSitePages()
        {
            List<WebSitePagesModel> result = _iCore2Context.Query<WebSitePagesModel>(
               $@"SELECT * FROM WebSitePages WHERE ISNULL(IsDeleted, 0) = 0", new {  }
           ).ToList();

          return result;
        }

        public List<NewModel> GetNews(string searchKey, int sortType)
        {
            List<NewModel> result = _iCore2Context.Query<NewModel>(
                $@"EXEC SP_GetNews @Search, @SortType", new { Search = searchKey, SortType = sortType }
            ).ToList();

            return result;
        }

        public NewModel GetById(string id)
        {
            NewModel data = _iCore2Context.Query<NewModel>(
               $@"SELECT * FROM News WHERE ID = @ID", new { ID = id }
            ).FirstOrDefault();

            return data;
        }

        public NewModel GetDetailById(string id)
        {
            NewModel data = _iCore2Context.Query<NewModel>(
               $@"exec SP_GetDetaiID @ID", new { ID = id }
            ).FirstOrDefault();

            return data;
        }

        public bool CreateNews(NewModel model, IDbTransaction dbTransaction)
        {
            int exec = _iCore2Context.ExecuteWithTransaction($@"
               INSERT INTO News (ID, Title, WebsitePageId, PublicationTime, [Location], Content, CreatedBy, IsActive, Status)
                values (@ID, @Title, @WebsitePageId, @PublicationTime, @Location, @Content, @CreatedBy, @IsActive, @Status)
            ", new
            {
                ID = model.ID,
                Title = model.Title,
                WebsitePageId = model.WebsitePageId,
                PublicationTime = model.PublicationTime,
                Location = model.Location,
                Content = model.Content,
                createdBy = model.CreatedBy,
                isACtive = model.IsActive,
                Status = model.Status
            },dbTransaction);

            return exec > 0;
        }

        public bool updateNews(NewModel model, IDbTransaction dbTransaction)
        {
            int exec = _iCore2Context.ExecuteWithTransaction($@"
               UPDATE News Set Title = @Title, WebsitePageId = @WebsitePageId, PublicationTime = @PublicationTime, [Location] = @Location, Content = @Content, [Status] = @Status, CreatedBy = @CreatedBy, IsActive = @IsActive
               WHERE ID = @ID
            ", new
            {
                ID = model.ID,
                Title = model.Title,
                WebsitePageId = model.WebsitePageId,
                PublicationTime = model.PublicationTime,
                Location = model.Location,
                Content = model.Content,
                createdBy = model.CreatedBy,
                isACtive = model.IsActive,
                Status = model.Status
            }, dbTransaction);

            return exec > 0;
        }


        public bool CreateBatch(List<NewsFileModel> newFileModels, IDbTransaction iDBTransaction = null, string taskResultID = null)
        {
            if (newFileModels == null || !newFileModels.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("File", typeof(string));
            dt.Columns.Add("FileName", typeof(string));
            dt.Columns.Add("CreatedDate", typeof(DateTime));
            dt.Columns.Add("CreatedBy", typeof(string));
            dt.Columns.Add("NewsID", typeof(string));
            dt.Columns.Add("Extension", typeof(string));
            dt.Columns.Add("Size", typeof(decimal));
            dt.Columns.Add("IsDeleted", typeof(bool));
            dt.Columns.Add("Type", typeof(int));
            dt.Columns.Add("IsShare", typeof(bool));

            foreach (var file in newFileModels)
            {
                dt.Rows.Add(
                    file.ID ?? Guid.NewGuid().ToString(),
                    file.File ?? (object)DBNull.Value,
                    file.FileName ?? (object)DBNull.Value,
                    file.CreatedDate ?? DateTime.Now,
                    file.CreatedBy ?? (object)DBNull.Value,
                    file.NewsID ?? (object)DBNull.Value,
                    file.Extension ?? (object)DBNull.Value,
                    file.Size ?? (object)DBNull.Value,
                    false,
                    file.Type,
                    file.IsShare
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@newFiles", dt.AsTableValuedParameter("dbo.NewFileType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.SP_InsertNewsFiles", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

        public bool ChangeActive(string newID, bool isActive)
        {
            int exec = _iCore2Context.Execute($@"
               UPDATE News
                SET
                    IsActive = @IsActive,
                    UpdatedDate = GETDATE()
                WHERE ID = @ID;

            ", new
            {
                IsActive = !isActive,
                ID = newID,
            });

            return exec > 0;
        }

        public bool DeleteMultiple(List<string> menuIds)
        {
            var idsStr = string.Join(", ", menuIds.Select(id => $"'{id}'"));
            int exec = _iCore2Context.Execute($@"
                UPDATE News
                    SET IsDeleted = 1
                    WHERE ID IN ({idsStr});

            ");
            return exec > 0;
        }

        public bool DeleteBatch(List<string> newFileIds, IDbTransaction iDBTransaction = null)
        {
            if (newFileIds == null || !newFileIds.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));

            foreach (var id in newFileIds)
            {
                dt.Rows.Add(id);
            }

            var parameters = new DynamicParameters();
            parameters.Add("@NewsFileIDs", dt.AsTableValuedParameter("dbo.NewFileIDType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.SP_DeleteNewFiles", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

    }


}