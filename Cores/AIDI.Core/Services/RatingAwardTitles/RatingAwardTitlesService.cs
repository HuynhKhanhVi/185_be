using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.RankingAwardTitles;
using AIDI.Model.Databases.RatingAwardTitles;
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;
namespace AIDI.Core.Services.RatingAwardTitles
{
    public interface IRatingAwardTitlesService : IEntityService<RatingAwardTitlesModel>
    {
        bool Create(List<RatingAwardTitlesModel> rat, IDbTransaction iDBTransaction = null);

        List<RatingAwardTitlesModel> CheckExist(string ratingId);

        List<RankingAwardTitlesModel> GetById(string ratingId, string type);

        List<RatingAwardTitlesModel> GetRatingById(string ratingId, string type, IDbTransaction iDBTransaction = null);

        RatingAwardTitlesModel GetByAwardId(string ratingId, string awardId, string targetType, IDbTransaction iDBTransaction = null);

        bool Delete(string id, IDbTransaction iDBTransaction = null);

        bool DeleteByRatingId(string ratingId, IDbTransaction iDBTransaction = null);

        bool DeleteByAwardId(string awardTitleId, IDbTransaction iDBTransaction = null);

        List<RatingAwardTitlesModel> GetRatingATById(string ratingId, string type, IDbTransaction iDBTransaction = null);

        List<RatingAwardTitlesModel> CheckExistByRankingId(string rankingId);
        
        List<RankingAwardTitlesModel> GetForRatingDetailById(string ratingId, string type);
    }

    public class RatingAwardTitlesService : EntityService<RatingAwardTitlesModel>, IRatingAwardTitlesService
    {
        private readonly ICore2Context _iCore2Context;
        public RatingAwardTitlesService(IDbConnection db) : base(db) { }
        public RatingAwardTitlesService(
            ICore2Context iCore2Context  
        ) 
        {
            _iCore2Context = iCore2Context;
        }

        public bool Create(List<RatingAwardTitlesModel> rat, IDbTransaction iDBTransaction = null)
        {
            if (rat == null) return false;
            
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("AwardTitleID", typeof(string));
            dt.Columns.Add("RatingID", typeof(string));
            dt.Columns.Add("TargetType", typeof(string));

            foreach (var r in rat)
            {
                dt.Rows.Add(
                    r.ID,
                    r.AwardTitleID,
                    r.RatingID,
                    r.TargetType
                );
            }
            var parameters = new DynamicParameters();
            parameters.Add("@ValuesRatingAwardTitle", dt.AsTableValuedParameter("dbo.RatingAwardTitlesType"));
            string sp = "dbo.SP_InsertRatingAwardTitles";
            int rowsAffected = _iCore2Context.ExecuteWithTransaction(sp, parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

        public List<RatingAwardTitlesModel> CheckExist(string ratingId)
        {
            List<RatingAwardTitlesModel> execute = _iCore2Context.Query<RatingAwardTitlesModel>($@"
                SELECT * FROM RatingAwardTitles WHERE RatingID = @RatingID
            ", new
            {
                RatingID = ratingId
            }).ToList();

            return execute;
        }

        public List<RatingAwardTitlesModel> CheckExistByRankingId(string rankingId)
        {
            List<RatingAwardTitlesModel> execute = _iCore2Context.Query<RatingAwardTitlesModel>($@"
                SELECT * FROM RatingAwardTitles WHERE AwardTitleID = @AwardTitleID
            ", new
            {
                AwardTitleID = rankingId
            }).ToList();

            return execute;
        }

        public List<RankingAwardTitlesModel> GetById(string ratingId, string type)
        {
            List<RankingAwardTitlesModel> ratingAwardTitles = _iCore2Context.Query<RankingAwardTitlesModel>($@"
                SELECT 
                    rat.*
                FROM RankingAwardTitles rat
                JOIN RatingAwardTitles rtat ON rat.ID = rtat.AwardTitleID
                WHERE rtat.RatingID = @RatingID
                  AND rtat.TargetType = @TargetType
                  AND ISNULL(rat.IsDeleted,0) = 0
                  AND rat.IsActive = 1;
            ", new {
                RatingID = ratingId,
                TargetType = type,
            }).ToList();

            return ratingAwardTitles;
        }

        public List<RankingAwardTitlesModel> GetForRatingDetailById(string ratingId, string type)
        {
            List<RankingAwardTitlesModel> ratingAwardTitles = _iCore2Context.Query<RankingAwardTitlesModel>($@"
                SELECT 
                    rat.*
                FROM RankingAwardTitles rat
                JOIN RatingAwardTitles rtat ON rat.ID = rtat.AwardTitleID
                WHERE rtat.RatingID = @RatingID
                  AND rtat.TargetType = @TargetType
                  AND ISNULL(rat.IsDeleted,0) = 0;
            ", new
            {
                RatingID = ratingId,
                TargetType = type,
            }).ToList();

            return ratingAwardTitles;
        }

        public List<RatingAwardTitlesModel> GetRatingATById(string ratingId, string type, IDbTransaction iDBTransaction = null)
        {
            List<RatingAwardTitlesModel> ratingAwardTitles = _connection.Query<RatingAwardTitlesModel>($@"
                    SELECT * 
                   FROM RatingAwardTitles 
                   WHERE RatingID = @RatingID AND TargetType = @TargetType
            ", new
            {
                RatingID = ratingId,
                TargetType = type,
            }, iDBTransaction).ToList();

            return ratingAwardTitles;
        }

        public List<RatingAwardTitlesModel> GetRatingById(string ratingId, string type, IDbTransaction iDBTransaction = null)
        {
            List<RatingAwardTitlesModel> ratingAwardTitles = _connection.Query<RatingAwardTitlesModel>($@"
                SELECT * FROM RatingAwardTitles WHERE RatingID = @RatingID AND TargetType = @TargetType
            ", new
            {
                RatingID = ratingId,
                TargetType = type,
            }, iDBTransaction).ToList();

            return ratingAwardTitles;
        }

        public bool Delete(string id, IDbTransaction iDBTransaction = null)
        {
            if (id == null) return false;

            int execute = _iCore2Context.ExecuteWithTransaction($@"
                DELETE FROM RatingAwardTitles WHERE ID = @ID
            ", new
            {
               ID = id
            }, iDBTransaction);

            return execute > 0;
        }

        public bool DeleteByRatingId(string ratingId, IDbTransaction iDBTransaction = null)
        {
            if (ratingId == null) return false;

            int execute = _iCore2Context.ExecuteWithTransaction($@"
                DELETE FROM RatingAwardTitles WHERE RatingID = @RatingID
            ", new
            {
               RatingID = ratingId,
            }, iDBTransaction);

            return execute > 0;
        }

        public bool DeleteByAwardId(string awardTitleId, IDbTransaction iDBTransaction = null)
        {
            if (awardTitleId == null) return false;

            int execute = _iCore2Context.ExecuteWithTransaction($@"
                DELETE FROM RatingAwardTitles WHERE AwardTitleID = @AwardTitleID
            ", new
            {
                AwardTitleID = awardTitleId,
            }, iDBTransaction);

            return execute > 0;
        }

        public RatingAwardTitlesModel GetByAwardId(string ratingId, string awardId, string targetType, IDbTransaction iDBTransaction = null)
        {
            RatingAwardTitlesModel data = _connection.Query<RatingAwardTitlesModel>($@"
                SELECT * FROM RatingAwardTitles 
                WHERE RatingID = @RatingID AND AwardTitleID = @AwardTitleID AND TargetType = @TargetType
            ", new {
                RatingID = ratingId,
                AwardTitleID = awardId,
                TargetType = targetType,
            }, iDBTransaction).FirstOrDefault();

            return data;
        }
    }
}
