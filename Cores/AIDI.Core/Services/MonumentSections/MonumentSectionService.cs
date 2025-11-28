using AIDI.Core.Caches;
using AIDI.Core.Services.Folders;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.FileData;
using AIDI.Model.Databases.Files;
using AIDI.Model.Databases.Folders;
using AIDI.Model.Databases.MonumentFiles;
using AIDI.Model.Databases.Monuments;
using AIDI.Model.Databases.MonumentSections;
using Dapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.MonumentFiles
{
    public interface IMonumentSectionService : IEntityService<MonumentSectionModel>
    {
        List<string> Create(List<MonumentSectionModel> monumentSectionModels, IDbTransaction iDBTransaction = null);

        bool DeleteByMonument(List<string> ids, string userId, string monumentId, IDbTransaction iDBTransaction = null);

        List<MonumentSectionModel> GetByMonument(string id);

        int Update(List<MonumentSectionModel> monumentSectionModels, IDbTransaction iDBTransaction = null);
    }

    public class MonumentSectionService : EntityService<MonumentSectionModel>, IMonumentSectionService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public MonumentSectionService() { }

        public MonumentSectionService(IDbConnection db) : base(db) { }

        public MonumentSectionService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        public List<string> Create(List<MonumentSectionModel> monumentSectionModels, IDbTransaction iDBTransaction = null)
        {
            List<string> ids = new List<string>();

            for (int i = 0; i < monumentSectionModels.Count; i++)
            {
                monumentSectionModels[i].ID = string.IsNullOrEmpty(monumentSectionModels[i].ID) ? Guid.NewGuid().ToString() : monumentSectionModels[i].ID;

                ids.Add(monumentSectionModels[i].ID);
            }

            int execute = _iCore2Context.ExecuteWithTransaction("INSERT INTO MonumentSections (ID, [FileName], FileLink, [Type], FileSize, FileExtension, [Content], MonumentID, CreatedDate, CreatedBy, FileType, [Order]) SELECT ID, [FileName], FileLink, [Type], FileSize, FileExtension, [Content], MonumentID, CAST(CreatedDate AS DATETIME) AS CreatedDate, CreatedBy, FileType, [Order] FROM OPENJSON(@Json) WITH (ID VARCHAR(50), [FileName] NVARCHAR(MAX), FileLink NVARCHAR(MAX), [Type] INT, FileSize FLOAT, FileExtension VARCHAR(50), [Content] NVARCHAR(MAX), MonumentID VARCHAR(50), CreatedDate DATETIMEOFFSET, CreatedBy VARCHAR(50), FileType INT, [Order] INT);", new
            {
                Json = JsonConvert.SerializeObject(monumentSectionModels)
            }, iDBTransaction);

            if (execute != ids.Count)
            {
                return null;
            }

            return ids;
        }

        public bool DeleteByMonument(List<string> ids, string userId, string monumentId, IDbTransaction iDBTransaction = null)
        {
            _iCore2Context.ExecuteWithTransaction("UPDATE MonumentSections SET IsDeleted = 1, DeletedBy = @UserID, DeletedDate = GETDATE() WHERE MonumentID = @MonumentID AND ID IN @IDs", new
            {
                MonumentID = monumentId,
                IDs = ids,
                UserID = userId
            }, iDBTransaction);

            return true;
        }

        public List<MonumentSectionModel> GetByMonument(string id)
        {
            List<MonumentSectionModel> monumentSections = _iCore2Context.Query<MonumentSectionModel>("SELECT * FROM MonumentSections WHERE MonumentID = @MonumentID AND ISNULL(IsDeleted, 0) = 0 ORDER BY [Order] ASC", new
            {
                MonumentID = id
            }).ToList();

            return monumentSections;
        }

        public int Update(List<MonumentSectionModel> monumentSectionModels, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction(@"
                WITH JsonData AS (
                    SELECT *
                    FROM OPENJSON(@Json)
                    WITH (
                        ID VARCHAR(50),
                        FileName NVARCHAR(MAX),
                        FileLink NVARCHAR(MAX),
                        FileSize FLOAT,
                        FileExtension VARCHAR(50),
                        [Content] NVARCHAR(MAX),
                        ModifiedDate DATETIMEOFFSET,
                        ModifiedBy VARCHAR(50),
                        [Type] INT,
                        FileType INT,
                        [Order] INT
                    )
                )

                UPDATE MS
                SET 
                    MS.FileName = JD.FileName,
                    MS.FileLink = JD.FileLink,
                    MS.FileSize = JD.FileSize,
                    MS.FileExtension = JD.FileExtension,
                    MS.[Content] = JD.[Content],
                    MS.ModifiedDate = CAST(JD.ModifiedDate AS DATETIME),
                    MS.ModifiedBy = JD.ModifiedBy,
                    MS.[Type] = JD.[Type],
                    MS.FileType = JD.FileType,
                    MS.[Order] = JD.[Order]
                FROM MonumentSections MS
                JOIN JsonData JD ON MS.ID = JD.ID;
            ", new
            {
                Json = JsonConvert.SerializeObject(monumentSectionModels)
            }, iDBTransaction);

            if (execute != monumentSectionModels.Count)
            {
                return 0;
            }

            return execute;
        }
    }
}
