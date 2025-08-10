using _13_library.Core.Entities;
using _13_library.Data.Database;
using _13_library.Data.Interfaces;
//using _13_library.Service.Repositories;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace _13_library.Data.Repositories
{
    public class BookRepository : BaseRepository<Book>, IBookRepository
    {
        // 构造函数注入并指定表名和默认搜索字段
        public BookRepository(IDatabaseHelper dbHelper, ILogger<BookRepository> logger)
            : base(dbHelper, logger, "books", new[] { "Title", "Author", "ISBN", "Description" })
        {
        }

        // 仅实现实体特有逻辑
        protected override Book DataRowToEntity(DataRow row)
        {
            if (row == null) return null!;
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

        protected override MySqlParameter[] CreateParameters(Book book, bool includeId)
        {
            var parameters = new[] {
                new MySqlParameter("@Title", book.Title),
                new MySqlParameter("@Author", book.Author ?? (object)DBNull.Value),
                new MySqlParameter("@ISBN", book.ISBN ?? (object)DBNull.Value),
                new MySqlParameter("@PublicationDate", book.PublicationDate),
                new MySqlParameter("@TotalCopies", book.TotalCopies),
                new MySqlParameter("@AvailableCopies", book.AvailableCopies),
                new MySqlParameter("@Description", book.Description ?? (object)DBNull.Value)
            };

            if (includeId)
            {
                return parameters.Concat(new[] { new MySqlParameter("@Id", book.Id) }).ToArray();
            }
            return parameters;
        }
    }
}