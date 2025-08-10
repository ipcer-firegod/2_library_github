using _13_library.Core.Common;
using _13_library.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Data.Interfaces
{
    public interface IBookRepository
    {
        OperationResult AddBook(Book book);
        OperationResult UpdateBook(Book book);
        OperationResult DeleteBook(int id);
        OperationResult<Book> GetBookById(int id);
        OperationResult<IEnumerable<Book>> GetAllBooks();
        OperationResult<IEnumerable<Book>> SearchBooks(string keyword = null, string field = null);

        // IEnumerable<Book>? SearchBooksByTitle(string title);
        // IEnumerable<Book>? SearchBooksByAuthor(string author);
        // IEnumerable<Book>? SearchBooksByISBN(string isbn);
        // IEnumerable<Book>? SearchBooksByKeyword(string keyword);
    }
}
