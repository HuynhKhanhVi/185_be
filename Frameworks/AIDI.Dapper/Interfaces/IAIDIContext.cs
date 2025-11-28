
using AIDI.Define;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace AIDI.Dapper.Interfaces
{
    public partial interface IAIDIContext : IDisposable
    {  // IDbConnection connection;
        void Execute(string sql, object param = null);
        Task ExecuteAsync(string sql, object param = null);
        IEnumerable<TModel> Query<TModel>(string sql, object param = null);
        T Get<T>(object id);
        T Find<T>(string condition, object obj = null);
        IEnumerable<T> GetAll<T>(string conditions = null, object parms = null, string orderBy = "", int? page = null, int? limit = PageSizeConstants.DEFAULT);
        IEnumerable<T> GetAll<T>(string select, string from, string conditions = null, object parms = null, string orderBy = "", int? page = null, int? limit = PageSizeConstants.DEFAULT);
        int Count(string from, string condition = null, object parms = null);
        int Execute(string sp, object parms, IDbTransaction transaction = null);
        IEnumerable<T> Query<T>(string sp, object parms, IDbTransaction transaction = null);
        IEnumerable<T> Query<T>(string sp, object parms, int? page = null, int? limit = PageSizeConstants.DEFAULT);
        bool Insert<T>(T parms, IDbTransaction transaction = null);
        TKey Insert<TKey, T>(T parms, IDbTransaction transaction = null);
        bool InsertMany<T>(IEnumerable<T> parms, IDbTransaction transaction = null);
        Task<IEnumerable<string>> InsertsAsync<T>(IEnumerable<T> parms, IDbTransaction transaction = null);
        int Update<T>(T parms, IDbTransaction transaction = null);
        Task<int> UpdatesAsync<T>(T parms, IDbTransaction transaction = null);
        bool UpdateMany<T>(IEnumerable<T> parms, IDbTransaction transaction = null);
        bool Deactivate<T>(object id);
        Task<bool> DeactivateAsync<T>(object id);
        bool Delete<T>(object id);
        Task<bool> DeleteAsync<T>(object id);
    }
}
