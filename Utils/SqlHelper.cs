using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Dapper;
using System.Linq;

namespace JobSettingSystem.Utils
{
    public class SqlHelper
    {
        private readonly string _connectionString;
    

        public SqlHelper(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        //返回具体的 SqlConnection（支持 OpenAsync）
        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);
        // ===== 查询：返回 List<T> =====
        public List<T> Query<T>(string sql)
        {
            using var connection = CreateConnection();
            return connection.Query<T>(sql).ToList();
        }

        // ===== 查询单个对象 =====
        public T QueryFirstOrDefault<T>(string sql)
        {
            using var connection = CreateConnection();
            return  connection.QueryFirstOrDefault<T>(sql);
        }

        // ===== 执行非查询命令（INSERT/UPDATE/DELETE）=====
        public int Execute(string sql)
        {
            using var connection = CreateConnection();
            return  connection.Execute(sql);
        }

        // ===== 执行并返回动态结果（如 COUNT、SUM 等）=====
        public T ExecuteScalar<T>(string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null)
        {
            using var connection = CreateConnection();
            return  connection.ExecuteScalar<T>(sql, param, transaction, commandTimeout);
        }

        // ===== 支持事务的操作（传入 Action）=====
        public T UseTransaction<T>(Func<IDbConnection, IDbTransaction, T> action)
        {
            using var connection = CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();
            try
            {
                var result = action(connection, transaction);
                transaction.Commit();
                return result;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // ===== 无返回值的事务 =====
        public void UseTransaction(Func<IDbConnection, IDbTransaction, Task> action)
        {
            using var connection = CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();
            try
            {
                action(connection, transaction);
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
