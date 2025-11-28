using AIDI.Dapper.Interfaces;
using AIDI.Define;
using Dapper;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace AIDI.Dapper
{
    public class Core2Context : ICore2Context
    {
        public readonly IDbConnection _iDbConnection;
        public readonly IConfiguration _iConfiguration;

        public Core2Context()
        {
            _iDbConnection = new SqlConnection(ConnectionConstants.CORE_CONNECTION2_STRING);

            SimpleCRUD.SetDialect(SimpleCRUD.Dialect.SQLServer);
        }

        public Core2Context(IDbConnection iDbConnection)
        {
            SimpleCRUD.SetDialect(SimpleCRUD.Dialect.SQLServer);
        }

        public void Dispose()
        {
            if (_iDbConnection != null)
            {
                try
                {
                    _iDbConnection.Close();
                }
                catch { }

                try
                {
                    _iDbConnection.Dispose();
                }
                catch { }
            }
        }

        public int InsertWithIdInt<T>(T _params)
        {
            if (_iDbConnection.State == ConnectionState.Closed)
            {
                try
                {
                    _iDbConnection.Open();
                }
                catch { }
            }

            IDbTransaction idbTransaction = _iDbConnection.BeginTransaction();

            try
            {
                int id = _iDbConnection.Insert<int, T>(_params, idbTransaction);

                idbTransaction.Commit();

                return id;
            }
            catch (Exception ex)
            {
                idbTransaction.Rollback();

                throw ex;
            }
        }

        public string Insert<T>(T _params)
        {
            if (_iDbConnection.State == ConnectionState.Closed)
            {
                try
                {
                    _iDbConnection.Open();
                }
                catch { }
            }

            IDbTransaction idbTransaction = _iDbConnection.BeginTransaction();

            try
            {
                string id = _iDbConnection.Insert<string, T>(_params, idbTransaction);

                idbTransaction.Commit();

                return id;
            }
            catch (Exception ex)
            {
                idbTransaction.Rollback();

                throw ex;
            }
        }

        public int Execute(string sql, object param = null)
        {
            if (_iDbConnection.State == ConnectionState.Closed)
            {
                try
                {
                    _iDbConnection.Open();
                }
                catch { }
            }

            IDbTransaction idbTransaction = _iDbConnection.BeginTransaction();

            try
            {
                int execute = _iDbConnection.Execute(sql, param, idbTransaction);

                idbTransaction.Commit();

                return execute;
            }
            catch (Exception ex)
            {
                idbTransaction.Rollback();

                throw ex;
            }
        }

        public int Execute(string sql, object param = null, CommandType? commandType = null)
        {
            if (_iDbConnection.State == ConnectionState.Closed)
            {
                try
                {
                    _iDbConnection.Open();
                }
                catch { }
            }

            IDbTransaction idbTransaction = _iDbConnection.BeginTransaction();

            try
            {
                int execute = _iDbConnection.Execute(sql, param, idbTransaction, commandType: commandType);

                idbTransaction.Commit();

                return execute;
            }
            catch (Exception ex)
            {
                idbTransaction.Rollback();

                throw ex;
            }
        }

        public IEnumerable<TModel> Query<TModel>(string sql, object param = null)
        {
            IEnumerable<TModel> list = new List<TModel>();

            if (_iDbConnection.State == ConnectionState.Closed)
            {
                try
                {
                    _iDbConnection.Open();
                }
                catch { }
            }

            try
            {
                list = _iDbConnection.Query<TModel>(sql, param).AsEnumerable();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return list;
        }

        public int Update<T>(T _params)
        {
            int update = -1;

            if (_iDbConnection.State == ConnectionState.Closed)
            {
                try
                {
                    _iDbConnection.Open();
                }
                catch { }
            }

            IDbTransaction idbTransaction = _iDbConnection.BeginTransaction();

            try
            {
                update = _iDbConnection.Update<T>(_params, idbTransaction);

                idbTransaction.Commit();

                return update;
            }
            catch (Exception ex)
            {
                idbTransaction.Rollback();

                throw ex;
            }
        }

        public IDbTransaction BeginTransaction()
        {
            if (_iDbConnection.State == ConnectionState.Closed)
            {
                _iDbConnection.Open();
            }

            IDbTransaction iDBTransaction = _iDbConnection.BeginTransaction();

            return iDBTransaction;
        }

        public int ExecuteWithTransaction(string querySQL, object _params = null, IDbTransaction iDbTransaction = null, CommandType? commandType = null)
        {
            bool isTransactionExternal = iDbTransaction != null;

            IDbTransaction transaction = iDbTransaction;

            if (_iDbConnection.State == ConnectionState.Closed)
            {
                _iDbConnection.Open();
            }

            if (!isTransactionExternal)
            {
                transaction = _iDbConnection.BeginTransaction();
            }

            try
            {
                int execute = _iDbConnection.Execute(querySQL, _params, iDbTransaction, commandType: commandType);

                if (!isTransactionExternal)
                {
                    transaction.Commit();
                }

                return execute;
            }
            catch (Exception ex)
            {
                if (!isTransactionExternal)
                {
                    transaction?.Rollback();
                }

                throw;
            }
        }
    
    
    }
}
