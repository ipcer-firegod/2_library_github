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
    internal class BookRepository : IBookRepository
    {
        private readonly IDatabaseHelper _databaseHelper;

        public BookRepository(IDatabaseHelper databaseHelper)
        {
            _databaseHelper = databaseHelper;
        }

        public OperationResult AddBook(Book book)
        {
            try
            {
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Title", book.Title),
                    new MySqlParameter("@Author", book.Author),
                    new MySqlParameter("@ISBN", book.ISBN),
                    new MySqlParameter("@PublicationDate", book.PublicationDate),
                    new MySqlParameter("@IsAvailable", book.IsAvailable),
                    new MySqlParameter("@Description", book.Description),
                    new MySqlParameter("@TotalCopies", book.TotalCopies),
                    new MySqlParameter("@AvailableCopies", book.AvailableCopies)
                };

                var result = _databaseHelper.ExecuteScalar(
                    "INSERT INTO Books (Title, Author, ISBN, PublicationDate, IsAvailable, Description, TotalCopies, AvailableCopies) " +
                    "OUTPUT INSERTED.Id " +
                    "VALUES (@Title, @Author, @ISBN, @PublicationDate, @IsAvailable, @Description, @TotalCopies, @AvailableCopies)",
                    parameters);

                if (result != null && int.TryParse(result.ToString(), out int bookId))
                {
                    return new OperationResult(true, "书籍添加成功", bookId);
                }

                return new OperationResult(false, "书籍添加失败");
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"添加书籍时发生错误: {ex.Message}");
            }
        }

        public OperationResult UpdateBook(Book book)
        {
            try
            {
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Id", book.Id),
                    new MySqlParameter("@Title", book.Title),
                    new MySqlParameter("@Author", book.Author),
                    new MySqlParameter("@ISBN", book.ISBN),
                    new MySqlParameter("@PublicationDate", book.PublicationDate),
                    new MySqlParameter("@IsAvailable", book.IsAvailable),
                    new MySqlParameter("@Description", book.Description),
                    new MySqlParameter("@TotalCopies", book.TotalCopies),
                    new MySqlParameter("@AvailableCopies", book.AvailableCopies)
                };

                int rowsAffected = _databaseHelper.ExecuteNonQuery(
                    "UPDATE Books SET " +
                    "Title = @Title, " +
                    "Author = @Author, " +
                    "ISBN = @ISBN, " +
                    "PublicationDate = @PublicationDate, " +
                    "IsAvailable = @IsAvailable, " +
                    "Description = @Description, " +
                    "TotalCopies = @TotalCopies, " +
                    "AvailableCopies = @AvailableCopies " +
                    "WHERE Id = @Id",
                    parameters);

                if (rowsAffected > 0)
                {
                    return new OperationResult(true, "书籍更新成功");
                }

                return new OperationResult(false, "未找到要更新的书籍或没有修改任何内容");
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"更新书籍时发生错误: {ex.Message}");
            }
        }

        public OperationResult DeleteBook(int id)
        {
            try
            {
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Id", id)
                };

                int rowsAffected = _databaseHelper.ExecuteNonQuery(
                    "DELETE FROM Books WHERE Id = @Id",
                    parameters);

                if (rowsAffected > 0)
                {
                    return new OperationResult(true, "书籍删除成功");
                }

                return new OperationResult(false, "未找到要删除的书籍");
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"删除书籍时发生错误: {ex.Message}");
            }
        }

        public Book? GetBookById(int id)
        {
            try
            {
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Id", id)
                };

                var dataTable = _databaseHelper.ExecuteQuery(
                    "SELECT * FROM Books WHERE Id = @Id",
                    parameters);

                if (dataTable.Rows.Count > 0)
                {
                    var row = dataTable.Rows[0];
                    return MapToBook(row);
                }

                return null;
            }
            catch (Exception)
            {
                return new OperationResult(false, "获取书籍信息失败");
            }
        }

        public IEnumerable<Book> GetAllBooks()
        {
            var books = new List<Book>();

            try
            {
                var dataTable = _databaseHelper.ExecuteQuery("SELECT * FROM Books");

                foreach (var row in dataTable.Rows)
                {
                    books.Add(MapToBook(row as DataRow));
                }
            }
            catch (Exception)
            {
                // 记录异常日志
                return new OperationResult(false, "获取书籍列表失败");
            }

            return books;
        }

        public IEnumerable<Book> SearchBooks(string keyword)
        {
            var books = new List<Book>();

            try
            {
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Keyword", $"%{keyword}%")
                };

                var dataTable = _databaseHelper.ExecuteQuery(
                    "SELECT * FROM Books " +
                    "WHERE Title LIKE @Keyword OR Author LIKE @Keyword OR ISBN LIKE @Keyword OR Description LIKE @Keyword",
                    parameters);

                foreach (var row in dataTable.Rows)
                {
                    books.Add(MapToBook(row as DataRow));
                }
            }
            catch (Exception)
            {
                // 记录异常日志
                return new OperationResult(false, "搜索书籍失败");
            }

            return books;
        }

        public IEnumerable<Book> GetBooksByStatus(bool isAvailable)
        {
            var books = new List<Book>();

            try
            {
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@IsAvailable", isAvailable)
                };

                var dataTable = _databaseHelper.ExecuteQuery(
                    "SELECT * FROM Books WHERE IsAvailable = @IsAvailable",
                    parameters);

                foreach (var row in dataTable.Rows)
                {
                    books.Add(MapToBook(row as DataRow));
                }
            }
            catch (Exception)
            {
                // 记录异常日志
                return new OperationResult(false, "获取书籍列表失败");
            }

            return books;
        }

        // 辅助方法：将DataRow映射到Book对象
        private Book MapToBook(DataRow row)
        {
            if (row == null) return null;

            return new Book
            {
                Id = Convert.ToInt32(row["Id"]),
                Title = row["Title"].ToString(),
                Author = row["Author"].ToString(),
                ISBN = row["ISBN"].ToString(),
                PublicationDate = Convert.ToDateTime(row["PublicationDate"]),
                IsAvailable = Convert.ToBoolean(row["IsAvailable"]),
                Description = row["Description"]?.ToString(),
                TotalCopies = Convert.ToInt32(row["TotalCopies"]),
                AvailableCopies = Convert.ToInt32(row["AvailableCopies"])
            };
        }
    }
}
