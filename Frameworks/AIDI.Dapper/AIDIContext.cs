using Dapper;
using Dapper.Contrib.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using AIDI.Dapper.Interfaces;
using AIDI.Helpers;
using AIDI.Define;
using Microsoft.Extensions.Configuration;
using Z.Dapper.Plus;

namespace AIDI.Dapper
{
    public class AIDIContext : IAIDIContext
    {
        public readonly IDbConnection _connection;
        public readonly IConfiguration config;

        public AIDIContext()
        {
            _connection = new SqlConnection(ConnectionConstants.CORE_CONNECTION_STRING);

            SimpleCRUD.SetDialect(SimpleCRUD.Dialect.SQLServer);
        }

        public AIDIContext(IDbConnection db)
        {
            _connection = db;

            SimpleCRUD.SetDialect(SimpleCRUD.Dialect.SQLServer);
        }

        public IEnumerable<TModel> Query<TModel>(string sql, object param = null)
        {
            if (_connection.State == ConnectionState.Closed)
                _connection.Open();

            return _connection.Query<TModel>(sql, param).AsEnumerable();
        }

        public void Execute(string sql, object param = null)
        {
            if (_connection.State == ConnectionState.Closed)
                _connection.Open();

            _connection.Execute(sql, param);
        }
        public async Task ExecuteAsync(string sql, object param = null)
        {
            if (_connection.State == ConnectionState.Closed)
                _connection.Open();

            await _connection.ExecuteAsync(sql, param);
        }

        public T Get<T>(object id)
        {
            try
            {
                string sql = $@"select * from dbo.[{TableName<T>()}] where ID='{id}'";
                if (_connection.State == ConnectionState.Closed)
                    _connection.Open();

                var tmp = _connection.Query<T>(sql, new { id = id }).FirstOrDefault();

                return tmp;
            }
            catch (Exception ex)
            {
                throw;
            }

        }
        public T Find<T>(string condition, object obj = null)
        {
            string sql = $@"select * from dbo.{TableName<T>()} where {condition}";
            if (_connection.State == ConnectionState.Closed)
                _connection.Open();

            return _connection.Query<T>(sql, obj).FirstOrDefault();
        }

        public IEnumerable<T> GetAll<T>(string conditions = null, object parms = null, string orderBy = "", int? page = null, int? limit = PageSizeConstants.DEFAULT)
        {
            string sql = $@"select * from dbo.{TableName<T>()} WITH(NOLOCK)";

            if (!string.IsNullOrWhiteSpace(conditions))
            {
                sql += $@" where {conditions}";
            }

            if (!string.IsNullOrWhiteSpace(orderBy))
            {
                sql += $@" Order By {orderBy}";
            }

            if (page >= 0)
            {
                sql += $@" OFFSET {page * limit} ROWS
                        FETCH NEXT  {limit} ROWS ONLY";
            }

            if (_connection.State == ConnectionState.Closed)
                _connection.Open();
            return _connection.Query<T>(sql, parms).ToList();
        }
        public int Count(string from, string condition = null, object parms = null)
        {
            string sql = $@"select count(1) from dbo.{from} ";
            if (!string.IsNullOrWhiteSpace(condition))
            {
                sql += $@" where {condition}";
            }

            if (_connection.State == ConnectionState.Closed)
                _connection.Open();
            return _connection.Query<int>(sql, parms).FirstOrDefault();
        }

        public IEnumerable<T> GetAll<T>(string select, string from, string conditions = null, object parms = null, string orderBy = "CreatedDate DESC", int? page = null, int? limit = 50)
        {
            if (string.IsNullOrWhiteSpace(from))
            {
                from = TableName<T>() + " with(nolock)";
            }
            string sql = $@"select {select} from {from} ";

            if (!string.IsNullOrWhiteSpace(conditions))
            {
                sql += $@" where {conditions}";
            }
            if (!string.IsNullOrWhiteSpace(orderBy))
            {
                sql += $@" Order By {orderBy}";
            }
            if (page >= 0)
            {
                sql += $@" OFFSET {page * limit} ROWS
                        FETCH NEXT  {limit} ROWS ONLY";
            }

            if (_connection.State == ConnectionState.Closed)
                _connection.Open();
            return _connection.Query<T>(sql, parms).ToList();
        }
        public int Execute(string sp, object parms, IDbTransaction transaction = null)
        {
            int row = 0;
            try
            {
                if (_connection.State == ConnectionState.Closed)
                    _connection.Open();

                if (transaction != null)
                {
                    try
                    {
                        row = _connection.Execute(sp, parms, transaction);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw ex;
                    }
                    finally
                    {
                        transaction.Dispose();
                    }
                }
                else
                {
                    try
                    {
                        row = _connection.Execute(sp, parms);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (_connection.State == ConnectionState.Open)
                    _connection.Close();
            }

            return row;
        }

        public bool Insert<T>(T parms, IDbTransaction transaction = null)
        {
            bool result = false;
            try
            {
                string sql = string.Format(ObjectHelper.Insert<T>(), TableName<T>());

                if (_connection.State == ConnectionState.Closed)
                    _connection.Open();
                if (transaction != null)
                {
                    try
                    {
                        var rows = _connection.Insert<string, T>(parms, transaction);
                        result = true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw ex;
                    }
                }
                else
                {
                    try
                    {
                        var rows = _connection.Insert<string, T>(parms);
                        result = true;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (_connection.State == ConnectionState.Open)
                    _connection.Close();
            }

            return result;
        }

        public IEnumerable<T> Query<T>(string sql, object parms, IDbTransaction transaction = null)
        {
            IEnumerable<T> result;

            try
            {
                if (_connection.State == ConnectionState.Closed)
                    _connection.Open();
                if (transaction != null)
                {
                    try
                    {
                        result = _connection.Query<T>(sql, parms, transaction).AsEnumerable();
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw ex;
                    }
                }
                else
                {
                    try
                    {
                        result = _connection.Query<T>(sql, parms).AsEnumerable();
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (_connection.State == ConnectionState.Open)
                    _connection.Close();
            }

            return result;
        }

        public IEnumerable<T> Query<T>(string sql, object parms, int? page = null, int? limit = 50)
        {
            IEnumerable<T> result;

            try
            {
                if (page >= 0)
                {
                    sql += $@" OFFSET {page * limit} ROWS
                        FETCH NEXT  {limit} ROWS ONLY";
                }

                if (_connection.State == ConnectionState.Closed)
                    _connection.Open();

                try
                {
                    result = _connection.Query<T>(sql, parms).AsEnumerable();
                }
                catch (Exception ex)
                {
                    throw ex;
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (_connection.State == ConnectionState.Open)
                    _connection.Close();
            }

            return result;
        }
        public async Task<bool> InsertsAsync<T>(T parms, IDbTransaction transaction = null)
        {
            bool result = false;

            try
            {
                string sql = string.Format(ObjectHelper.Insert<T>(), TableName<T>());
                if (_connection.State == ConnectionState.Closed)
                    _connection.Open();
                if (transaction != null)
                {
                    try
                    {
                        var rows = await _connection.InsertAsync<string, T>(parms, transaction);
                        result = true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw ex;
                    }
                }
                else
                {
                    try
                    {
                        var rows = await _connection.InsertAsync<string, T>(parms);
                        result = true;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (_connection.State == ConnectionState.Open)
                    _connection.Close();
            }

            return result;
        }
        public int Update<T>(T parms, IDbTransaction transaction = null)
        {
            int result = 0;
            try
            {

                if (_connection.State == ConnectionState.Closed)
                    _connection.Open();
                if (transaction != null)
                {
                    try
                    {
                        result = _connection.Update(parms, transaction);
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw ex;
                    }
                }
                else
                {
                    try
                    {
                        result = _connection.Update(parms);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (_connection.State == ConnectionState.Open)
                    _connection.Close();
            }

            return result;
        }

        public async Task<int> UpdatesAsync<T>(T parms, IDbTransaction transaction = null)
        {
            int result = 0;

            try
            {

                if (_connection.State == ConnectionState.Closed)
                    _connection.Open();
                if (transaction != null)
                {
                    try
                    {
                        result = await _connection.UpdateAsync(parms, transaction);
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw ex;
                    }
                }
                else
                {
                    try
                    {
                        result = await _connection.UpdateAsync(parms);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (_connection.State == ConnectionState.Open)
                    _connection.Close();
            }

            return result;
        }
        public bool Deactivate<T>(object id)
        {
            var result = false;
            try
            {
                var sql = $@"update [" + TableName<T>() + "] set IsActive = 0 where ID = @ID";
                var resultDb = _connection.Execute(sql, new { ID = id });
                result = true;
            }
            catch (Exception ex)
            {

            }
            return result;
        }

        public async Task<bool> DeactivateAsync<T>(object id)
        {
            var result = false;
            try
            {
                var sql = $@"update [" + TableName<T>() + "] set IsActive = 0 where ID = @ID";
                var resultDb = await _connection.ExecuteAsync(sql, new { ID = id });
                result = true;
            }
            catch (Exception ex)
            {

            }
            return result;
        }

        public bool Delete<T>(object id)
        {
            var result = false;
            try
            {
                string sql = $@"delete {TableName<T>()} where ID=@id";
                if (_connection.State == ConnectionState.Closed)
                    _connection.Open();

                var rows = _connection.Execute(sql, new { id = id });
                result = rows > 0 ? true : false;
            }
            catch (Exception ex)
            {

            }
            return result;
        }

        public async Task<bool> DeleteAsync<T>(object id)
        {
            var result = false;
            try
            {
                string sql = $@"delete {TableName<T>()} where ID=@id";
                if (_connection.State == ConnectionState.Closed)
                    _connection.Open();

                var rows = await _connection.ExecuteAsync(sql, new { id = id });
                result = rows > 0 ? true : false;
            }
            catch (Exception ex)
            {

            }
            return result;
        }
        protected string TableName<T>()
        {
            // Check if we've already set our custom table mapper to TableNameMapper.
            if (SqlMapperExtensions.TableNameMapper != null)
                return SqlMapperExtensions.TableNameMapper(typeof(T));

            // If not, we can use Dapper default method "SqlMapperExtensions.GetTableName(Type type)" which is unfortunately private, that's why we have to call it via reflection.
            string getTableName = "GetTableName";
            MethodInfo getTableNameMethod = typeof(SqlMapperExtensions).GetMethod(getTableName, BindingFlags.NonPublic | BindingFlags.Static);

            if (getTableNameMethod == null)
                throw new ArgumentOutOfRangeException($"Method '{getTableName}' is not found in '{nameof(SqlMapperExtensions)}' class.");

            return getTableNameMethod.Invoke(null, new object[] { typeof(T) }) as string;
        }
        public void Dispose()
        {
            _connection.Dispose();
        }

        public TKey Insert<TKey, T>(T parms, IDbTransaction transaction = null)
        {
            TKey result;
            try
            {
                string sql = string.Format(ObjectHelper.Insert<T>(), TableName<T>());

                if (_connection.State == ConnectionState.Closed)
                    _connection.Open();
                if (transaction != null)
                {
                    try
                    {
                        result = _connection.Insert<TKey, T>(parms, transaction);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw ex;
                    }
                }
                else
                {
                    try
                    {
                        result = _connection.Insert<TKey, T>(parms);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (_connection.State == ConnectionState.Open)
                    _connection.Close();
            }

            return result;
        }

        Task<IEnumerable<string>> IAIDIContext.InsertsAsync<T>(IEnumerable<T> parms, IDbTransaction transaction)
        {
            throw new NotImplementedException();
        }

        public bool InsertMany<T>(IEnumerable<T> parms, IDbTransaction transaction = null)
        {
            bool result = false;
            try
            {
                DataTable dt = parms.ToDataTable();
                using (SqlBulkCopy sqlBulk = new SqlBulkCopy((SqlConnection)_connection))
                {
                    if (_connection.State != ConnectionState.Open)
                    {
                        _connection.Open();
                    }
                    sqlBulk.DestinationTableName = TableName<T>();
                    foreach (DataColumn column in dt.Columns)
                    {
                        sqlBulk.ColumnMappings.Add(column.ColumnName, column.ColumnName);
                    }
                    sqlBulk.WriteToServer(dt);
                }
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (_connection.State == ConnectionState.Open)
                    _connection.Close();
            }

            return result;
        }

        public bool UpdateMany<T>(IEnumerable<T> parms, IDbTransaction transaction = null)
        {
            bool result = false;
            try
            {
                string sql = string.Format(ObjectHelper.Insert<T>(), TableName<T>());

                if (_connection.State != ConnectionState.Open)
                {
                    _connection.Open();
                }

                if (transaction != null)
                {
                    try
                    {
                        var rows = _connection.BulkUpdate<T>(parms);
                        result = true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw ex;
                    }
                }
                else
                {
                    try
                    {
                        var rows = _connection.BulkUpdate<T>(parms);
                        result = true;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (_connection.State == ConnectionState.Open)
                    _connection.Close();
            }

            return result;
        }

    }
}
