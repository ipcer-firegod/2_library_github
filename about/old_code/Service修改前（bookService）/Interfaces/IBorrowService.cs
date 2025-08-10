using _13_library.Core.Common;
using _13_library.Core.DTOs;
using _13_library.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Service.Interfaces
{
    public interface IBorrowService
    {
        OperationResult AddBorrowRecord(BorrowRecordDto recordDto);
        OperationResult UpdateBorrowRecord(BorrowRecordDto recordDto);
        OperationResult DeleteBorrowRecord(int id);
        OperationResult<BorrowRecordDto> GetRecordById(int id);
        OperationResult<IEnumerable<BorrowRecordDto>> GetAllRecords();
        OperationResult<IEnumerable<BorrowRecordDto>> SearchRecords(string? keyword = null, string? field = null);


        
        OperationResult ReturnBook(int id);
        OperationResult<IEnumerable<BorrowRecordDto>> GetOverdueBorrows();
    }
}
