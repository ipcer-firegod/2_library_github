using _13_library.Core.Common;
using _13_library.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Data.Interfaces
{
    public interface IBorrowRepository : IRepository<BorrowRecord>
    {
        OperationResult ReturnBook(int id);
        OperationResult<IEnumerable<BorrowRecord>> GetOverdueBorrows();
        OperationResult<IEnumerable<BorrowRecord>> GetActiveBorrowsByBookId(int bookId);

    }
}
