using _13_library.Core.Common;
using _13_library.Core.DTOs;

namespace _13_library.Service.Interfaces
{
    public interface IBookService
    {
        OperationResult<bool> Add(BookDto bookDto);
        OperationResult<bool> Update(BookDto bookDto);
        OperationResult<bool> Delete(int id);
        OperationResult<BookDto> GetBookById(int id);
        OperationResult<IEnumerable<BookDto>> GetAll();
        OperationResult<IEnumerable<BookDto>> Search(string? keyword = null, string? field = null);


        // OperationResult<IEnumerable<BookDto>> GetAvailableBooks();
        // OperationResult<IEnumerable<BookDto>> GetBorrowedBooks();

        // 借书和还书是在这里还是BorrowService里做？先按下不表，之后再说。
        // OperationResult BorrowBook(int bookId, int userId);
        // OperationResult ReturnBook(int bookId);
    }
}
