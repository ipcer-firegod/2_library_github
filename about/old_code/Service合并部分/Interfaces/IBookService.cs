using _13_library.Core.Common;
using _13_library.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Service.Interfaces
{
    public interface IBookService
    {
        OperationResult AddBook(BookDto bookDto);
        OperationResult UpdateBook(BookDto bookDto);
        OperationResult DeleteBook(int id);
        BookDto? GetBookById(int id);
        IEnumerable<BookDto>? GetAllBooks();
        IEnumerable<BookDto>? SearchBooks(string keyword);

        // 之后再加上此功能
        // IEnumerable<BookDto>? GetAvailableBooks();



    }
}
