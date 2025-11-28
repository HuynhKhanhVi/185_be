using AIDI.Define;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace AIDI.Dapper.Interfaces
{
    public partial interface IEntityService<T> : IDisposable
    {
        T Get(object id);

        T Find(string condition, object parms);

        IEnumerable<T> GetAll(string condition = null, object parms = null,string orderBy="", int? page = null, int? limit = PageSizeConstants.DEFAULT);

        IEnumerable<T> GetAll(string select, string from, string condition = null, object parms = null, string orderBy = " CreatedDate DESC ", int? page = null, int? limit = PageSizeConstants.DEFAULT);

        int Count(string from ="",string condition = null, object parms = null);

        bool Inserts(T parms, IDbTransaction transaction = null);

        Task<bool> InsertsAsync(T parms, IDbTransaction transaction = null);

        int Updates(T parms, IDbTransaction transaction = null);

        Task<int> UpdatesAsync(T parms, IDbTransaction transaction = null);

        bool Deactivate(object id);

        Task<bool> DeactivateAsync(object id);

        bool Delete(object id);

        Task<bool> DeleteAsync(object id);

    }
}
