using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.JS.Ratings;
using AIDI.Model.Databases.RatingDeptFromPersonalRules;
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.RatingDeptFromPersonalRules
{
    public interface IRatingDeptFromPersonalRulesService : IEntityService<RatingDeptFromPersonalRulesModel>
    {
        bool Create(List<RatingDeptFromPersonalRulesModel> rd, IDbTransaction iDBTransaction = null);

        List<RatingDeptFromPersonalRulesModel> GetAllByRatingId(string ratingId);

        List<AwardCriteriaDepartment> GetById(string ratingId);

        List<RatingDeptFromPersonalRulesModel> GetByDeptAwardId(string deptAwardRATId, IDbTransaction tran = null);

        List<RatingDeptFromPersonalRulesModel> GetByRatingId(string ratingId, IDbTransaction tran = null);

        bool Delete(string id, IDbTransaction tran = null);

        bool DeleteByAwardId(string ratingAwardTitleId, IDbTransaction tran = null);

        bool DeleteByRatingId(string ratingId, IDbTransaction tran = null);

        bool Update(RatingDeptFromPersonalRulesModel model, IDbTransaction tran = null);
    }
    public class RatingDeptFromPersonalRulesService : EntityService<RatingDeptFromPersonalRulesModel>, IRatingDeptFromPersonalRulesService
    {
        private readonly ICore2Context _iCore2Context;
        public RatingDeptFromPersonalRulesService(ICore2Context iCore2Context) 
        {
            _iCore2Context = iCore2Context;
        }

        public bool Create(List<RatingDeptFromPersonalRulesModel> rd, IDbTransaction iDBTransaction = null)
        {
            if (rd == null) return false;
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("DeptAward_RAT_ID", typeof(string));
            dt.Columns.Add("PersonalAward_RAT_ID", typeof(string));
            dt.Columns.Add("TargetValue", typeof(decimal));
            dt.Columns.Add("PersonalPassValue", typeof(float));
            dt.Columns.Add("Operator", typeof(string));
            dt.Columns.Add("IsDeleted", typeof(bool));

            foreach (var r in rd)
            {
                dt.Rows.Add(
                    r.ID,
                    r.DeptAward_RAT_ID,
                    r.PersonalAward_RAT_ID,
                    r.TargetValue,
                    0,
                    r.Operator,
                    null
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@ValuesRD", dt.AsTableValuedParameter("dbo.RatingDeptFromPersonalRulesType"));
            string sp = "dbo.SP_InsertRatingDeptFromPersonalRule";
            int rowsAffected = _iCore2Context.ExecuteWithTransaction(sp, parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

        public bool Delete(string id, IDbTransaction tran = null)
        {
            if (id == null) return false;

            int execute = _iCore2Context.ExecuteWithTransaction($@"DELETE FROM RatingDeptFromPersonalRules WHERE ID = @ID", new { ID = id }, tran);
            return execute > 0;
        }

        public bool DeleteByAwardId(string ratingAwardTitleId, IDbTransaction tran = null)
        {
            if (ratingAwardTitleId == null) return false;

            int execute = _iCore2Context.ExecuteWithTransaction($@"
                DELETE FROM RatingDeptFromPersonalRules 
                       WHERE DeptAward_RAT_ID = @RatingAwardTitleID 
                          OR PersonalAward_RAT_ID = @RatingAwardTitleID
            ", new { RatingAwardTitleID = ratingAwardTitleId }, tran);

            return execute > 0;
        }

        public bool DeleteByRatingId(string ratingId, IDbTransaction tran = null)
        {
            if (ratingId == null) return false;
            int execute = _iCore2Context.ExecuteWithTransaction($@"
                DELETE FROM RatingDeptFromPersonalRules 
                       WHERE DeptAward_RAT_ID IN (SELECT ID FROM RatingAwardTitles WHERE RatingID = @RatingID)
                          OR PersonalAward_RAT_ID IN (SELECT ID FROM RatingAwardTitles WHERE RatingID = @RatingID)
            ", new { RatingID = ratingId }, tran);

            return execute > 0;
        }

        public List<AwardCriteriaDepartment> GetById(string ratingId)
        {
            List<AwardCriteriaDepartment> data = _iCore2Context.Query<AwardCriteriaDepartment>($@"
                SELECT 
                    deptRat.AwardTitleID   AS awardId,
                    perRat.AwardTitleID    AS awardPersonalId,
                    rdfpr.Operator,
                    CAST(rdfpr.TargetValue AS VARCHAR) AS targetValue
                FROM RatingDeptFromPersonalRules rdfpr
                JOIN RatingAwardTitles deptRat ON rdfpr.DeptAward_RAT_ID = deptRat.ID
                JOIN RatingAwardTitles perRat  ON rdfpr.PersonalAward_RAT_ID = perRat.ID
                WHERE deptRat.RatingID = @RatingID
                  AND deptRat.TargetType = 'Department';
            ", new {RatingID = ratingId}).ToList();

            return data;
        }

        public List<RatingDeptFromPersonalRulesModel> GetByDeptAwardId(string deptAwardRATId, IDbTransaction tran = null)
        {
            List<RatingDeptFromPersonalRulesModel> query = _connection.Query<RatingDeptFromPersonalRulesModel>($@"
                SELECT * FROM RatingDeptFromPersonalRules WHERE DeptAward_RAT_ID = @DeptAwardRATID
            ", new
            {
                DeptAwardRATID = deptAwardRATId,
            }, tran).ToList();

            return query;
        }

        public bool Update(RatingDeptFromPersonalRulesModel model, IDbTransaction tran = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction($@"
                UPDATE RatingDeptFromPersonalRules 
                SET Operator = @Operator, TargetValue = @TargetValue
                WHERE ID = @ID
            ", new 
            {
                ID = model.ID,
                Operator = model.Operator,
                TargetValue = model.TargetValue,
            }, tran);

            return execute > 0;
        }

        public List<RatingDeptFromPersonalRulesModel> GetByRatingId(string ratingId, IDbTransaction tran = null)
        {
            List<RatingDeptFromPersonalRulesModel> data = _connection.Query<RatingDeptFromPersonalRulesModel>($@"
                SELECT rdf.* 
                FROM RatingDeptFromPersonalRules rdf
                JOIN RatingAwardTitles rat ON rdf.DeptAward_RAT_ID = rat.ID
                WHERE rat.RatingID = @RatingID AND rat.TargetType = 'Department'
            ", new { RatingID = ratingId }).ToList();

            return data;
        }

        public List<RatingDeptFromPersonalRulesModel> GetAllByRatingId(string ratingId)
        {
            List<RatingDeptFromPersonalRulesModel> data = _iCore2Context.Query<RatingDeptFromPersonalRulesModel>($@"
                SELECT rdp.*
                FROM RatingDeptFromPersonalRules rdp
                INNER JOIN RatingAwardTitles deptRat
                    ON rdp.DeptAward_RAT_ID = deptRat.ID
                INNER JOIN RatingAwardTitles personalRat
                    ON rdp.PersonalAward_RAT_ID = personalRat.ID
                WHERE deptRat.RatingID = @ratingId
                  AND personalRat.RatingID = @ratingId
                  AND ISNULL(rdp.IsDeleted,0) = 0
            ", new { ratingId }).ToList();

            return data;
        }
    }
}
