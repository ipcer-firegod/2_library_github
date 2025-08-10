using _13_library.Core.Common;
using _13_library.Core.DTOs;

namespace _13_library.Service.Interfaces
{
    public interface IBorrowService : IBaseService<BorrowRecordDto>
    {
        OperationResult ReturnBook(int id);
        OperationResult<IEnumerable<BorrowRecordDto>> GetOverdueBorrows();
}
}