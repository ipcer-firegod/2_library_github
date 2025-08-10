using _13_library.Core.Common;
using _13_library.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Data.Interfaces
{
    internal interface IBookRepository
    {
        OperationResult AddBook(Book book);
        OperationResult UpdateBook(Book book);
        OperationResult DeleteBook(int id);
        Book? GetBookById(int id);
        IEnumerable<Book>? GetAllBooks();
        IEnumerable<Book>? SearchBooks(string keyword);
        IEnumerable<Book>? GetBooksByStatus(bool isAvailable);
    }
}
