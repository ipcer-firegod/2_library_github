using _13_library.Core.Common;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Data.Database
{
    internal class MysqlHelper : IDatabaseHelper
    {
        private readonly string _connectionString;

        public MysqlHelper(IConfiguration configuration) //My S qlHelper必须有返回值·
        {
            // 从配置文件获取连接字符串
            var connectionString = configuration.GetConnectionString(AppConstants.ConnectionStringName);

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("数据库连接字符串未配置");
            }
            _connectionString = connectionString; // 确保 _connectionString 不会被赋值为 null
        }

        public IDbConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        public DataTable ExecuteQuery(string sql, IDbDataParameter[]? parameters = null)
        {
            using (var connection = GetConnection())
            {
                using (var command = new MySqlCommand(sql, (MySqlConnection)connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    connection.Open();
                    using (var adapter = new MySqlDataAdapter(command))
                    {
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
            //try
            //{
            //}
            //catch (MySqlException ex)
            //{
            //    throw new Exception($"数据库查询错误: {ex.Message}", ex);
            //}
        }

        public int ExecuteNonQuery(string sql, IDbDataParameter[]? parameters = null)
        {
            using (var connection = GetConnection())
            {
                using (var command = new MySqlCommand(sql, (MySqlConnection)connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    connection.Open();
                    return command.ExecuteNonQuery();
                }
            }
        }

        public object ExecuteScalar(string sql, IDbDataParameter[]? parameters = null)
        {
            using (var connection = GetConnection())
            {
                using (var command = new MySqlCommand(sql, (MySqlConnection)connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    connection.Open();
                    return command.ExecuteScalar();
                }
            }
        }

        public DataSet ExecuteQueryDataSet(string sql, IDbDataParameter[]? parameters = null)
        {
            using (var connection = GetConnection())
            {
                using (var command = new MySqlCommand(sql, (MySqlConnection)connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    connection.Open();
                    using (var adapter = new MySqlDataAdapter(command))
                    {
                        var dataSet = new DataSet();
                        adapter.Fill(dataSet);
                        return dataSet;
                    }
                }
            }
        }


        public async Task<DataTable> ExecuteQueryAsync(string sql, IDbDataParameter[]? parameters = null)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    using (var command = new MySqlCommand(sql, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        await connection.OpenAsync();
                        using (var adapter = new MySqlDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            await Task.Run(() => adapter.Fill(dataTable));
                            return dataTable;
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                throw new Exception($"数据库异步查询错误: {ex.Message}", ex);
            }
        }

        public async Task<int> ExecuteNonQueryAsync(string sql, IDbDataParameter[]? parameters = null)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    using (var command = new MySqlCommand(sql, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        await connection.OpenAsync();
                        return await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex)
            {
                throw new Exception($"数据库异步执行错误: {ex.Message}", ex);
            }
        }

        public async Task<object> ExecuteScalarAsync(string sql, IDbDataParameter[]? parameters = null)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    using (var command = new MySqlCommand(sql, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        await connection.OpenAsync();
                        return await command.ExecuteScalarAsync();
                    }
                }
            }
            catch (MySqlException ex)
            {
                throw new Exception($"数据库异步标量查询错误: {ex.Message}", ex);
            }
        }

    }
}
