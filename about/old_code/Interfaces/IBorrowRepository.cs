using _13_library.Core.Common;
using _13_library.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Data.Interfaces
{
    public interface IBorrowRepository
    {
        OperationResult AddBorrowRecord(BorrowRecord record);
        OperationResult UpdateBorrowRecord(BorrowRecord record);

        // OperationResult DeleteBorrowRecord(int id);
        OperationResult ReturnBook(int id);

        OperationResult<BorrowRecord> GetBorrowRecordById(int id);
        OperationResult<IEnumerable<BorrowRecord>> GetAllBorrowRecords();
        OperationResult<IEnumerable<BorrowRecord>> SearchRecords(string? keyword = null, string? field = null);

        OperationResult<IEnumerable<BorrowRecord>> GetOverdueBorrows();
    }
}
