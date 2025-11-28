
using AIDI.Dapper.Interfaces;
using AIDI.JS.EvaluationCriterias;
using AIDI.Model.Databases.EvaluationCriterias;
using System.Collections.Generic;
using System.Linq;

namespace AIDI.Core.Services.EvaluationCriterias
{
    public interface IEvaluationCriteriasService
    {
        public List<EvaluationCriteriasDropdownJS> EvaluationCriteriasDropdown();

        public List<EvaluationCriteriasModel> ListEvaluationCriterias(int sortOpt);

        public EvaluationCriteriasModel GetById(string id);

        public bool ChangeStatus(string id, bool isActive);

        public List<EvaluationCriteriasModel> CheckCriteria(List<string> ids);
    }

    public class EvaluationCriteriasService : IEvaluationCriteriasService
    {
        private readonly ICore2Context _iCore2Context;

        public EvaluationCriteriasService(ICore2Context iCore2Context) 
        {
            _iCore2Context = iCore2Context;
        }

        public List<EvaluationCriteriasModel> ListEvaluationCriterias (int sortOpt)
        {
            List<EvaluationCriteriasModel> list = _iCore2Context.Query<EvaluationCriteriasModel>(@"
                   EXEC SP_GetEvaluationCriterias @SortOpt
            ", new
            {
                SortOpt = sortOpt,
            }).ToList();

            return list;
        }

        public List<EvaluationCriteriasDropdownJS> EvaluationCriteriasDropdown()
        {
            List<EvaluationCriteriasDropdownJS> options = _iCore2Context.Query<EvaluationCriteriasDropdownJS>("SELECT [Name], ID FROM EvaluationCriterias WHERE IsActive = 1").ToList();
            return options;
        }

        public bool ChangeStatus(string id, bool isActive)
        {
            int execute = _iCore2Context.Execute("Update EvaluationCriterias SET IsActive = @IsActive Where ID = @ID", new {
                ID = id,
                IsActive = !isActive,
            });

            return execute > 0;
        }

        public EvaluationCriteriasModel GetById(string id)
        {
            EvaluationCriteriasModel list = _iCore2Context.Query<EvaluationCriteriasModel>(@"
                   SELECT * FROM EvaluationCriterias WHERE ID = @ID 
            ", new 
            {
               ID = id
            }).FirstOrDefault();

            return list;
        }

        //public List<EvaluationCriteriasModel> CheckCriteria(List<string> criteriaIds)
        //{
        //    string ids = string.Join(", ", criteriaIds.Select(x => $"'{x}'"));
        //    List<EvaluationCriteriasModel> data = _iCore2Context.Query<EvaluationCriteriasModel>(
        //        $@"SELECT * FROM EvaluationCriterias WHERE ID IN ({ids})"
        //    ).ToList();
        //    return data;
        //}

        public List<EvaluationCriteriasModel> CheckCriteria(List<string> criteriaIds)
        {
            string sql = @"
                SELECT *
                FROM EvaluationCriterias
                WHERE ID IN @Ids;
            ";

            List<EvaluationCriteriasModel> data = _iCore2Context.Query<EvaluationCriteriasModel>(
                sql,
                new
                {
                    Ids = criteriaIds
                }
            ).ToList();

            return data;
        }

    }
}
