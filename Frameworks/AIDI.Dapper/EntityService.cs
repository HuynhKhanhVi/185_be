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

namespace AIDI.Dapper
{
    public class EntityService<T> : IEntityService<T>
    {
        public readonly IDbConnection _connection;

        public EntityService()
        {
            _connection = new SqlConnection(ConnectionConstants.CORE_CONNECTION2_STRING);

            SimpleCRUD.SetDialect(SimpleCRUD.Dialect.SQLServer);
        }
        public EntityService(IDbConnection db)
        {
            _connection = db;

            SimpleCRUD.SetDialect(SimpleCRUD.Dialect.SQLServer);
        }

        public void Dispose()
        {
            _connection.Dispose();
        }

        public T Get(object id)
        {
            string sql = $@" SELECT * FROM {TableName()} WITH(NOLOCK) WHERE ID = @ID";

            if (_connection.State == ConnectionState.Closed)
            {
                _connection.Open();
            }

            return _connection.Query<T>(sql, new { ID = id }).FirstOrDefault();
        }

        public T Find(string condition, object parms)
        {
            string sql = $@" SELECT * FROM {TableName()} WITH(NOLOCK) ";

            if (!string.IsNullOrWhiteSpace(condition))
            {
                sql += $@" WHERE {condition}";
            }

            var result = _connection.Query<T>(sql, parms).FirstOrDefault();

            return result;
        }

        public IEnumerable<T> GetAll(string condition = null, object parms = null, string orderBy = "ID", int? page = null, int? limit = PageSizeConstants.DEFAULT)
        {
            string sql = $@" SELECT * FROM {TableName()} WITH(NOLOCK) ";

            if (!string.IsNullOrWhiteSpace(condition))
            {
                sql += $@" WHERE {condition}";
            }

            if (!string.IsNullOrWhiteSpace(orderBy))
            {
                sql += $@" ORDER BY {orderBy}";
            }

            if (page >= 0)
            {
                sql += $@" OFFSET {page * limit} ROWS FETCH NEXT  {limit} ROWS ONLY";
            }

            if (_connection.State == ConnectionState.Closed)
            {
                _connection.Open();
            }

            return _connection.Query<T>(sql, parms).ToList();
        }

        public IEnumerable<T> GetAll(string select, string from, string condition = null,
           object parms = null, string orderBy = " CREATEDDATE DESC ", int? page = null, int? limit = 50)
        {
            if (string.IsNullOrWhiteSpace(from))
            {
                from = TableName() + " WITH(NOLOCK) ";
            }
            string sql = $@" SELECT {select} FROM {from} ";

            if (!string.IsNullOrWhiteSpace(condition))
            {
                sql += $@" WHERE {condition}";
            }
            if (!string.IsNullOrWhiteSpace(orderBy))
            {
                sql += $@" ORDER BY {orderBy}";
            }
            if (page >= 0)
            {
                sql += $@" OFFSET {page * limit} ROWS FETCH NEXT {limit} ROWS ONLY";
            }

            if (_connection.State == ConnectionState.Closed)
            {
                _connection.Open();
            }

            return _connection.Query<T>(sql, parms).ToList();
        }

        public int Count(string from, string condition = null, object parms = null)
        {
            from = string.IsNullOrWhiteSpace(from) ? TableName() : from;

            string sql = $@" SELECT COUNT(1) FROM {from} ";

            if (!string.IsNullOrWhiteSpace(condition))
            {
                sql += $@" WHERE {condition}";
            }

            if (_connection.State == ConnectionState.Closed)
            {
                _connection.Open();
            }

            return _connection.Query<int>(sql, parms).FirstOrDefault();
        }

        public bool Inserts(T parms, IDbTransaction transaction = null)
        {
            bool result = false;

            try
            {
                if (_connection.State == ConnectionState.Closed)
                {
                    _connection.Open();
                }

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
                {
                    _connection.Close();
                }
            }

            return result;
        }

        public async Task<bool> InsertsAsync(T parms, IDbTransaction transaction = null)
        {
            bool result = false;

            try
            {
                string sql = string.Format(ObjectHelper.Insert<T>(), TableName());

                if (_connection.State == ConnectionState.Closed)
                {
                    _connection.Open();
                }

                if (transaction != null)
                {
                    try
                    {
                        var rows = _connection.InsertAsync<string, T>(parms);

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
                        var rows = _connection.InsertAsync<string, T>(parms);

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
                {
                    _connection.Close();
                }
            }

            return result;
        }

        public int Updates(T parms, IDbTransaction transaction = null)
        {
            int result = 0;

            try
            {
                if (_connection.State == ConnectionState.Closed)
                {
                    _connection.Open();
                }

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
                {
                    _connection.Close();
                }
            }

            return result;
        }

        public async Task<int> UpdatesAsync(T parms, IDbTransaction transaction = null)
        {
            int result = 0;

            try
            {
                if (_connection.State == ConnectionState.Closed)
                {
                    _connection.Open();
                }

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
                {
                    _connection.Close();
                }
            }

            return result;
        }
        public bool Delete(object id)
        {
            var result = false;

            try
            {
                string sql = $@" DELETE {TableName()} WHERE ID = @ID ";

                if (_connection.State == ConnectionState.Closed)
                {
                    _connection.Open();
                }

                var rows = _connection.Execute(sql, new { ID = id });

                result = rows > 0 ? true : false;
            }
            catch (Exception ex)
            {

            }

            return result;
        }

        public async Task<bool> DeleteAsync(object id)
        {
            var result = false;

            try
            {
                string sql = $@" DELETE {TableName()} WHERE ID = @ID";

                if (_connection.State == ConnectionState.Closed)
                {
                    _connection.Open();
                }

                var rows = await _connection.ExecuteAsync(sql, new { id = id });

                result = rows > 0 ? true : false;
            }
            catch (Exception ex)
            {

            }

            return result;
        }

        protected string TableName()
        {
            // Check if we've already set our custom table mapper to TableNameMapper.
            if (SqlMapperExtensions.TableNameMapper != null)
            {
                return SqlMapperExtensions.TableNameMapper(typeof(T));
            }

            // If not, we can use Dapper default method "SqlMapperExtensions.GetTableName(Type type)" which is unfortunately private, that's why we have to call it via reflection.
            string getTableName = "GetTableName";

            MethodInfo getTableNameMethod = typeof(SqlMapperExtensions).GetMethod(getTableName, BindingFlags.NonPublic | BindingFlags.Static);

            if (getTableNameMethod == null)
            {
                throw new ArgumentOutOfRangeException($"Method '{getTableName}' is not found in '{nameof(SqlMapperExtensions)}' class.");
            }

            return getTableNameMethod.Invoke(null, new object[] { typeof(T) }) as string;
        }

        public bool Deactivate(object id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeactivateAsync(object id)
        {
            throw new NotImplementedException();
        }
    }
}
