using _13_library.Core.Common;
using _13_library.Core.Entities;
using _13_library.Data.Database;
using _13_library.Data.Interfaces;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            try
            {
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@BookId", record.BookId),
                    new MySqlParameter("@UserId", record.UserId),
                    new MySqlParameter("@BorrowDate", record.BorrowDate),
                    new MySqlParameter("@DueDate", record.DueDate),
                    new MySqlParameter("@ReturnDate", record.ReturnDate),
                    new MySqlParameter("@Notes", record.Notes)
                };

                var result = _databaseHelper.ExecuteScalar(
                    "INSERT INTO BorrowRecords (BookId, UserId, BorrowDate, DueDate, ReturnDate, Notes) " +
                    "OUTPUT INSERTED.Id " +
                    "VALUES (@BookId, @UserId, @BorrowDate, @DueDate, @ReturnDate, @Notes)",
                    parameters);

                if (result != null && int.TryParse(result.ToString(), out int recordId))
                {
                    return new OperationResult(true, "借阅记录添加成功", recordId);
                }

                return new OperationResult(false, "借阅记录添加失败");
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"添加借阅记录时发生错误: {ex.Message}");
            }
        }

        public IEnumerable<BorrowRecord> GetAllBorrowRecords()
        {
            var borrowRecords = new List<BorrowRecord>();
            try
            {
                var dataTable = _databaseHelper.ExecuteQuery("SELECT * FROM BorrowRecords");

                foreach (DataRow row in dataTable.Rows)
                {
                    borrowRecords.Add(MapToBorrowRecord(row as DataRow));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"获取所有借阅记录时发生错误: {ex.Message}");
            }
            return borrowRecords;
        }


        public BorrowRecord GetBorrowRecordById(int id)
        {
            try
            {
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Id", id)
                };

                var dataTable = _databaseHelper.ExecuteQuery(
                    "SELECT * FROM BorrowRecords WHERE Id = @Id",
                    parameters);

                if (dataTable.Rows.Count > 0)
                {
                    var row = dataTable.Rows[0];
                    return MapToBorrowRecord(row);
                }

                return null;
            }
            catch (Exception)
            {
                return null;
            }

        }

        public IEnumerable<BorrowRecord> GetBorrowRecordsByBookId(int bookId)
        {
            var borrowRecords = new List<BorrowRecord>();
            try
            {
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@BookId", bookId)
                };

                var dataTable = _databaseHelper.ExecuteQuery(
                    "SELECT * FROM BorrowRecords WHERE BookId = @BookId",
                    parameters);

                foreach (DataRow row in dataTable.Rows)
                {
                    borrowRecords.Add(MapToBorrowRecord(row));
                }
            }
            catch (Exception)
            {
                return null;
            }
            return borrowRecords;
        }

        public IEnumerable<BorrowRecord> GetBorrowRecordsByUserId(int userId)
        {
            var borrowRecords = new List<BorrowRecord>();
            try
            {
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@UserId", userId)
                };
                var dataTable = _databaseHelper.ExecuteQuery(
                    "SELECT * FROM BorrowRecords WHERE UserId = @UserId",
                    parameters);
                foreach (DataRow row in dataTable.Rows)
                {
                    borrowRecords.Add(MapToBorrowRecord(row));
                }
            }
            catch (Exception)
            {
                return null;
            }
            return borrowRecords;
        }

        public IEnumerable<BorrowRecord> GetOverdueBorrows()
        {
            var overdueRecords = new List<BorrowRecord>();
            try
            {
                var dataTable = _databaseHelper.ExecuteQuery(
                    "SELECT * FROM BorrowRecords WHERE DueDate < NOW() AND ReturnDate IS NULL");
                foreach (DataRow row in dataTable.Rows)
                {
                    overdueRecords.Add(MapToBorrowRecord(row));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"获取逾期借阅记录时发生错误: {ex.Message}");
            }
            return overdueRecords;
        }

        public OperationResult ReturnBook(int recordId, DateTime returnDate)
        {
            try
            {
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Id", recordId),
                    new MySqlParameter("@ReturnDate", returnDate)
                };
                var result = _databaseHelper.ExecuteNonQuery(
                    "UPDATE BorrowRecords SET ReturnDate = @ReturnDate WHERE Id = @Id",
                    parameters);
                if (result > 0)
                {
                    return new OperationResult(true, "图书归还成功");
                }
                return new OperationResult(false, "图书归还失败，可能记录不存在");
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"归还图书时发生错误: {ex.Message}");
            }
        }

        public OperationResult UpdateBorrowRecord(BorrowRecord record)
        {
            try
            {
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Id", record.Id),
                    new MySqlParameter("@BookId", record.BookId),
                    new MySqlParameter("@UserId", record.UserId),
                    new MySqlParameter("@BorrowDate", record.BorrowDate),
                    new MySqlParameter("@DueDate", record.DueDate),
                    new MySqlParameter("@ReturnDate", record.ReturnDate),
                    new MySqlParameter("@Notes", record.Notes)
                };
                var result = _databaseHelper.ExecuteNonQuery(
                    "UPDATE BorrowRecords SET BookId = @BookId, UserId = @UserId, BorrowDate = @BorrowDate, " +
                    "DueDate = @DueDate, ReturnDate = @ReturnDate, Notes = @Notes WHERE Id = @Id",
                    parameters);
                if (result > 0)
                {
                    return new OperationResult(true, "借阅记录更新成功");
                }
                return new OperationResult(false, "借阅记录更新失败，可能记录不存在");
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"更新借阅记录时发生错误: {ex.Message}");
            }
        }

        // 将DataRow映射到BorrowRecord对象,MapToBook中的方法名不太合适，应该改为MapToBorrowRecord。方法名中的Map就是映射的意思。
        private BorrowRecord MapToBorrowRecord(DataRow dataRow)
        {
            if (dataRow == null) return null;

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
    }
}
