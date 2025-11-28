using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.RatingParticipantsExclude;
using AIDI.Model.Databases.Users;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.RatingParticipantsExclude
{
    public interface IRatingParticipantsExcludeService
    {
        bool Insert(string ratingId, List<string> listUserIds, IDbTransaction iDBTransaction = null);

        bool Delete(List<string> usersId);

        List<RatingParticipantsExcludeModel> GetList(string ratingId);

        List<UserModel> GetRatingParticipantExclude(string ratingId);

        bool DeleteByRatingId(string ratingId, IDbTransaction iDBTransaction = null);
        bool DeleteNotTransaction(string ratingId, string userId);
    }

    public class RatingParticipantsExcludeService : IRatingParticipantsExcludeService
    {
        private readonly ICore2Context _iCore2Context;
        public RatingParticipantsExcludeService(ICore2Context iCore2Context) 
        {
            _iCore2Context = iCore2Context;
        }

        public bool Delete(List<string> userIds)
        {
            var idsStr = string.Join(", ", userIds.Select(x => $"'{x}'"));
            int execute = _iCore2Context.Execute($@"
                UPDATE RatingParticipantsExclude
                SET IsDeleted = 1
                WHERE ID IN ({idsStr})
            ");

            return execute > 0;
        }

        public bool DeleteByRatingId(string ratingId, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction($@"
                DELETE FROM RatingParticipantsExclude WHERE RatingID = @RatingID
            ", new { RatingID = ratingId }, iDBTransaction);

            return execute >= 0;
        }

        public bool DeleteNotTransaction(string ratingId, string userId)
        {
            int execute = _iCore2Context.Execute($@"
                DELETE FROM RatingParticipantsExclude WHERE RatingID = @RatingID AND UserID = @UserID
            ", new { RatingID = ratingId, UserID = userId });

            return execute >= 0;
        }

        public List<RatingParticipantsExcludeModel> GetList(string ratingId)
        {
            List<RatingParticipantsExcludeModel> data = _iCore2Context.Query<RatingParticipantsExcludeModel>($@"
                SELECT * FROM RatingParticipantsExclude WHERE RatingID = @RatingID AND ISNULL(IsDeleted, 0) = 0
            ", new {
                RatingID = ratingId
            }).ToList();

            return data;
        }

        public List<UserModel> GetRatingParticipantExclude(string ratingId)
        {
            List<UserModel> data = _iCore2Context.Query<UserModel>($@"
                SELECT 
                U.ID,
                U.FullName,
                SF.[File] AS Avatar,
                (
                    SELECT D.[Name]
                    FROM UserConcurrentlies UC
                    JOIN Departments D ON D.ID = UC.DepartmentID
                    WHERE UC.UserID = U.ID 
                      AND D.ID IS NOT NULL
                    FOR JSON PATH
                ) AS Departments,
                (
                    SELECT R.[Name]
                    FROM UserConcurrentlies UC
                    JOIN Roles R ON R.ID = UC.RoleID
                    WHERE UC.UserID = U.ID 
                      AND R.ID IS NOT NULL
                    GROUP BY R.[Name]
                    FOR JSON PATH
                ) AS Roles
            FROM Staffs AS S 
            JOIN Users AS U ON U.ID = S.UserID 
            JOIN RatingParticipantsExclude RPE ON RPE.UserID = U.ID
            JOIN (
                SELECT SF1.*
                FROM StaffFiles SF1
                WHERE SF1.TypeFile = 0 
                  AND ISNULL(SF1.IsDeleted, 0) = 0
            ) SF ON SF.StaffID = S.ID
            WHERE ISNULL(U.IsDeleted, 0) = 0 
              AND U.[Status] = 1
              AND EXISTS (
                    SELECT 1
                    FROM UserConcurrentlies UC
                    JOIN Departments D ON D.ID = UC.DepartmentID
                    WHERE UC.UserID = U.ID 
                      AND D.ID IS NOT NULL
              ) AND RPE.RatingID = @RatingID
            ", new { RatingID = ratingId }).ToList();

            return data;
        }

        public bool Insert(string ratingId, List<string> listUserIds, IDbTransaction iDBTransaction = null)
        {
            string payload = JsonConvert.SerializeObject(listUserIds, Formatting.None);

            int execute = _iCore2Context.ExecuteWithTransaction(@"
                DECLARE @json nvarchar(max) = @Payload;

                INSERT INTO RatingParticipantsExclude (RatingID, UserID)
                SELECT 
                    @RatingID AS RatingID,
                    [value] AS UserID
                FROM OPENJSON(@json);
            ", new
            {
                RatingID = ratingId,
                Payload = payload
            }, iDBTransaction);

            return execute > 0;
        }

    }
}
