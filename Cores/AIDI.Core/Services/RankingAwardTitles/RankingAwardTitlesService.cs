using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.Model.Databases.RankingAwardTitles;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AIDI.Core.Services.RankingAwardTitles
{
    public interface IRankingAwardTitlesService
    {
        Tuple<List<RankingAwardTitlesModel>, int> GetAll(int page = 1, int pageSize = PageSizeConstants.RANKINGAWARDTITLES, string searchName = "", int RankType = 0, int SortOpt = 3);
        RankingAwardTitlesModel GetById(string id);
        RankingAwardTitlesModel GetDetailAwardById(string id);
        bool Create(RankingAwardTitlesModel createJS);
        bool Update(RankingAwardTitlesModel model);
        bool Delete(string id);
        bool CheckNameExist(string name, int rankType);
        bool CheckCodeExist(string code, int rankType);
        bool CheckNameExistOnUpdate(string name, string id, int rankType);
        bool CheckCodeExistOnUpdate(string code, string id, int rankType);
        bool ChangeStatus(string id, string userId);
        List<RankingAwardTitlesModel> CheckAward(List<string> awardIds);
        Tuple<List<RankingAwardTitlesModel>, int> GetAllFrame(int page = 1, int pageSize = PageSizeConstants.RANKINGAWARDTITLES, string searchName = "", int RankType = 0);
    }

    public class RankingAwardTitlesService : IRankingAwardTitlesService
    {
        private readonly ICore2Context _iCore2Context;

        public RankingAwardTitlesService(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public bool Create(RankingAwardTitlesModel createJS)
        {
            if (createJS == null) return false;

            int execute = _iCore2Context.Execute($@"
                INSERT INTO RankingAwardTitles (
                    ID,
                    Name,
                    Description,
                    Ribbon,
                    CreatedBy,
                    IsActive,
                    Condition,
                    Note,
                    AvatarFrame,
                    RankType,
                    AwardTitleCode
                ) VALUES (
                    @ID,
                    @Name,
                    @Description,
                    @Ribbon,
                    @CreatedBy,
                    @IsActive,
                    @Condition,
                    @Note,
                    @AvatarFrame,
                    @RankType,
                    @AwardTitleCode
                )
            ", new
            {
                ID = createJS.ID,
                Name = createJS.Name,
                Description = createJS.Description,
                Ribbon = createJS.Ribbon,
                CreatedBy = createJS.CreatedBy,
                IsActive = createJS.IsActive,
                Condition = createJS.Condition,
                Note = createJS.Note,
                AvatarFrame = createJS.AvatarFrame,
                RankType = createJS.RankType,
                AwardTitleCode = createJS.AwardTitleCode
            });

            return execute > 0;
        }

        public bool Delete(string id)
        {
            int execute = _iCore2Context.Execute($@"
                UPDATE RankingAwardTitles SET IsDeleted = 1, DeletedDate = @DeletedDate WHERE ID = @ID
            ", new
            {
                ID = id,
                DeletedDate = DateTime.Now,
            });
            return execute > 0;
        }

        public Tuple<List<RankingAwardTitlesModel>, int> GetAll(
            int page = 1, 
            int pageSize = PageSizeConstants.RANKINGAWARDTITLES, 
            string searchName = "", 
            int RankType = 0,
            int SortOpt = 3
        )
        {
            string newKeyword = StringHelper.RemoveSign4VietnameseString(searchName).ToLower().Trim();
            int total = _iCore2Context.Query<int>($"DECLARE @Result INT; EXEC SP_GetCountRankingAT @Keyword, @RankType, @Result OUTPUT; SELECT @Result;", new
            {
                Keyword = newKeyword,
                RankType
            }).FirstOrDefault();

            List<RankingAwardTitlesModel> rankingAT = _iCore2Context.Query<RankingAwardTitlesModel>($@"
                EXEC SP_GetListRankingAwardTitle @Page, @PageSize, @Keyword, @RankType, @SortOpt
            ", new
            {
                Page = page,
                PageSize = pageSize,
                Keyword = newKeyword,
                RankType,
                SortOpt
            }).ToList();

            return new Tuple<List<RankingAwardTitlesModel>, int>(rankingAT, total);
        }

        public Tuple<List<RankingAwardTitlesModel>, int> GetAllFrame(int page = 1, int pageSize = PageSizeConstants.RANKINGAWARDTITLES, string searchName = "", int RankType = 0)
        {
            string newKeyword = StringHelper.RemoveSign4VietnameseString(searchName).ToLower().Trim();
            int total = _iCore2Context.Query<int>($"DECLARE @Result INT; EXEC SP_GetCountRankingATNotDelete @Keyword, @RankType, @Result OUTPUT; SELECT @Result;", new
            {
                Keyword = newKeyword,
                RankType
            }).FirstOrDefault();

            List<RankingAwardTitlesModel> rankingAT = _iCore2Context.Query<RankingAwardTitlesModel>($@"
                EXEC SP_GetListRankingAwardTitleNotDelete @Page, @PageSize, @Keyword, @RankType
            ", new
            {
                Page = page,
                PageSize = pageSize,
                Keyword = newKeyword,
                RankType
            }).ToList();

            return new Tuple<List<RankingAwardTitlesModel>, int>(rankingAT, total);
        }

        public RankingAwardTitlesModel GetById(string id)
        {
            RankingAwardTitlesModel data = _iCore2Context.Query<RankingAwardTitlesModel>(@"
                SELECT * FROM RankingAwardTitles WHERE ID = @ID AND ISNULL(IsDeleted, 0) = 0
            ", new
            {
                ID = id,
            }).FirstOrDefault();

            return data;
        }

        public RankingAwardTitlesModel GetDetailAwardById(string id)
        {
            RankingAwardTitlesModel data = _iCore2Context.Query<RankingAwardTitlesModel>(@"
                 SELECT rat.*, sf.PathAvatarFrame
                 FROM RankingAwardTitles rat
                 JOIN StorageFrame sf on sf.ID = rat.AvatarFrame
                 WHERE rat.ID = @AwardID AND ISNULL(rat.IsDeleted, 0) = 0
            ", new
            {
                AwardID = id,
            }).FirstOrDefault();

            return data;
        }

        public bool Update(RankingAwardTitlesModel model)
        {
            if (model == null) return false;

            int execute = _iCore2Context.Execute(@"
                UPDATE RankingAwardTitles
                SET 
                    [Name] = @Name, 
                    Description = @Description,
                    Ribbon = @Ribbon, 
                    AvatarFrame = @AvatarFrame,
                    Condition = @Condition,
                    Note = @Note,
                    RankType = @RankType,
                    ModifiedBy = @ModifiedBy,
                    ModifiedDate = @ModifiedDate,
                    AwardTitleCode = @Code
                 WHERE ID = @ID
            ", new
            {
                Name = model.Name,
                Description = model.Description,
                Ribbon = model.Ribbon,
                Condition = model.Condition,
                Note = model.Note,
                AvatarFrame = model.AvatarFrame,
                RankType = model.RankType,
                ModifiedBy = model.ModifiedBy,
                ModifiedDate = model.ModifiedDate,
                ID = model.ID,
                Code = model.AwardTitleCode,
            });

            return execute > 0;
        }

        public bool CheckNameExist(string name, int rankType)
        {
            int execute = _iCore2Context.Query<int>(
                @"SELECT COUNT(*) 
                  FROM RankingAwardTitles 
                  WHERE RankType = @RankType 
                    AND ISNULL(IsDeleted, 0) = 0 
                    AND Name = @Name",
                new
                {
                    RankType = rankType,
                    Name = name
                }
            ).FirstOrDefault();

            return execute > 0;
        }


        public bool CheckNameExistOnUpdate(string name, string id, int rankType)
        {
            int execute = _iCore2Context.Query<int>(
                @"SELECT COUNT(*) 
                  FROM RankingAwardTitles 
                  WHERE ID != @ID 
                    AND RankType = @RankType 
                    AND ISNULL(IsDeleted, 0) = 0 
                    AND Name = @Name",
                new
                {
                    ID = id,
                    RankType = rankType,
                    Name = name
                }
            ).FirstOrDefault();

            return execute > 0;
        }

        public bool CheckCodeExist(string code, int rankType)
        {
            int execute = _iCore2Context.Query<int>(@"SELECT COUNT(*) FROM RankingAwardTitles WHERE AwardTitleCode = @Code AND ISNULL(IsDeleted, 0) = 0 AND RankType = @RankType", new
            {
                Code = code,
                RankType = rankType
            }).FirstOrDefault();

            return execute > 0;
        }

        public bool CheckCodeExistOnUpdate(string code, string id, int rankType)
        {
            int execute = _iCore2Context.Query<int>("SELECT COUNT(*) FROM RankingAwardTitles WHERE ID != @ID AND ISNULL(IsDeleted, 0) = 0 AND RankType = @RankType AND AwardTitleCode = @Code", new
            {
                ID = id,
                RankType = rankType,
                Code = code
            }).FirstOrDefault();

            return execute > 0;
        }

        public bool ChangeStatus(string id, string userId)
        {
            bool isActive = _iCore2Context.Query<bool>($@"
                SELECT IsActive FROM RankingAwardTitles WHERE ID = @ID
            ", new
            {
                ID = id
            }).FirstOrDefault();

            int execute = _iCore2Context.Execute($@"
                UPDATE RankingAwardTitles SET IsActive = @IsActive, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy WHERE ID = @ID
            ", new
            {
                ID = id,
                isActive = !isActive,
                ModifiedDate = DateTime.Now,
                ModifiedBy = userId,
            });

            return execute > 0;
        }

        public List<RankingAwardTitlesModel> CheckAward(List<string> awardIds)
        {
            List<RankingAwardTitlesModel> list = _iCore2Context.Query<RankingAwardTitlesModel>(
                "SELECT * FROM RankingAwardTitles WHERE ID IN @Ids",
                new { Ids = awardIds }
            ).ToList();

            return list;
        }
    }
}
