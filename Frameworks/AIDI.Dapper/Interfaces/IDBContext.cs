using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Dapper.Interfaces
{
    public interface IDBContext : IDisposable
    {
        int Execute(string sql, object param = null);

        IEnumerable<TModel> Query<TModel>(string sql, object param = null);

        int InsertWithIdInt<T>(T _params);

        int Update<T>(T _params);

        string Insert<T>(T _params);


    }
}
