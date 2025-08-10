using _13_library.Core.Common;
using _13_library.Core.Entities;
using _13_library.Data.Database;
using _13_library.Data.Interfaces;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace _13_library.Data.Repositories
{
    internal class BorrowRepository : IBorrowRepository
    {
        private readonly IDatabaseHelper _databaseHelper;

        public BorrowRepository(IDatabaseHelper databaseHelper)
        {
            _databaseHelper = databaseHelper;
        }

        public OperationResult AddBorrowRecord(BorrowRecord record)
        {
            return TryExecute(() =>
            {
                const string sql = @"INSERT INTO BorrowRecords 
                    (BookId, UserId, BorrowDate, DueDate, ReturnDate, Notes) " +
                    "VALUES (@BookId, @UserId, @BorrowDate, @DueDate, @ReturnDate, @Notes)";

                var result = _databaseHelper.ExecuteScalar(sql, CreateParametersFromRecord(record));
                return new OperationResult(result != null, result != null ? $"添加成功,记录Id:{result}" : "添加失败，请检查参数是否正确");
            }, "添加借阅记录失败");
        }

        public OperationResult UpdateBorrowRecord(BorrowRecord record)
        {
            return TryExecute(() =>
            {
                const string sql = @"UPDATE BorrowRecords SET 
                    BookId = @BookId, UserId = @UserId, BorrowDate = @BorrowDate, 
                    DueDate = @DueDate, ReturnDate = @ReturnDate, Notes = @Notes 
                    WHERE Id = @Id";
                var result = _databaseHelper.ExecuteNonQuery(sql, CreateParametersFromRecord(record, true));
                return new OperationResult(result > 0, result > 0 ? "更新借阅记录成功" : "更新借阅记录失败");
            }, "更新借阅记录失败");
        }

        public OperationResult ReturnBook(int recordId, DateTime returnDate)
        {
            return TryExecute(() =>
            {
                const string sql = "UPDATE BorrowRecords SET ReturnDate = @ReturnDate WHERE Id = @Id";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Id", recordId),
                    new MySqlParameter("@ReturnDate", returnDate)
                };
                var result = _databaseHelper.ExecuteNonQuery(sql, parameters);
                return new OperationResult(result > 0, result > 0 ? "图书归还成功" : "图书归还失败，可能记录不存在");
            }, "归还图书失败");
        }

        public BorrowRecord? GetBorrowRecordById(int id)
        {
            return TryQuery(() =>
            {
                const string sql = "SELECT * FROM BorrowRecords WHERE Id = @Id";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Id", id)
                };
                var dataTable = _databaseHelper.ExecuteQuery(sql, parameters);
                if (dataTable.Rows.Count == 0) return null;
                return MapToBorrowRecord(dataTable.Rows[0]);
            });
        }

        public IEnumerable<BorrowRecord>? GetAllBorrowRecords()
        {
            return TryQuery(() =>
            {
                const string sql = "SELECT * FROM BorrowRecords";
                var dataTable = _databaseHelper.ExecuteQuery(sql);
                var borrowRecords = new List<BorrowRecord>();
                foreach (DataRow row in dataTable.Rows)
                {
                    borrowRecords.Add(MapToBorrowRecord(row));
                }
                return borrowRecords;
            });
        }

        public IEnumerable<BorrowRecord>? GetBorrowRecordsByBookId(int bookId)
        {
            return TryQuery(() =>
            {
                const string sql = "SELECT * FROM BorrowRecords WHERE BookId = @BookId";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@BookId", bookId)
                };
                var dataTable = _databaseHelper.ExecuteQuery(sql, parameters);
                var borrowRecords = new List<BorrowRecord>();
                foreach (DataRow row in dataTable.Rows)
                {
                    borrowRecords.Add(MapToBorrowRecord(row));
                }
                return borrowRecords;
            });
        }

        public IEnumerable<BorrowRecord>? GetBorrowRecordsByUserId(int userId)
        {
            return TryQuery(() =>
            {
                const string sql = "SELECT * FROM BorrowRecords WHERE UserId = @UserId";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@UserId", userId)
                };
                var dataTable = _databaseHelper.ExecuteQuery(sql, parameters);
                var borrowRecords = new List<BorrowRecord>();
                foreach (DataRow row in dataTable.Rows)
                {
                    borrowRecords.Add(MapToBorrowRecord(row));
                }
                return borrowRecords;
            });
        }

        public IEnumerable<BorrowRecord>? GetOverdueBorrows()
        {
            return TryQuery(() =>
            {
                const string sql = "SELECT * FROM BorrowRecords WHERE DueDate < NOW() AND ReturnDate IS NULL";
                var dataTable = _databaseHelper.ExecuteQuery(sql);
                var overdueRecords = new List<BorrowRecord>();
                foreach (DataRow row in dataTable.Rows)
                {
                    overdueRecords.Add(MapToBorrowRecord(row));
                }
                return overdueRecords;
            });
        }


        private MySqlParameter[] CreateParametersFromRecord(BorrowRecord record, bool includeId = false)
        {
            var list = new List<MySqlParameter>
    {
            new MySqlParameter("@BookId", MySqlDbType.Int32) { Value = record.BookId },
            new MySqlParameter("@UserId", MySqlDbType.Int32) { Value = record.UserId },
            new MySqlParameter("@BorrowDate", MySqlDbType.DateTime) { Value = record.BorrowDate },
            new MySqlParameter("@DueDate", MySqlDbType.DateTime) { Value = record.DueDate },
            new MySqlParameter("@ReturnDate", MySqlDbType.DateTime) { Value = record.ReturnDate ?? (object)DBNull.Value },
            new MySqlParameter("@Notes", MySqlDbType.VarChar) { Value = record.Notes ?? (object)DBNull.Value }
    };
            if (includeId)
                list.Add(new MySqlParameter("@Id", MySqlDbType.Int32) { Value = record.Id });
            return list.ToArray();
        }

        // 通用异常处理（增删改）
        private OperationResult TryExecute(Func<OperationResult> action, string errorMsg)
        {
            try
            {
                return action();
            }
            catch (Exception ex)
            {
                // 添加完整异常信息和堆栈跟踪
                return new OperationResult(false, $"{errorMsg}: {ex.Message}\nStack Trace: {ex.StackTrace}");
            }
        }

        // 通用异常处理（查询）
        private T? TryQuery<T>(Func<T> action)
        {
            try
            {
                return action();
            }
            catch (Exception)
            {
                if (typeof(T) == typeof(IEnumerable<BorrowRecord>))
                    return (T)(object)new List<BorrowRecord>();
                return default;
            }
        }

        // DataRow转BorrowRecord
        private BorrowRecord MapToBorrowRecord(DataRow dataRow)
        {
            if (dataRow == null) return null!;
            return new BorrowRecord
            {
                Id = Convert.ToInt32(dataRow["Id"]),
                BookId = Convert.ToInt32(dataRow["BookId"]),
                UserId = Convert.ToInt32(dataRow["UserId"]),
                BorrowDate = Convert.ToDateTime(dataRow["BorrowDate"]),
                DueDate = Convert.ToDateTime(dataRow["DueDate"]),
                ReturnDate = dataRow["ReturnDate"] != DBNull.Value ? Convert.ToDateTime(dataRow["ReturnDate"]) : (DateTime?)null,
                Notes = dataRow["Notes"]?.ToString()
            };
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


        private IEnumerable<User> ConvertDataTableToUsers(DataTable dt)
        {
            return dt.Rows.Cast<DataRow>().Select(DataRowToUser);
        }
        // DataRow转User
        private User DataRowToUser(DataRow row)
        {
            if (row == null) return null!;
            return new User
            {
                Id = Convert.ToInt32(row["Id"]),
                FullName = row.Field<string>("FullName") ?? string.Empty,
                Username = row.Field<string>("Username") ?? string.Empty,
                Email = row.Field<string>("Email") ?? string.Empty,
                PasswordHash = row.Field<string>("PasswordHash") ?? string.Empty,
                Salt = row.Field<string>("Salt") ?? string.Empty,
                Role = System.Enum.Parse<UserRole>(row.Field<string>("Role") ?? string.Empty),
                RegistrationDate = Convert.ToDateTime(row.Field<string>("RegistrationDate") ?? string.Empty)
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