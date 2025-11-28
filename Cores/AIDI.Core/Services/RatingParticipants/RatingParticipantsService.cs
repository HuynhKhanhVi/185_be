using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.RatingParticipants;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.RatingParticipants
{
    public interface IRatingParticipantsService
    {
        bool Create(List<RatingParticipantsModel> ratingParticipants, IDbTransaction iDBTransaction = null);

        List<RatingParticipantsModel> GetByRatingId(string ratingId);

        bool Delete(string id, IDbTransaction tran = null);

        bool CreateNotTransaction(List<RatingParticipantsModel> ratingParticipants);

        bool DeleteNotTransaction(string id);
    }
    public class RatingParticipantsService : IRatingParticipantsService
    {
        private readonly ICore2Context _iCore2Context;
        public RatingParticipantsService(
            ICore2Context iCore2Context    
        ) 
        {
            _iCore2Context = iCore2Context;
        }

        public bool Create(List<RatingParticipantsModel> ratingParticipants, IDbTransaction iDBTransaction = null)
        {
            if (ratingParticipants == null) return false;
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("RatingID", typeof(string));
            dt.Columns.Add("UserID", typeof(string));
            dt.Columns.Add("DepartmentID", typeof(string));
            dt.Columns.Add("IsDeleted", typeof(bool));
            dt.Columns.Add("DeletedBy", typeof(string));
            dt.Columns.Add("DeletedDate", typeof(DateTime));

            foreach (var ratingP in ratingParticipants)
            {
                dt.Rows.Add(
                    ratingP.ID,
                    ratingP.RatingID,
                    ratingP.UserID,
                    ratingP.DepartmentID, 
                    null,
                    null,
                    null
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@ValuesRatingParticipants", dt.AsTableValuedParameter("dbo.RatingParticipantType"));
            string sp = "dbo.SP_InsertRatingParticipants";
            int rowsAffected = _iCore2Context.ExecuteWithTransaction(sp, parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

        public bool CreateNotTransaction(List<RatingParticipantsModel> ratingParticipants)
        {
            if (ratingParticipants == null) return false;
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("RatingID", typeof(string));
            dt.Columns.Add("UserID", typeof(string));
            dt.Columns.Add("DepartmentID", typeof(string));
            dt.Columns.Add("IsDeleted", typeof(bool));
            dt.Columns.Add("DeletedBy", typeof(string));
            dt.Columns.Add("DeletedDate", typeof(DateTime));

            foreach (var ratingP in ratingParticipants)
            {
                dt.Rows.Add(
                    ratingP.ID,
                    ratingP.RatingID,
                    ratingP.UserID,
                    ratingP.DepartmentID,
                    null,
                    null,
                    null
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@ValuesRatingParticipants", dt.AsTableValuedParameter("dbo.RatingParticipantType"));
            string sp = "dbo.SP_InsertRatingParticipants";
            int rowsAffected = _iCore2Context.Execute(sp, parameters, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

        public bool DeleteNotTransaction(string id)
        {
            if (id == null) return false;
            int execute = _iCore2Context.Execute($@"DELETE FROM RatingParticipants WHERE ID = @ID", new { ID = id });
            return execute > 0;
        }

        public bool Delete(string id, IDbTransaction tran = null)
        {
            if (id == null) return false;
            int execute = _iCore2Context.ExecuteWithTransaction($@"DELETE FROM RatingParticipants WHERE ID = @ID", new { ID = id }, tran);
            return execute > 0;
        }

        public List<RatingParticipantsModel> GetByRatingId(string ratingId)
        {
            List<RatingParticipantsModel> data = _iCore2Context.Query<RatingParticipantsModel>($@"
                SELECT * FROM RatingParticipants WHERE RatingID = @RatingID AND ISNULL(IsDeleted,0) = 0
            ", new {RatingID = ratingId}).ToList();

            return data;
        }
    }
}
