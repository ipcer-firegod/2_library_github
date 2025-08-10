using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Core.Entities
{
    public class BorrowRecord
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int UserId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string? Notes { get; set; }


        // 导航属性
        public virtual Book Book { get; set; }
        public virtual User User { get; set; }

        public BorrowRecord() { }
        public BorrowRecord(int id, int bookId, int userId, DateTime borrowDate, DateTime dueDate, DateTime? returnDate = null, string? notes = null)
        {
            Id = id;
            BookId = bookId;
            UserId = userId;
            BorrowDate = borrowDate;
            DueDate = dueDate;
            ReturnDate = returnDate;
            Notes = notes;
        }
    }
}
