using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.JS.Ratings;
using AIDI.Model.Databases.RatingAwardTitleCriterias;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using static AIDI.Define.LanguageConstants.KeyFiles.Rate;

namespace AIDI.Core.Services.RatingAwardTitleCriterias
{
    public interface IRatingAwardTitleCriteriasService : IEntityService<RatingAwardTitleCriteriasModel>
    {
        bool Create(List<RatingAwardTitleCriteriasModel> r, IDbTransaction iDBTransaction = null);

        List<AwardCriteriaPersonal> GetAwardCriteriaPersonals(string ratingId);

        bool Delete(string id, IDbTransaction iDBTransaction = null);

        bool DeleteByRatingAwardTitleId(string ratingAwardTitleId, IDbTransaction iDBTransaction = null);

        bool DeleteByRatingId(string ratingId, IDbTransaction iDBTransaction = null);

        List<RatingAwardTitleCriteriasModel> GetByRatingAwardTitleId(string ratingAwardTitleId, IDbTransaction tran = null);

        List<RatingAwardTitleCriteriasModel> GetByRatingId(string ratingId, string targetType, IDbTransaction tran = null);

        bool Update(RatingAwardTitleCriteriasModel ratingUpdate, IDbTransaction iDBTransaction = null);
    }
    public class RatingAwardTitleCriteriasService : EntityService<RatingAwardTitleCriteriasModel>, IRatingAwardTitleCriteriasService
    {
        private readonly ICore2Context _iCore2Context;

        public RatingAwardTitleCriteriasService(IDbConnection db) : base(db) { }

        public RatingAwardTitleCriteriasService(ICore2Context iCore2Context) 
        {
            _iCore2Context = iCore2Context;
        }

        public bool Create(List<RatingAwardTitleCriteriasModel> list, IDbTransaction iDBTransaction = null)
        {
            if (list == null) return false;
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("RatingAwardTitleID", typeof(string));
            dt.Columns.Add("CriteriaID", typeof(string));
            dt.Columns.Add("AwardTitleID", typeof(string));
            dt.Columns.Add("Operator", typeof(string));
            dt.Columns.Add("TargetValue", typeof(decimal));
            dt.Columns.Add("CreatedDate", typeof(DateTime));
            dt.Columns.Add("CreatedBy", typeof(string));
            dt.Columns.Add("ModifiedBy", typeof(string));
            dt.Columns.Add("ModifiedDate", typeof(DateTime));

            foreach (var ratingPAT in list)
            {
                dt.Rows.Add(
                    ratingPAT.ID,
                    ratingPAT.RatingAwardTitleID,
                    ratingPAT.CriteriaID,
                    ratingPAT.AwardTitleID,
                    ratingPAT.Operator,
                    ratingPAT.TargetValue,
                    DateTime.Now,
                    ratingPAT.CreatedBy,
                    null,
                    null
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@ValuesRatingPAT", dt.AsTableValuedParameter("dbo.RatingAwardTitleCriteriaType"));
            string sp = "dbo.SP_InsertRatingAwardTitleCriterias";
            int rowsAffected = _iCore2Context.ExecuteWithTransaction(sp, parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return (rowsAffected > 0); 
        }

        public bool Delete(string id, IDbTransaction iDBTransaction = null)
        {
            if (id == null) return false;
            int execute = _iCore2Context.ExecuteWithTransaction($@"DELETE FROM RatingAwardTitleCriterias WHERE ID = @ID", new {ID = id}, iDBTransaction);
            return execute > 0;
        }

        public bool DeleteByRatingAwardTitleId(string ratingAwardTitleId, IDbTransaction iDBTransaction = null)
        {
            if (ratingAwardTitleId == null) return false;
            int execute = _iCore2Context.ExecuteWithTransaction($@"
                DELETE FROM RatingAwardTitleCriterias WHERE RatingAwardTitleID = @RatingAwardTitleID
            ", new { RatingAwardTitleID = ratingAwardTitleId}, iDBTransaction);

            return execute > 0;
        }

        public bool DeleteByRatingId(string ratingId, IDbTransaction iDBTransaction = null)
        {
            if (ratingId == null) return false;
            int execute = _iCore2Context.ExecuteWithTransaction($@"
                DELETE FROM RatingAwardTitleCriterias 
                WHERE RatingAwardTitleID IN (
                    SELECT ID FROM RatingAwardTitles WHERE RatingID = @RatingID
                )
            ", new { 
                RatingID = ratingId
            }, iDBTransaction);

            return execute > 0;
        }

        public List<AwardCriteriaPersonal> GetAwardCriteriaPersonals(string ratingId)
        {
            List<AwardCriteriaPersonal> list = _iCore2Context.Query<AwardCriteriaPersonal>($@"
                SELECT 
                    rtat.ID AS ratingAwardId,
                    rtat.AwardTitleID AS awardId,
                    ratc.CriteriaID AS criteriaId,
                    ratc.Operator AS operator,
                    CAST(ratc.TargetValue AS VARCHAR) AS targetValue
                FROM RatingAwardTitles rtat
                LEFT JOIN RatingAwardTitleCriterias ratc ON ratc.RatingAwardTitleID = rtat.ID
                WHERE rtat.RatingID = @RatingID
                  AND rtat.TargetType = 'Personal'
            ", new { RatingID = ratingId }).ToList();

            return list;
        }

        public List<RatingAwardTitleCriteriasModel> GetByRatingAwardTitleId(string ratingAwardTitleId, string awardTitleId, IDbTransaction iDBTransaction = null)
        {
            List<RatingAwardTitleCriteriasModel> list = _connection.Query<RatingAwardTitleCriteriasModel>($@"
                SELECT * FROM RatingAwardTitleCriterias WHERE RatingAwardTitleID = @RatingAwardTitleID AND AwardTitleID = @AwardTitleID
            ", new { RatingAwardTitleID = ratingAwardTitleId, AwardTitleID = awardTitleId }, iDBTransaction).ToList();

            return list;
        }

        public List<RatingAwardTitleCriteriasModel> GetByRatingAwardTitleId(string ratingAwardTitleId, IDbTransaction tran = null)
        {
            List<RatingAwardTitleCriteriasModel> data = _connection.Query<RatingAwardTitleCriteriasModel>($@"
                SELECT * FROM RatingAwardTitleCriterias WHERE RatingAwardTitleID = @RatingAwardTitleID
            ", new {
                RatingAwardTitleID = ratingAwardTitleId
            }, tran).ToList();

            return data;
        }

        public List<RatingAwardTitleCriteriasModel> GetByRatingId(string ratingId, string targetType, IDbTransaction tran = null)
        {
            List<RatingAwardTitleCriteriasModel> data = _connection.Query<RatingAwardTitleCriteriasModel>($@"
                 SELECT rc.* 
                    FROM RatingAwardTitleCriterias rc
                    JOIN RatingAwardTitles rat ON rc.RatingAwardTitleID = rat.ID
                    WHERE rat.RatingID = @RatingID AND rat.TargetType = @TargetType
            ", new
            {
                RatingID = ratingId,
                TargetType = targetType
            }, tran).ToList();

            return data;
        }

        public bool Update(RatingAwardTitleCriteriasModel ratingUpdate, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction($@"
                UPDATE RatingAwardTitleCriterias 
                SET Operator = @Operator, TargetValue = @TargetValue, ModifiedBy = @ModifiedBy, ModifiedDate = GETDATE()
                WHERE ID = @ID 
            ", new
            {
                ID = ratingUpdate.ID,
                Operator = ratingUpdate.Operator,
                TargetValue = ratingUpdate.TargetValue,
                ModifiedBy = ratingUpdate.ModifiedBy,
                
            }, iDBTransaction);

            return execute > 0;
        }
    }
}
