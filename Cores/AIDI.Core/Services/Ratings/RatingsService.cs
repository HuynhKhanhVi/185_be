using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.JS.Ratings;
using AIDI.Model.Databases.Ratings;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.Ratings
{
    public interface IRatingsService
    {
        bool CheckExistName(string name);

        bool CheckExistPrimary(int year);

        string Create(RatingModel rating, IDbTransaction iDBTransaction = null);

        bool SnapShotRatingTaskResults(string ratingId);

        bool CalculatePersonalResults(string ratingId);

        bool CalculateDepartmentResults(string ratingId);

        Tuple<List<RatingModel>, int> GetAll(
            int page = 1, 
            int pageSize = PageSizeConstants.RATING, 
            string keywords = "", 
            string fromDate = null, 
            string toDate = null, 
            string[] primaryOpt = null,
            string[] isActiveOpt = null,
            int sortOption = 3
        );

        bool ChangeStatus(string ratingId, string userId, bool isActive);

        RatingModel GetRating(string ratingId);

        bool Delete(string ratingId);

        bool CheckExistCode(string code);

        bool CheckExistNameOnUpdate(string id, string name);

        bool CheckExistCodeOnUpdate(string id, string code);

        bool CheckExistPrimaryOnUpdate(string id, int year);

        bool Update(string id, RatingModel rating, IDbTransaction iDBTransaction = null);

        bool UpdateFinal(string id);

        bool UpdateFrameStatus(string id, int turnOn);

        AvatarFrameJS getAvatarFrame(string userId);

        Tuple<List<RatingModel>, int> GetAllForUser(
            int page = 1, int pageSize = 20, string keywords = "",int sortOption = 3, string fromDate = null, string toDate = null, string[] primaryOpt = null, string userID = "");

        int ChangeStatusFrameByUser(string userId = null, string ratingId = "", string awardTitleId = null, string targetType = "", bool isFrameVisible = false);

        Tuple<List<RatingViewDetailByAward>, int> GetDetailRatingByAward(
            int page = 1, int pageSize = 20, string userID = "", string awardTitleId = "", string targetType = "");
    }
    public class RatingsService : IRatingsService
    {
        private readonly ICore2Context _iCore2Context;
        public RatingsService(
            ICore2Context iCore2Context
        )
        {
            _iCore2Context = iCore2Context;
        }

        public bool CheckExistName(string name)
        {
            int execute = _iCore2Context.Query<int>(
                "SELECT COUNT(*) FROM Ratings WHERE ISNULL(IsDeleted, 0) = 0 AND Title = @Name",
                new { Name = name }
            ).FirstOrDefault();

            return execute > 0;
        }

        public bool CheckExistPrimary(int year)
        {
            int execute = _iCore2Context.Query<int>("SELECT COUNT(*) FROM Ratings WHERE ApplyYear = @ApplyYear AND [Primary] = 1 AND ISNULL(IsDeleted, 0) = 0", new
            {
                ApplyYear = year
            }).FirstOrDefault();
            return execute > 0;
        }

        public bool CheckExistCode(string code)
        {
            int execute = _iCore2Context.Query<int>("SELECT COUNT(*) FROM Ratings WHERE Code = @Code AND ISNULL(IsDeleted, 0) = 0", new
            {
                Code = code
            }).FirstOrDefault();
            return execute > 0;
        }

        public string Create(RatingModel rating, IDbTransaction iDBTransaction = null)
        {
            if (rating == null) return "";
            string id = string.IsNullOrEmpty(rating.ID) ? Guid.NewGuid().ToString() : rating.ID;

            int execute = _iCore2Context.ExecuteWithTransaction($@"
                INSERT INTO Ratings (ID , Title, Description, [Primary], IsActive, ApplyYear, FromTime, ToTime, CreatedDate, CreatedBy, Code)
                VALUES (
                    @ID, 
                    @Title, 
                    @Description, 
                    @Primary, 
                    @IsActive, 
                    @ApplyYear, 
                    DATEADD(DAY, DATEDIFF(DAY, 0, @FromTime), 0),
                    DATEADD(MILLISECOND, -3, DATEADD(DAY, DATEDIFF(DAY, 0, @ToTime), 0)),
                    @CreatedDate, 
                    @CreatedBy, 
                    @Code
            )
            ", new
            {
                ID = id,
                Title = rating.Title,
                Description = rating.Description,
                Primary = rating.Primary,
                IsActive = rating.IsActive,
                ApplyYear = rating.ApplyYear,
                FromTime = rating.FromTime,
                ToTime = rating.ToTime,
                CreatedDate = rating.CreatedDate,
                CreatedBy = rating.CreatedBy,
                Code = rating.Code,
            }, iDBTransaction);

            return execute > 0 ? id : "";
        }

        public bool SnapShotRatingTaskResults(string ratingId)
        {
            var parameters = new
            {
                RatingID = ratingId
            };
            int execute = _iCore2Context.Query<int>("EXEC dbo.SP_SnapshotTaskResults @RatingID", parameters).FirstOrDefault();
            return execute > 0;
        }

        public bool CalculatePersonalResults(string ratingId)
        {
            var parameters = new
            {
                RatingID = ratingId
            };
            int execute = _iCore2Context.Query<int>("EXEC dbo.SP_CalculatePersonalResults @RatingID", parameters).FirstOrDefault();
            return execute > 0;
        }

        public bool CalculateDepartmentResults(string ratingId)
        {
            var parameters = new
            {
                RatingID = ratingId
            };
            int execute = _iCore2Context.Query<int>("EXEC dbo.SP_CalculateDepartmentResults @RatingID", parameters).FirstOrDefault();
            return execute > 0;
        }

        public Tuple<List<RatingModel>, int> GetAll(
            int page = 1,
            int pageSize = 20,
            string keywords = "",
            string fromDate = null,
            string toDate = null,
            string[] primaryOpt = null,
            string[] isActiveOpt = null,
            int sortOption = 3)
        {
            DateTime? from = null;
            if (!string.IsNullOrEmpty(fromDate))
            {
                from = DateTime.Parse(fromDate);
            }

            DateTime? to = null;
            if (!string.IsNullOrEmpty(toDate))
            {
                to = DateTime.Parse(toDate);
            }

            // convert array -> csv string
            string primaryCsv = primaryOpt != null && primaryOpt.Length > 0
                ? string.Join(",", primaryOpt)
                : "";

            string activeCsv = isActiveOpt != null && isActiveOpt.Length > 0
                ? string.Join(",", isActiveOpt)
                : "";

            int total = _iCore2Context.Query<int>(
                $@"DECLARE @Result INT; 
                  EXEC SP_GetCountRatings @Keyword, @FromDate, @ToDate, @PrimaryCsv, @ActiveCsv, @Result OUTPUT; 
                  SELECT @Result;",
                new
                {
                    Keyword = keywords,
                    FromDate = from,
                    ToDate = to,
                    PrimaryCsv = primaryCsv,
                    ActiveCsv = activeCsv
                }).FirstOrDefault();

            List<RatingModel> ratingsList = _iCore2Context.Query<RatingModel>(
                $@"EXEC SP_GetListRating @Page, @PageSize, @Keyword, @FromDate, @ToDate, @PrimaryCsv, @ActiveCsv, @SortOpt",
                new
                {
                    Page = page,
                    PageSize = pageSize,
                    Keyword = keywords,
                    FromDate = from,
                    ToDate = to,
                    SortOpt = sortOption,
                    PrimaryCsv = primaryCsv,
                    ActiveCsv = activeCsv
                }).ToList();

            return new Tuple<List<RatingModel>, int>(ratingsList, total);
        }
        public Tuple<List<RatingModel>, int> GetAllForUser(int page = 1, int pageSize = 20, string keywords = "", 
            int sortOption = 3, string fromDate = null, string toDate = null, string[] primaryOpt = null, string userID = "")
        {
            DateTime? from = null;
            if (!string.IsNullOrEmpty(fromDate))
            {
                from = DateTime.Parse(fromDate);
            }

            DateTime? to = null;
            if (!string.IsNullOrEmpty(toDate))
            {
                to = DateTime.Parse(toDate);
            }

            string primaryCsv = primaryOpt != null && primaryOpt.Length > 0
              ? string.Join(",", primaryOpt)
              : "";

            string newKeyWord = StringHelper.RemoveSign4VietnameseString(keywords).ToLower().Trim();
            int total = _iCore2Context.Query<int>($@"DECLARE @Result INT; EXEC SP_GetCountRatingsForUser @UserID, @Keyword,@FromDate, @ToDate, @PrimaryCsv, @Result OUTPUT; SELECT @Result;", new
            {
                Keyword = keywords,
                UserID = userID,
                FromDate = from,
                ToDate = to,
                PrimaryCsv = primaryCsv
            }).FirstOrDefault();

            List<RatingModel> ratingsList = _iCore2Context.Query<RatingModel>($@"
                EXEC SP_GetListRatingForUser @UserID, @Page, @PageSize, @Keyword, @SortOption, @FromDate, @ToDate, @PrimaryCsv
            ", new
            {
                Page = page,
                PageSize = pageSize,
                Keyword = keywords,
                UserID = userID,
                SortOption = sortOption,
                FromDate = from,
                ToDate = to,
                PrimaryCsv = primaryCsv
            }).ToList();

            return new Tuple<List<RatingModel>, int>(ratingsList, total);
        }

        public bool ChangeStatus(string ratingId, string userId, bool isActive)
        {
            int execute = _iCore2Context.Execute($@"
                UPDATE Ratings SET IsActive = @IsActive, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy WHERE ID = @ID
            ", new
            {
                ID = ratingId,
                ModifiedDate = DateTime.Now,
                IsActive = isActive,
                ModifiedBy = userId
            });

            return execute > 0;
        }

        public RatingModel GetRating(string ratingId)
        {
            RatingModel rating = _iCore2Context.Query<RatingModel>($"SELECT * FROM Ratings Where ID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = ratingId
            }).FirstOrDefault();

            return rating;
        }

        public bool Delete(string ratingId)
        {
            int execute = _iCore2Context.Execute($@"UPDATE Ratings SET IsDeleted = 1, DeletedDate = @DeletedDate WHERE ID = @ID", new { ID = ratingId, DeletedDate = DateTime.Now });

            return execute > 0;
        }

        public bool CheckExistNameOnUpdate(string id, string name)
        {
            int execute = _iCore2Context.Query<int>($@"
                SELECT COUNT(*) FROM Ratings WHERE ID != @ID AND ISNULL(IsDeleted, 0) = 0 AND Title = @Title
            ", new
            {
                ID = id,
                Title = name
            }).FirstOrDefault();

            return execute > 0;
        }

        public bool CheckExistCodeOnUpdate(string id, string code)
        {
            int execute = _iCore2Context.Query<int>($@"
                SELECT COUNT(*) 
                FROM Ratings 
                WHERE ID != @ID 
                  AND ISNULL(IsDeleted, 0) = 0 
                  AND Code = @Code
            ", new
            {
                ID = id,
                Code = code
            }).FirstOrDefault();

            return execute > 0;
        }

        public bool CheckExistPrimaryOnUpdate(string id, int year)
        {
            int execute = _iCore2Context.Query<int>("SELECT COUNT(*) FROM Ratings WHERE ID != @ID AND ApplyYear = @ApplyYear AND [Primary] = 1 AND ISNULL(IsDeleted, 0) = 0", new
            {
                ApplyYear = year,
                ID = id
            }).FirstOrDefault();
            return execute > 0;
        }

        public bool Update(string id, RatingModel rating, IDbTransaction iDBTransaction = null)
        {
            if (id == null) return false;

            int execute = _iCore2Context.ExecuteWithTransaction($@"
                UPDATE Ratings
                SET 
                    Title = @Title,
                    Description = @Description,
                    [Primary] = @Primary,
                    ApplyYear = @ApplyYear,
                    FromTime = @FromTime,
                    ToTime = @ToTime,
                    ModifiedBy = @ModifiedBy,
                    ModifiedDate = GETDATE(),
                    Code = @Code
                WHERE ID = @ID;
            ", new 
            {
                ID = id,
                Title = rating.Title,
                Description = rating.Description,
                Primary = rating.Primary,
                ApplyYear = rating.ApplyYear,
                FromTime = rating.FromTime,
                ToTime = rating.ToTime,
                ModifiedBy = rating.ModifiedBy,
                Code = rating.Code,
            }, iDBTransaction);

            return execute > 0;
        }

        public bool UpdateFinal(string id)
        {
            int exec = _iCore2Context.Execute($@"
                    UPDATE Ratings
                    SET IsClosed = 1          
                    WHERE ID = @RatingID", new { RatingID = id });

            return exec > 0;
        }

        public bool UpdateFrameStatus(string id, int turnOn)
        {
            int exec = _iCore2Context.Execute($@"
                    UPDATE Ratings
                    SET IsFrameVisible = @IsFrameVisible          
                    WHERE ID = @RatingID", new { RatingID = id, IsFrameVisible = turnOn });

            return exec > 0;
        }

        public AvatarFrameJS getAvatarFrame(string userId)
        {
            AvatarFrameJS data = _iCore2Context.Query<AvatarFrameJS>($@"
                EXEC SP_GetAwardFramesForUser @UserID
            ", new { UserID = userId }).FirstOrDefault();

            return data;
        }

        public int ChangeStatusFrameByUser(string userId, string ratingId, string awardTitleId, string targetType, bool isFrameVisible)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@UserID", userId);
            parameters.Add("@RatingID", ratingId);
            parameters.Add("@AwardTitleID", awardTitleId);
            parameters.Add("@TargetType", targetType);
            parameters.Add("@IsFrameVisible", isFrameVisible);
            parameters.Add("@Count", dbType: DbType.Int32, direction: ParameterDirection.Output);

            _iCore2Context.Execute("SP_UpdateAwardFrameVisible", parameters, commandType: CommandType.StoredProcedure);

            int result = parameters.Get<int>("@Count");
            return result;  // 0 = không đổi, 1 = insert, 2 = update
        }

        public Tuple<List<RatingViewDetailByAward>, int> GetDetailRatingByAward(int page = 1, int pageSize = 20, string userID = "", string awardTitleId = "", string targetType = "")
        {
            int total = _iCore2Context.Query<int>(
                $@"DECLARE @Result INT; 
                  EXEC SP_GetAwardDetailForUserCount @UserID, @AwardTitleID, @TargetType, @Result OUTPUT; 
                  SELECT @Result;",
                new
                {
                    UserID = userID,
                    AwardTitleID = awardTitleId,
                    TargetType = targetType
                }).FirstOrDefault();

            List<RatingViewDetailByAward> ratingsList = _iCore2Context.Query<RatingViewDetailByAward>(
               $@"EXEC SP_GetAwardDetailForUser @UserID, @AwardTitleID, @TargetType, @Page, @PageSize",
               new
               {
                   Page = page,
                   PageSize = pageSize,
                   UserID = userID,
                   AwardTitleID = awardTitleId,
                   TargetType = targetType
               }).ToList();

            return new Tuple<List<RatingViewDetailByAward>, int>(ratingsList, total);
        }
    }
}
