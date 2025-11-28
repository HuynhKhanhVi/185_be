using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Dapper.Interfaces
{
    public interface ICore2Context : IDBContext
    {
        int ExecuteWithTransaction(string querySQL, object _params = null, IDbTransaction iDBTransaction = null, CommandType? commandType = null);

        int Execute(string sql, object param = null, CommandType? commandType = null);

        IDbTransaction BeginTransaction();
    }
}
