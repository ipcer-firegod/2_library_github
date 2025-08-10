using _13_library.Core.Common;
using _13_library.Core.DTOs;

namespace _13_library.Service.Interfaces
{
    public interface IBorrowService
    {
        OperationResult Add(BorrowRecordDto dto);
        OperationResult Update(BorrowRecordDto dto);
        OperationResult Delete(int id);
        OperationResult<BorrowRecordDto> GetById(int id);
        OperationResult<IEnumerable<BorrowRecordDto>> GetAll();
        OperationResult<IEnumerable<BorrowRecordDto>> Search(string? keyword = null, string? field = null);
    

        OperationResult ReturnBook(int id);
        OperationResult<IEnumerable<BorrowRecordDto>> GetOverdueBorrows();
}
}