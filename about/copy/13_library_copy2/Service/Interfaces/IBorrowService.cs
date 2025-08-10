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
    internal interface IBorrowService
    {
        OperationResult AddBorrowRecord(BorrowRecordDto recordDto);
        OperationResult UpdateBorrowRecord(BorrowRecordDto recordDto);
        OperationResult ReturnBook(int recordId, DateTime returnDate);
        BorrowRecordDto? GetBorrowRecordById(int id);
        IEnumerable<BorrowRecordDto>? GetBorrowRecordsByUserId(int userId);
        IEnumerable<BorrowRecordDto>? GetBorrowRecordsByBookId(int bookId);
        IEnumerable<BorrowRecordDto>? GetAllBorrowRecords();
        IEnumerable<BorrowRecordDto>? GetOverdueBorrows();
    }
}
