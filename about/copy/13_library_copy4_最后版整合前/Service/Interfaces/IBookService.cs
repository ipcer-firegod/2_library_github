using _13_library.Core.Common;
using _13_library.Core.DTOs;

namespace _13_library.Service.Interfaces
{
    public interface IBookService : IBaseService<BookDto>
    {
        // 添加库存更新方法
        OperationResult DecreaseAvailableCopies(int bookId);
        OperationResult IncreaseAvailableCopies(int bookId);

        // OperationResult<IEnumerable<BookDto>> GetAvailableBooks();
        // OperationResult<IEnumerable<BookDto>> GetBorrowedBooks();

        // 借书和还书是在这里还是BorrowService里做？先按下不表，之后再说。
        // OperationResult BorrowBook(int bookId, int userId);
        // OperationResult ReturnBook(int bookId);
    }
}
