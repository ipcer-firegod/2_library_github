using _13_library.Core.Common;
using _13_library.Core.Entities;
using _13_library.Data.Database;
using _13_library.Data.Interfaces;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace _13_library.Data.Repositories
{
    internal class BorrowRepository : BaseRepository<BorrowRecord>, IBorrowRepository
    {
        public BorrowRepository(IDatabaseHelper databaseHelper, ILogger<BorrowRepository> logger = null)
            : base(databaseHelper, logger, "BorrowRecords", new[] { "BookId", "UserId", "BorrowDate", "DueDate", "ReturnDate", "Notes" })
        {
        }

        // 仅实现实体特有逻辑
        // DataRow转BorrowRecord
        protected override BorrowRecord DataRowToEntity(DataRow row)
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
                Notes = row["Notes"]?.ToString(),
                // // 添加书籍和用户名称信息
                Book = new Book { Title = row["BookTitle"]?.ToString() ?? "未知书籍1" },
                User = new User { Username = row["UserName"]?.ToString() ?? "未知用户" }
            };
        }

        protected override MySqlParameter[] CreateParameters(BorrowRecord record, bool includeId = false)
        {
            var parameters = new List<MySqlParameter>
            {
                    new MySqlParameter("@BookId", record.BookId),
                    new MySqlParameter("@UserId", record.UserId),
                    new MySqlParameter("@BorrowDate", record.BorrowDate),
                    new MySqlParameter("@DueDate", record.DueDate),
                    new MySqlParameter("@ReturnDate", record.ReturnDate),
                    new MySqlParameter("@Notes", record.Notes ?? (object)DBNull.Value)
            };
            if (includeId)
                parameters.Add(new MySqlParameter("@Id", record.Id));
            return parameters.ToArray();
        }


        public override OperationResult<BorrowRecord> GetById(int id)
        {
            return QueryWithLogging(() =>
            {
                // 关联查询获取单条借阅记录及关联的书籍和用户信息
                const string sql = @"SELECT br.*, b.Title AS BookTitle, u.Username AS UserName
                             FROM BorrowRecords br
                             LEFT JOIN Books b ON br.BookId = b.Id
                             LEFT JOIN Users u ON br.UserId = u.Id
                             WHERE br.Id = @Id";

                var parameters = new[] { new MySqlParameter("@Id", id) };
                var dataTable = _dbHelper.ExecuteQuery(sql, parameters);
                
                return dataTable.Rows.Count > 0
                    ? OperationResult<BorrowRecord>.SuccessResult(DataRowToEntity(dataTable.Rows[0]))
                    : OperationResult<BorrowRecord>.FailureResult("未找到指定借阅记录");
            }, "获取单个借阅记录(关联查询)");
        }

        // 重写 GetAll 方法，使用 SQL JOIN 关联三张表
        public override OperationResult<IEnumerable<BorrowRecord>> GetAll()
        {
            return QueryWithLogging(() =>
            {
                // 关联查询BorrowRecords、Books和Users表
                const string sql = @"SELECT br.*, b.Title AS BookTitle, u.Username AS UserName
                             FROM BorrowRecords br
                             LEFT JOIN Books b ON br.BookId = b.Id
                             LEFT JOIN Users u ON br.UserId = u.Id";

                var dataTable = _dbHelper.ExecuteQuery(sql);
                return OperationResult<IEnumerable<BorrowRecord>>.SuccessResult(ConvertDataTableToEntities(dataTable));
            }, "获取所有借阅记录(关联查询)");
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
                var result = _dbHelper.ExecuteNonQuery(sql, parameters);
                return result > 0
                    ? OperationResult.SuccessResult(message: "图书归还成功")
                    : OperationResult.FailureResult("图书归还失败，可能记录不存在");
            }, "归还图书");
        }


/*         public OperationResult<IEnumerable<BorrowRecord>> GetOverdueBorrows()
        {
            return QueryWithLogging(() =>
            {
                const string sql = "SELECT * FROM BorrowRecords WHERE DueDate < NOW() AND ReturnDate IS NULL";

                var dataTable = _dbHelper.ExecuteQuery(sql);
                return dataTable.Rows.Count > 0
                    ? OperationResult<IEnumerable<BorrowRecord>>.SuccessResult(ConvertDataTableToEntities(dataTable))
                    : OperationResult<IEnumerable<BorrowRecord>>.SuccessResult(new List<BorrowRecord>());
            }, "获取逾期借阅记录");
        } */
        public OperationResult<IEnumerable<BorrowRecord>> GetOverdueBorrows()
        {
            return QueryWithLogging(() =>
            {
                // 修改SQL，添加表连接和字段别名
                const string sql = @"SELECT br.*, b.Title AS BookTitle, u.Username AS UserName
                             FROM BorrowRecords br
                             LEFT JOIN Books b ON br.BookId = b.Id
                             LEFT JOIN Users u ON br.UserId = u.Id
                             WHERE br.DueDate < NOW() AND br.ReturnDate IS NULL";

                var dataTable = _dbHelper.ExecuteQuery(sql);
                return dataTable.Rows.Count > 0
                    ? OperationResult<IEnumerable<BorrowRecord>>.SuccessResult(ConvertDataTableToEntities(dataTable))
                    : OperationResult<IEnumerable<BorrowRecord>>.SuccessResult(new List<BorrowRecord>());
            }, "获取逾期借阅记录");
        }

        // 新增：查询指定图书的未归还借阅记录
        public OperationResult<IEnumerable<BorrowRecord>> GetActiveBorrowsByBookId(int bookId)
        {
            return QueryWithLogging(() =>
            {
                const string sql = @"SELECT br.* FROM BorrowRecords br
                             WHERE br.BookId = @BookId AND br.ReturnDate IS NULL";

                var parameters = new[] { new MySqlParameter("@BookId", bookId) };
                var dataTable = _dbHelper.ExecuteQuery(sql, parameters);
                return OperationResult<IEnumerable<BorrowRecord>>.SuccessResult(ConvertDataTableToEntities(dataTable));
            }, "查询图书的未归还借阅记录");
        }
        
        // 重写Search方法，添加联表查询以获取书籍和用户信息
        public override OperationResult<IEnumerable<BorrowRecord>> Search(string keyword = null, string field = null)
        {
            return QueryWithLogging(() =>
            {
                var sql = new StringBuilder(@"SELECT br.*, b.Title AS BookTitle, u.Username AS UserName
                             FROM BorrowRecords br
                             LEFT JOIN Books b ON br.BookId = b.Id
                             LEFT JOIN Users u ON br.UserId = u.Id
                             WHERE 1=1");
                var parameters = new List<MySqlParameter>();

                if (!string.IsNullOrEmpty(keyword))
                {
                    var searchFields = field?.Split(',', StringSplitOptions.RemoveEmptyEntries) ?? _searchFields;
                    sql.Append(" AND (" + string.Join(" OR ", searchFields.Select(f => $"br.{f} LIKE @kw")) + ")");
                    parameters.Add(new MySqlParameter("@kw", $"%{keyword}%"));
                }

                var dataTable = _dbHelper.ExecuteQuery(sql.ToString(), parameters.ToArray());
                return OperationResult<IEnumerable<BorrowRecord>>.SuccessResult(ConvertDataTableToEntities(dataTable));
            }, "搜索借阅记录(关联查询)");
        }

    }
}