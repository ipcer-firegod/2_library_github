using _13_library.Core.Common;
using _13_library.Core.Entities;
using _13_library.Data.Database;
using _13_library.Data.Interfaces;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace _13_library.Data.Repositories
{
    internal class BorrowRepository : IBorrowRepository
    {
        private readonly IDatabaseHelper _databaseHelper;
        private readonly ILogger<BorrowRepository> _logger;

        public BorrowRepository(IDatabaseHelper databaseHelper, ILogger<BorrowRepository> logger = null)
        {
            if (databaseHelper == null) throw new ArgumentNullException(nameof(databaseHelper));
            _databaseHelper = databaseHelper;
            _logger = logger;
        }

        public OperationResult AddBorrowRecord(BorrowRecord record)
        {
            return ExecuteWithLogging(() =>
            {
                const string sql = @"INSERT INTO BorrowRecords 
                    (BookId, UserId, BorrowDate, DueDate, ReturnDate, Notes) " +
                    "VALUES (@BookId, @UserId, @BorrowDate, @DueDate, @ReturnDate, @Notes)";

                var result = _databaseHelper.ExecuteScalar(sql, CreateParametersFromRecord(record));
                return result != null && Convert.ToInt32(result) > 0
                    ? OperationResult.SuccessResult(message: "借阅记录添加成功")
                    : OperationResult.FailureResult("借阅记录添加失败，未影响任何记录");
            }, "添加借阅记录");
        }

        public OperationResult UpdateBorrowRecord(BorrowRecord record)
        {
            return ExecuteWithLogging(() =>
            {
                const string sql = @"UPDATE BorrowRecords SET 
                    BookId = @BookId, UserId = @UserId, BorrowDate = @BorrowDate, 
                    DueDate = @DueDate, ReturnDate = @ReturnDate, Notes = @Notes 
                    WHERE Id = @Id";
                var result = _databaseHelper.ExecuteNonQuery(sql, CreateParametersFromRecord(record, true));
                return result > 0
                    ? OperationResult.SuccessResult(message: "借阅记录更新成功")
                    : OperationResult.FailureResult("借阅记录更新失败，未找到记录或数据未变更");
            }, "更新借阅记录");
        }

        public OperationResult ReturnBook(int id)
        {
            return ExecuteWithLogging(() =>
            {
                const string sql = "UPDATE BorrowRecords SET ReturnDate = @ReturnDate WHERE Id = @Id";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Id", id),
                    new MySqlParameter("@ReturnDate", DateTime.Now)
                };
                var result = _databaseHelper.ExecuteNonQuery(sql, parameters);
                return result > 0
                    ? OperationResult.SuccessResult(message: "图书归还成功")
                    : OperationResult.FailureResult("图书归还失败，可能记录不存在");
            }, "归还图书");
        }

        public OperationResult<BorrowRecord> GetBorrowRecordById(int id)
        {
            return QueryWithLogging(() =>
            {
                const string sql = "SELECT * FROM BorrowRecords WHERE Id = @Id";
                var parameters = new MySqlParameter[] { new MySqlParameter("@Id", id) };

                var dataTable = _databaseHelper.ExecuteQuery(sql, parameters);
                return dataTable.Rows.Count > 0
                    ? OperationResult<BorrowRecord>.SuccessResult(DataRowToRecord(dataTable.Rows[0]))
                    : OperationResult<BorrowRecord>.FailureResult("未找到指定的借阅记录");
            }, "获取借阅记录");
        }
        public OperationResult<IEnumerable<BorrowRecord>> GetAllBorrowRecords()
        {
            return QueryWithLogging(() =>
            {
                const string sql = "SELECT * FROM BorrowRecords";
                var dataTable = _databaseHelper.ExecuteQuery(sql);
                return OperationResult<IEnumerable<BorrowRecord>>.SuccessResult(ConvertDataTableToRecords(dataTable));
            }, "获取所有借阅记录");
        }


        public OperationResult<IEnumerable<BorrowRecord>> SearchRecords(string? keyword = null, string? field = null)
        {
            return QueryWithLogging(() =>
            {
                var sql = "SELECT * FROM BorrowRecords";
                var parameters = new List<MySqlParameter>();

                if (!string.IsNullOrEmpty(keyword) && !string.IsNullOrEmpty(field))
                {
                    sql += $" WHERE {field} LIKE @Keyword";
                    parameters.Add(new MySqlParameter("@Keyword", $"%{keyword}%"));
                }

                var dataTable = _databaseHelper.ExecuteQuery(sql, parameters.ToArray());
                return OperationResult<IEnumerable<BorrowRecord>>.SuccessResult(ConvertDataTableToRecords(dataTable));
            }, "搜索借阅记录");
        }




        public OperationResult<IEnumerable<BorrowRecord>> GetOverdueBorrows()
        {
            return QueryWithLogging(() =>
            {
                const string sql = "SELECT * FROM BorrowRecords WHERE DueDate < NOW() AND ReturnDate IS NULL";

                var dataTable = _databaseHelper.ExecuteQuery(sql);
                return dataTable.Rows.Count > 0
                    ? OperationResult<IEnumerable<BorrowRecord>>.SuccessResult(ConvertDataTableToRecords(dataTable))
                    : OperationResult<IEnumerable<BorrowRecord>>.SuccessResult(new List<BorrowRecord>());
            }, "获取逾期借阅记录");
        }










        private MySqlParameter[] CreateParametersFromRecord(BorrowRecord record, bool includeId = false)
        {
            var list = new List<MySqlParameter>
            {
                    new MySqlParameter("@BookId", record.BookId),
                    new MySqlParameter("@UserId", record.UserId),
                    new MySqlParameter("@BorrowDate", record.BorrowDate),
                    new MySqlParameter("@DueDate", record.DueDate),
                    new MySqlParameter("@ReturnDate", record.ReturnDate),
                    new MySqlParameter("@Notes", record.Notes ?? (object)DBNull.Value)
            };
            if (includeId)
                list.Add(new MySqlParameter("@Id", record.Id));
            return list.ToArray();
        }


        private IEnumerable<BorrowRecord> ConvertDataTableToRecords(DataTable dt)
        {
            return dt.Rows.Cast<DataRow>().Select(DataRowToRecord);
        }
        // DataRow转BorrowRecord
        private BorrowRecord DataRowToRecord(DataRow row)
        {
            if (row == null) return null!;
            return new BorrowRecord
            {
                Id = Convert.ToInt32(row["Id"]),
                BookId = Convert.ToInt32(row["BookId"]),
                UserId = Convert.ToInt32(row["UserId"]),
                BorrowDate = Convert.ToDateTime(row["BorrowDate"]),
                DueDate = Convert.ToDateTime(row["DueDate"]),
                ReturnDate = row["ReturnDate"] != DBNull.Value ? Convert.ToDateTime(row["ReturnDate"]) : (DateTime?)null,
                Notes = row["Notes"]?.ToString()
            };
        }


        // 命令操作通用执行方法
        private OperationResult ExecuteWithLogging(Func<OperationResult> action, string operationName)
        {
            try
            {
                return action();
            }
            catch (Exception ex)
            {
                var errorMsg = $"{operationName}失败: {ex.Message}";
                _logger?.LogError(ex, errorMsg);
                return OperationResult.FailureResult(errorMsg);
            }
        }

        // 查询操作通用执行方法
        private OperationResult<T> QueryWithLogging<T>(Func<OperationResult<T>> action, string operationName)
        //    where T : class 移除限制，使用bool，值类型。不限制引用类型
        {
            try
            {
                return action();
            }
            catch (Exception ex)
            {
                var errorMsg = $"{operationName}失败: {ex.Message}";
                _logger?.LogError(ex, errorMsg);
                return OperationResult<T>.FailureResult(errorMsg);
            }
        }


    }
}