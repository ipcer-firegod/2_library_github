using _13_library.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Core.DTOs
{
    internal class BorrowRecordDto
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int UserId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string? Notes { get; set; }


        public string BookTitle { get; set; }
        public string UserName { get; set; }
        public string BorrowDateString => BorrowDate.ToString("yyyy-MM-dd");
        public string DueDateString => DueDate.ToString("yyyy-MM-dd");
        public string? ReturnDateString => ReturnDate?.ToString("yyyy-MM-dd");
        public string Status
        {
            get
            {
                if (ReturnDate.HasValue)
                    return "已归还";
                if (DateTime.Now > DueDate)
                    return "已逾期";
                return "借阅中";
            }
        }
        public int? OverdueDays
        {
            get
            {
                if (ReturnDate.HasValue || DateTime.Now <= DueDate)
                    return null;
                return (int)(DateTime.Now - DueDate).TotalDays;
            }
        }


        // Entity转DTO
        public static BorrowRecordDto FromEntity(BorrowRecord record)
        {
            if (record == null) return null;
            return new BorrowRecordDto
            {
                Id = record.Id,
                BookId = record.BookId,
                UserId = record.UserId,
                BorrowDate = record.BorrowDate,
                DueDate = record.DueDate,
                ReturnDate = record.ReturnDate,
                Notes = record.Notes,
                BookTitle = record.Book?.Title ?? "未知书籍",
                UserName = record.User?.Username ?? "未知用户"
            };
        }
        // DTO转Entity
        public BorrowRecord ToEntity()
        {
            return new BorrowRecord
            {
                Id = this.Id,
                BookId = this.BookId,
                UserId = this.UserId,
                BorrowDate = this.BorrowDate,
                DueDate = this.DueDate,
                ReturnDate = this.ReturnDate,
                Notes = this.Notes
            };
        }
    }
}
