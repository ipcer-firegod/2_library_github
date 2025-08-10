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
    internal class BookRepository : IBookRepository
    {
        private readonly IDatabaseHelper _dbHelper;

        public BookRepository(IDatabaseHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public OperationResult AddBook(Book book)
        {
            return TryExecute(() =>
            {
                const string sql = @"INSERT INTO books 
                    (Title, Author, ISBN, PublicationDate, IsAvailable, TotalCopies, AvailableCopies, Description)
                    VALUES (@Title, @Author, @ISBN, @PublicationDate, @IsAvailable, @TotalCopies, @AvailableCopies, @Description);";
                int rows = _dbHelper.ExecuteNonQuery(sql, CreateParametersFromBook(book));
                return new OperationResult(rows > 0, rows > 0 ? "添加成功" : "添加失败");
            }, "添加失败");
        }

        //public OperationResult UpdateBook(Book book)
        //{
        //    const string sql = @"UPDATE books SET 
        //        Title=@Title, Author=@Author, ISBN=@ISBN, PublicationDate=@PublicationDate, 
        //        IsAvailable=@IsAvailable, TotalCopies=@TotalCopies, AvailableCopies=@AvailableCopies, Description=@Description
        //        WHERE Id=@Id;";
        //    var parameters = new MySqlParameter[]
        //    {
        //        new MySqlParameter("@Title", book.Title),
        //        new MySqlParameter("@Author", book.Author ?? string.Empty),
        //        new MySqlParameter("@ISBN", book.ISBN ?? string.Empty),
        //        new MySqlParameter("@PublicationDate", book.PublicationDate),
        //        new MySqlParameter("@IsAvailable", book.IsAvailable),
        //        new MySqlParameter("@TotalCopies", book.TotalCopies),
        //        new MySqlParameter("@AvailableCopies", book.AvailableCopies),
        //        new MySqlParameter("@Description", book.Description ?? string.Empty),
        //        new MySqlParameter("@Id", book.Id)
        //    };
        //    try
        //    {
        //        int rows = _dbHelper.ExecuteNonQuery(sql, parameters);
        //        return new OperationResult(rows > 0, rows > 0 ? "更新成功" : "未找到要更新的记录");
        //    }
        //    catch (Exception ex)
        //    {
        //        return new OperationResult(false, $"更新失败: {ex.Message}");
        //    }
        //}

        public OperationResult UpdateBook(Book book)
        {
            return TryExecute(() =>
            {
                const string sql = @"UPDATE books SET 
                    Title=@Title, Author=@Author, ISBN=@ISBN, PublicationDate=@PublicationDate, 
                    IsAvailable=@IsAvailable, TotalCopies=@TotalCopies, AvailableCopies=@AvailableCopies, Description=@Description
                    WHERE Id=@Id;";
                int rows = _dbHelper.ExecuteNonQuery(sql, CreateParametersFromBook(book, true));
                return new OperationResult(rows > 0, rows > 0 ? "更新成功" : "未找到要更新的记录");
            }, "更新失败");
        }

        public OperationResult DeleteBook(int id)
        {
            return TryExecute(() =>
            {
                const string sql = "DELETE FROM books WHERE Id=@Id;";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Id", id)
                };
                int rows = _dbHelper.ExecuteNonQuery(sql, parameters);
                return new OperationResult(rows > 0, rows > 0 ? "删除成功" : "未找到要删除的记录");
            }, "删除失败");
        }

        public Book? GetBookById(int id)
        {
            return TryQuery(() =>
            {
                const string sql = "SELECT * FROM books WHERE Id=@Id;";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Id", id)
                };
                var dt = _dbHelper.ExecuteQuery(sql, parameters);
                if (dt.Rows.Count == 0) return null; // 未找到记录
                return DataRowToBook(dt.Rows[0]);
            });
        }


        public IEnumerable<Book>? GetAllBooks()
        {
            return TryQuery(() =>
            {
                const string sql = "SELECT * FROM books;";
                var dt = _dbHelper.ExecuteQuery(sql);
                var books = new List<Book>();
                foreach (DataRow row in dt.Rows)
                {
                    books.Add(DataRowToBook(row));
                }
                return books;
            });
        }

        public IEnumerable<Book>? SearchBooks(string keyword)
        {
            return TryQuery(() =>
            {
                const string sql = @"SELECT * FROM books 
                    WHERE Title LIKE @kw OR Author LIKE @kw OR ISBN LIKE @kw OR Description LIKE @kw;";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@kw", $"%{keyword}%")
                };
                var dt = _dbHelper.ExecuteQuery(sql, parameters);
                var books = new List<Book>();
                foreach (DataRow row in dt.Rows)
                {
                    books.Add(DataRowToBook(row));
                }
                return books;
            });
        }

        public IEnumerable<Book>? GetBooksByStatus(bool isAvailable)
        {
            return TryQuery(() =>
            {
                const string sql = "SELECT * FROM books WHERE IsAvailable=@IsAvailable;";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@IsAvailable", isAvailable)
                };
                var dt = _dbHelper.ExecuteQuery(sql, parameters);
                var books = new List<Book>();
                foreach (DataRow row in dt.Rows)
                {
                    books.Add(DataRowToBook(row));
                }
                return books;
            });

            //const string sql = "SELECT * FROM books WHERE IsAvailable=@IsAvailable;";
            //var books = new List<Book>();
            //var parameters = new MySqlParameter[]
            //{
            //    new MySqlParameter("@IsAvailable", isAvailable)
            //};
            //try
            //{
            //    var dt = _dbHelper.ExecuteQuery(sql, parameters);
            //    foreach (DataRow row in dt.Rows)
            //    {
            //        books.Add(DataRowToBook(row));
            //    }
            //}
            //catch (Exception ex)
            //{
            //    return new List<Book>(); // 返回空集合
            //}
            //return books;
        }
        // yield return 方式的实现GetBooksByStatus
        //public IEnumerable<Book> GetBooksByStatus(bool isAvailable)
        //{
        //    const string sql = "SELECT * FROM books WHERE IsAvailable=@IsAvailable;";
        //    var parameters = new MySqlParameter[]
        //    {
        //        new MySqlParameter("@IsAvailable", isAvailable)
        //    };
        //    var dt = _dbHelper.ExecuteQuery(sql, parameters);
        //    foreach (DataRow row in dt.Rows)
        //    {
        //        yield return DataRowToBook(row);
        //    }
        //}


        /// <summary>
        /// 构建MySqlParameter数组，减少重复代码
        /// </summary>
        private MySqlParameter[] CreateParametersFromBook(Book book, bool includeId = false)
        {
            var list = new List<MySqlParameter>
            {
                new MySqlParameter("@Title", book.Title),
                new MySqlParameter("@Author", book.Author ?? string.Empty),
                new MySqlParameter("@ISBN", book.ISBN ?? string.Empty),
                new MySqlParameter("@PublicationDate", book.PublicationDate),
                new MySqlParameter("@IsAvailable", book.IsAvailable),
                new MySqlParameter("@TotalCopies", book.TotalCopies),
                new MySqlParameter("@AvailableCopies", book.AvailableCopies),
                new MySqlParameter("@Description", book.Description ?? string.Empty)
            };
            if (includeId)
                list.Add(new MySqlParameter("@Id", book.Id));
            return list.ToArray();
        }

        /// <summary>
        /// 统一异常处理，减少重复try-catch
        /// </summary>
        private OperationResult TryExecute(Func<OperationResult> action, string errorMsg)
        {
            try
            {
                return action();
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"{errorMsg}: {ex.Message}");
            }
        }

        /// <summary>
        /// 查询通用异常处理，返回T类型，异常时返回默认值（如null或空集合）
        /// </summary>
        private T? TryQuery<T>(Func<T> action)
        {
            try
            {
                return action();
            }
            catch (Exception ex)
            {
                // 可记录日志
                if (typeof(T) == typeof(IEnumerable<Book>))
                    return (T)(object)new List<Book>();
                return default;
            }
        }

        /// <summary>
        /// DataRow转Book实体
        /// </summary>
        private Book DataRowToBook(DataRow row)
        {
            return new Book
            {
                Id = Convert.ToInt32(row["Id"]),
                Title = row["Title"].ToString() ?? "",
                Author = row["Author"].ToString() ?? "",
                ISBN = row["ISBN"].ToString() ?? "",
                PublicationDate = row["PublicationDate"] is DateTime dt ? dt : DateTime.Parse(row["PublicationDate"].ToString() ?? "2000-01-01"),
                IsAvailable = Convert.ToBoolean(row["IsAvailable"]),
                TotalCopies = Convert.ToInt32(row["TotalCopies"]),
                AvailableCopies = Convert.ToInt32(row["AvailableCopies"]),
                Description = row["Description"]?.ToString()
            };
        }
    }
}