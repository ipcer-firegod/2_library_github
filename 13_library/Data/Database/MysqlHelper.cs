using _13_library.Core.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Data.Database
{
    public class MysqlHelper : IDatabaseHelper
    {
        private readonly string _connectionString;
        private readonly ILogger<MysqlHelper> _logger;

        public MysqlHelper(IConfiguration configuration, ILogger<MysqlHelper> logger) //My S qlHelper必须有返回值·
        {
            // 直接使用配置键名，移除 AppConstants 依赖
            var connectionString = configuration.GetConnectionString("BookManagementDb");

            /* if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("数据库连接字符串未配置");
            }
            _connectionString = connectionString;  */

            _connectionString = connectionString ?? throw new InvalidOperationException("数据库连接字符串未配置"); // 确保 _connectionString 不会被赋值为 null
            _logger = logger;
        }

        public IDbConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        // 提取公共方法减少重复代码
        private static MySqlCommand CreateCommand(MySqlConnection connection, string sql, params IDbDataParameter[]? parameters)
        {
            var command = new MySqlCommand(sql, connection);
            if (parameters != null && parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }
            return command;
        }

        public DataTable ExecuteQuery(string sql, params IDbDataParameter[]? parameters)
        {
            using (var connection = (MySqlConnection)GetConnection())
            using (var command = CreateCommand(connection, sql, parameters))
            {
                try
                {
                    connection.Open();
                    using (var adapter = new MySqlDataAdapter(command))
                    {
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        _logger?.LogInformation("ExecuteQuery 成功执行: {Sql}", sql);
                        return dataTable;
                    }
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "ExecuteQuery 执行失败: {Sql}", sql);
                    throw; // 重新抛出异常让上层处理
                }
            }
        }


        public int ExecuteNonQuery(string sql, params IDbDataParameter[]? parameters)
        {
            using (var connection = (MySqlConnection)GetConnection())
            using (var command = CreateCommand(connection, sql, parameters))
            {
                try
                {
                    connection.Open();
                    var result = command.ExecuteNonQuery();
                    _logger?.LogInformation("ExecuteNonQuery 成功执行: {Sql}, 受影响行数: {Result}", sql, result);
                    return result;
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "ExecuteNonQuery 执行失败: {Sql}", sql);
                    throw;
                }
            }
        }

        // 作用：执行 SQL 并返回结果集中第一行第一列的值
        public object ExecuteScalar(string sql, params IDbDataParameter[]? parameters)
        {
            using (var connection = (MySqlConnection)GetConnection())
            using (var command = CreateCommand(connection, sql, parameters))
            {
                try
                {
                    connection.Open();
                    var result = command.ExecuteScalar();
                    _logger?.LogInformation("ExecuteScalar 成功执行: {Sql}", sql);
                    return result;
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "ExecuteScalar 执行失败: {Sql}", sql);
                    throw;
                }
            }
        }

        public DataSet ExecuteQueryDataSet(string sql, params IDbDataParameter[]? parameters)
        {
            using (var connection = (MySqlConnection)GetConnection())
            using (var command = CreateCommand(connection, sql, parameters))
            {
                try
                {
                    connection.Open();
                    using (var adapter = new MySqlDataAdapter(command))
                    {
                        var dataSet = new DataSet();
                        adapter.Fill(dataSet);
                        _logger?.LogInformation("ExecuteQueryDataSet 成功执行: {Sql}", sql);
                        return dataSet;
                    }
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "ExecuteQueryDataSet 执行失败: {Sql}", sql);
                    throw;
                }
            }
        }

    }
}
