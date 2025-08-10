using _13_library.Core.Common;
using _13_library.Core.DTOs;

namespace _13_library.Service.Interfaces
{
    public interface IBookService
    {
        OperationResult Add(BookDto bookDto); // 应该有、用bool吗？（在OperationResult后）
        OperationResult Update(BookDto bookDto);
        OperationResult Delete(int id);
        OperationResult<BookDto> GetById(int id);
        OperationResult<IEnumerable<BookDto>> GetAll();
        OperationResult<IEnumerable<BookDto>> Search(string? keyword = null, string? field = null);


        // OperationResult<IEnumerable<BookDto>> GetAvailableBooks();
        // OperationResult<IEnumerable<BookDto>> GetBorrowedBooks();

        // 借书和还书是在这里还是BorrowService里做？先按下不表，之后再说。
        // OperationResult BorrowBook(int bookId, int userId);
        // OperationResult ReturnBook(int bookId);
    }
}
