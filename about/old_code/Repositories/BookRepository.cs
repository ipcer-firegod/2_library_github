using _13_library.Core.Common;
using _13_library.Core.Entities;
using _13_library.Data.Database;
using _13_library.Data.Interfaces;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace _13_library.Data.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        private readonly ILogger<BookRepository> _logger;

        // 添加日志依赖注入
        public BookRepository(IDatabaseHelper dbHelper, ILogger<BookRepository> logger = null)
        {
            _dbHelper = dbHelper ?? throw new ArgumentNullException(nameof(dbHelper));
            _logger = logger;
        }

        public OperationResult AddBook(Book book)
        {
            return ExecuteWithLogging(() =>
            {
                const string sql = @"INSERT INTO books 
                    (Title, Author, ISBN, PublicationDate, TotalCopies, AvailableCopies, Description) 
                    VALUES (@Title, @Author, @ISBN, @PublicationDate, @TotalCopies, @AvailableCopies, @Description);";

                int rows = _dbHelper.ExecuteNonQuery(sql, CreateParametersFromBook(book));
                return rows > 0
                    ? OperationResult.SuccessResult(message: "图书添加成功")
                    : OperationResult.FailureResult("图书添加失败，未影响任何记录");
            }, "添加图书");
        }

        public OperationResult UpdateBook(Book book)
        {
            return ExecuteWithLogging(() =>
            {
                const string sql = @"UPDATE books SET 
                    Title=@Title, Author=@Author, ISBN=@ISBN, PublicationDate=@PublicationDate, 
                    TotalCopies=@TotalCopies, AvailableCopies=@AvailableCopies, Description=@Description 
                    WHERE Id=@Id;";

                int rows = _dbHelper.ExecuteNonQuery(sql, CreateParametersFromBook(book, includeId: true));
                return rows > 0
                    ? OperationResult.SuccessResult(message: "图书更新成功")
                    : OperationResult.FailureResult("图书更新失败，未找到记录或数据未变更");
            }, "更新图书");
        }

        public OperationResult DeleteBook(int id)
        {
            return ExecuteWithLogging(() =>
            {
                const string sql = "DELETE FROM books WHERE Id=@Id;";
                var parameters = new[] { new MySqlParameter("@Id", id) };

                int rows = _dbHelper.ExecuteNonQuery(sql, parameters);
                return rows > 0
                    ? OperationResult.SuccessResult(message: "图书删除成功")
                    : OperationResult.FailureResult("图书删除失败，未找到记录");
            }, "删除图书");
        }

        public OperationResult<Book> GetBookById(int id)
        {
            return QueryWithLogging(() =>
            {
                const string sql = "SELECT * FROM books WHERE Id=@Id;";
                var parameters = new[] { new MySqlParameter("@Id", id) };

                var dt = _dbHelper.ExecuteQuery(sql, parameters);
                return dt.Rows.Count == 0
                    ? OperationResult<Book>.FailureResult("未找到指定ID的图书")
                    : OperationResult<Book>.SuccessResult(DataRowToBook(dt.Rows[0]));
            }, "查询图书详情");
        }

        public OperationResult<IEnumerable<Book>> GetAllBooks()
        {
            return QueryWithLogging(() =>
            {
                const string sql = "SELECT * FROM books;";
                var dt = _dbHelper.ExecuteQuery(sql);
                return OperationResult<IEnumerable<Book>>.SuccessResult(ConvertDataTableToBooks(dt));
            }, "查询所有图书");
        }

        // 合并搜索方法，使用参数化查询条件
        public OperationResult<IEnumerable<Book>> SearchBooks(string keyword = null, string field = null)
        {
            return QueryWithLogging(() =>
            {
                var sql = new StringBuilder("SELECT * FROM books WHERE 1=1");
                var parameters = new List<MySqlParameter>();

                if (!string.IsNullOrEmpty(keyword))
                {
                    // 处理搜索字段：如果未指定field则默认搜索Title/Author/ISBN/Description
                    var searchFields = field?.Split(',', StringSplitOptions.RemoveEmptyEntries) ??
                                      new[] { "Title", "Author", "ISBN", "Description" };

                    // 动态拼接OR条件：例如 "Title LIKE @kw OR Author LIKE @kw"
                    sql.Append(" AND (" + string.Join(" OR ",
                        searchFields.Select(f => $"{f} LIKE @kw")) + ")");
                    // 添加参数化查询参数，防止SQL注入
                    parameters.Add(new MySqlParameter("@kw", $"%{keyword}%"));
                }

                var dt = _dbHelper.ExecuteQuery(sql.ToString(), parameters.ToArray());
                return OperationResult<IEnumerable<Book>>.SuccessResult(ConvertDataTableToBooks(dt));
            }, "搜索图书");
        }


        // 通用参数创建方法
        private MySqlParameter[] CreateParametersFromBook(Book book, bool includeId = false)
        {
            var parameters = new List<MySqlParameter>
            {
                new MySqlParameter("@Title", book.Title),
                new MySqlParameter("@Author", book.Author ?? (object)DBNull.Value),
                new MySqlParameter("@ISBN", book.ISBN ?? (object)DBNull.Value),
                new MySqlParameter("@PublicationDate", book.PublicationDate),
                new MySqlParameter("@TotalCopies", book.TotalCopies),
                new MySqlParameter("@AvailableCopies", book.AvailableCopies),
                new MySqlParameter("@Description", book.Description ?? (object)DBNull.Value)
            };

            if (includeId)
                parameters.Add(new MySqlParameter("@Id", book.Id));

            return parameters.ToArray();
        }

        // 通用数据转换方法
        private IEnumerable<Book> ConvertDataTableToBooks(DataTable dt)
        {
            return dt.Rows.Cast<DataRow>().Select(DataRowToBook);
        }

        // 行转换为实体 .为什么这里有几行有 ?? 操作，有些没有？
        private Book DataRowToBook(DataRow row)
        {
            return new Book
            {
                Id = Convert.ToInt32(row["Id"]),
                Title = row.Field<string>("Title") ?? string.Empty,
                Author = row.Field<string>("Author") ?? string.Empty,
                ISBN = row.Field<string>("ISBN") ?? string.Empty,
                PublicationDate = row.Field<DateTime>("PublicationDate"),
                TotalCopies = row.Field<int>("TotalCopies"),
                AvailableCopies = row.Field<int>("AvailableCopies"),
                Description = row.Field<string>("Description") ?? string.Empty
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
            where T : class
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