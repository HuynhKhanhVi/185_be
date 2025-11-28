using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.JS.RankingAwardTitles;
using AIDI.JS.Ratings;
using AIDI.Model.Databases.RatingResults;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
namespace AIDI.Core.Services.RatingResults
{
    public interface IRatingResultService
    {
        bool Create(List<RatingResultsModel> RR, IDbTransaction iDBTransaction = null);
        Tuple<List<RatingViewPersonalJS>, int> GetAllPersonal(
            int page = 1,
            int pageSize = PageSizeConstants.RATING,
            string ratingId = "",
            string name = "",
            string awardTitleId = "",
            string roleId = "",
            string departmentId = ""
        );
        Tuple<List<RatingViewDepartmentJS>, int> GetAllDepartment(
            int page = 1,
            int pageSize = PageSizeConstants.RATING,
            string ratingId = "",
            string awardTitleId = "",
            string departmentId = ""
        );
        public List<RatingDetailViewPersonalJS> DetailPersonalByUserId(string ratingId, string userId, string awardId, string departmentId);
        public List<RatingDetailViewDepartmentJS> DetailDepartmentByDepartmentId(string ratingId, string departmentId, string awardId);

        Tuple<List<ViewRankingAwardTitlesJS>, int> GetAllAwardByUserId(
           int page = 1, int pageSize = 20, string userID = "", int sortOption = 3, string type = "Personal");
    }
    public class RatingResultsService : IRatingResultService
    {
        private readonly ICore2Context _iCore2Context; 
        public RatingResultsService(
            ICore2Context iCore2Context
        ) 
        {
            _iCore2Context = iCore2Context;
        }

        public bool Create(List<RatingResultsModel> RR, IDbTransaction iDBTransaction = null)
        {
            if (RR == null) return false;
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("RatingID", typeof(string));
            dt.Columns.Add("ParticipantID", typeof(string));
            dt.Columns.Add("RatingAwardTitleID", typeof(string));
            dt.Columns.Add("TotalScore", typeof(float));
            dt.Columns.Add("Note", typeof(string));
            dt.Columns.Add("DateResult", typeof(DateTime));
            dt.Columns.Add("TargetType", typeof(string));
            dt.Columns.Add("IsDeleted", typeof(bool));
            dt.Columns.Add("DepartmentID", typeof(string));

            foreach(var r in RR)
            {
                dt.Rows.Add(
                    r.ID,
                    r.RatingID,
                    r.ParticipantID,
                    r.RatingAwardTitleID,
                    r.TotalScore,
                    r.Note,
                    r.DateResult,
                    r.TargetType,
                    r.IsDeleted,
                    r.DepartmentID
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@ValuesRatingResults", dt.AsTableValuedParameter("dbo.RatingResultsType"));
            string sp = "dbo.SP_InsertRatingResults";
            int rowAffected = _iCore2Context.ExecuteWithTransaction(sp, parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowAffected > 0;
        }

        public List<RatingDetailViewDepartmentJS> DetailDepartmentByDepartmentId(string ratingId, string departmentId, string awardId)
        {
            List<RatingDetailViewDepartmentJS> data = _iCore2Context.Query<RatingDetailViewDepartmentJS>($@"
                EXEC SP_GetDepartmentCriteriaDetails @RatingID, @DepartmentID, @AwardId
            ", new { RatingID = ratingId, DepartmentID = departmentId, AwardId = awardId }).ToList();

            return data;
        }

        public List<RatingDetailViewPersonalJS> DetailPersonalByUserId(string ratingId, string userId, string awardId, string departmentId)
        {
            List<RatingDetailViewPersonalJS> data = _iCore2Context.Query<RatingDetailViewPersonalJS>($@"
                EXEC SP_GetPersonalCriteriaDetailsByUser @RatingID, @UserID, @AwardId, @DepartmentId
            ", new { RatingID = ratingId, UserID = userId, AwardId = awardId, DepartmentId = departmentId }).ToList();

            return data;
        }

        public Tuple<List<ViewRankingAwardTitlesJS>, int> GetAllAwardByUserId(int page = 1, int pageSize = 20, string userID = "", int sortOption = 3, string type = "Personal")
        {
            int total = _iCore2Context.Query<int>($@"DECLARE @Result INT; EXEC SP_GetUserAwardFramesCount @UserID, @Type, @Result OUTPUT; SELECT @Result;", new
            {
                UserID = userID,
                Type = type,
            }).FirstOrDefault();

            List<ViewRankingAwardTitlesJS> awardList = _iCore2Context.Query<ViewRankingAwardTitlesJS>($@"
                    EXEC SP_GetUserAwardFrames @UserID, @Type, @SortOption, @Page, @PageSize
                ", new
                            {
                                Page = page,
                                PageSize = pageSize,
                                UserID = userID,
                                SortOption = sortOption,
                                Type = type,
            }).ToList();

            return new Tuple<List<ViewRankingAwardTitlesJS>, int>(awardList, total);
        }

        public Tuple<List<RatingViewDepartmentJS>, int> GetAllDepartment(int page = 1, int pageSize = 20, string ratingId = "", string awardTitleId = "", string departmentId = "")
        {
            int total = _iCore2Context.Query<int>($@"DECLARE @Result INT; EXEC SP_GetCountRatingDepartmentScores @RatingID, @AwardTitleId, @DepartmentId, @Result OUTPUT; SELECT @Result;", new
            {
                RatingID = ratingId,
                AwardTitleId = awardTitleId,
                DepartmentId = departmentId,
            }).FirstOrDefault();

            List<RatingViewDepartmentJS> ratingResult = _iCore2Context.Query<RatingViewDepartmentJS>($@"
                EXEC SP_ViewDepartmentScore @RatingID, @AwardTitleID, @DepartmentID, @Page, @PageSize
            ", new
            {
                RatingID = ratingId,
                AwardTitleID = awardTitleId,
                DepartmentID = departmentId,
                Page = page,
                PageSize = pageSize,
            }).ToList();

            return new Tuple<List<RatingViewDepartmentJS>, int>(ratingResult, total);
        }

        public Tuple<List<RatingViewPersonalJS>, int> GetAllPersonal(int page = 1, int pageSize = 20, string ratingId = "", string name = "", string awardTitleId = "", string roleId = "", string departmentId = "")
        {
            string newKeyword = StringHelper.RemoveSign4VietnameseString(name).ToLower().Trim();
            int total = _iCore2Context.Query<int>($@"
                DECLARE @Result INT; 
                EXEC SP_GetCountRatingPersonalScores @RatingID, @Name, @AwardTitleId, @RoleId, @DepartmentId, @Result OUTPUT; SELECT @Result;", 
                new
                {
                    RatingID = ratingId,
                    Name = name,
                    AwardTitleId = awardTitleId,
                    RoleId = roleId,
                    DepartmentId = departmentId,
                }).FirstOrDefault();

            List<RatingViewPersonalJS> ratingResult = _iCore2Context.Query<RatingViewPersonalJS>($@"
                EXEC SP_ViewPersonalScore @RatingID, @Name, @AwardTitleID, @RoleID, @DepartmentID, @Page, @PageSize
            ", new
            {
                RatingID = ratingId,
                Name = name,
                AwardTitleID = awardTitleId,
                RoleID = roleId,
                DepartmentID = departmentId,
                Page = page,
                PageSize = pageSize,
            }).ToList();

            return new Tuple<List<RatingViewPersonalJS>, int>(ratingResult, total);
        }
    }
}
