using _13_library.Core.Common;
using _13_library.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Data.Interfaces
{
    internal interface IBorrowRepository
    {
        OperationResult AddBorrowRecord(BorrowRecord record);
        OperationResult UpdateBorrowRecord(BorrowRecord record);
        OperationResult ReturnBook(int recordId, DateTime returnDate);
        BorrowRecord? GetBorrowRecordById(int id);
        IEnumerable<BorrowRecord>? GetBorrowRecordsByUserId(int userId);
        IEnumerable<BorrowRecord>? GetBorrowRecordsByBookId(int bookId);
        IEnumerable<BorrowRecord>? GetAllBorrowRecords();
        IEnumerable<BorrowRecord>? GetOverdueBorrows();
    }
}
