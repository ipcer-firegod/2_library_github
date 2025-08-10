using _13_library.Core.Common;
using _13_library.Core.DTOs;
using _13_library.Core.Entities;
using _13_library.Data.Interfaces;
using _13_library.Service.Interfaces;
using _13_library.Service.Validation;
using System;
using System.Collections.Generic;
using System.Linq;

namespace _13_library.Service.Implementations
{
    /// <summary>
    /// 借阅服务实现，负责借阅记录的增删改查及相关业务逻辑
    /// </summary>
    public class BorrowService : IBorrowService
    {
        private readonly IBorrowRepository _borrowRepository;
        private readonly BorrowValidator _validator;

        public BorrowService(IBorrowRepository borrowRepository, BorrowValidator validator)
        {
            _borrowRepository = borrowRepository;
            _validator = validator;
        }

        public OperationResult AddBorrowRecord(BorrowRecordDto recordDto)
        {
            var result = _validator.Validate(recordDto);
            if (!result.IsValid)
            {
                return new OperationResult(false, string.Join("\n", result.Errors.Select(e => e.ErrorMessage)));
            }

            BorrowRecord record = recordDto.ToEntity();

            return _borrowRepository.AddBorrowRecord(record);
        }

        public OperationResult UpdateBorrowRecord(BorrowRecordDto recordDto)
        {
            var result = _validator.Validate(recordDto);
            if (!result.IsValid)
            {
                return new OperationResult(false, string.Join("\n", result.Errors.Select(e => e.ErrorMessage)));
            }

            var existingRecord = _borrowRepository.GetBorrowRecordById(recordDto.Id);
            if (existingRecord == null)
            {
                return new OperationResult(false, "借阅记录不存在");
            }

            BorrowRecord record = recordDto.ToEntity();
            // BookService中有Borrow和Return功能，调用了BorrowRepository中的update方法，并且更新了book的信息
            // 那这里呢？我有些困惑了。（因为这里的UpdateBorrowRecord方法只是更新借阅记录的归还时间。详细可见Copilot）

            return _borrowRepository.UpdateBorrowRecord(record);

        }

        public OperationResult ReturnBook(int recordId, DateTime returnDate)
        {
            var record = _borrowRepository.GetBorrowRecordById(recordId);
            if (record == null)
                return new OperationResult(false, "借阅记录不存在");

            if (record.ReturnDate.HasValue)
                return new OperationResult(false, "该借阅记录已归还");

            // 只更新借阅记录的归还时间
            return _borrowRepository.ReturnBook(recordId, returnDate);
        }

        public BorrowRecordDto? GetBorrowRecordById(int id)
        {
            BorrowRecord? record = _borrowRepository.GetBorrowRecordById(id);
            return record == null ? null : BorrowRecordDto.FromEntity(record);
        }

        public IEnumerable<BorrowRecordDto>? GetBorrowRecordsByUserId(int userId)
        {
            return _borrowRepository.GetBorrowRecordsByUserId(userId)?.Select(BorrowRecordDto.FromEntity);
        }

        public IEnumerable<BorrowRecordDto>? GetBorrowRecordsByBookId(int bookId)
        {
            return _borrowRepository.GetBorrowRecordsByBookId(bookId)?.Select(BorrowRecordDto.FromEntity);
        }

        public IEnumerable<BorrowRecordDto>? GetAllBorrowRecords()
        {
            var records = _borrowRepository.GetAllBorrowRecords();
            return records?.Select(BorrowRecordDto.FromEntity) ?? Enumerable.Empty<BorrowRecordDto>(); // ??是什么意思
        }

        public IEnumerable<BorrowRecordDto>? GetOverdueBorrows()
        {
            var overdueRecords = _borrowRepository.GetOverdueBorrows();
            return overdueRecords?.Select(BorrowRecordDto.FromEntity) ?? Enumerable.Empty<BorrowRecordDto>();
        }



        // from BookService.cs
        public OperationResult BorrowBook(int bookId, int userId)
        {
            Book book = _bookRepository.GetBookById(bookId);
            if (book == null)
            {
                return new OperationResult(false, "未找到指定书籍");
            }

            if (!book.IsAvailable || book.AvailableCopies <= 0)
            {
                return new OperationResult(false, "该书当前不可借阅");
            }

            // 创建借阅记录
            var borrowRecord = new BorrowRecord
            {
                BookId = bookId,
                UserId = userId,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14), // 假设借阅期限为14天
                ReturnDate = null
            };

            OperationResult borrowResult = _borrowRepository.AddBorrowRecord(borrowRecord);
            if (!borrowResult.Success)
            {
                return borrowResult;
            }

            // 更新书籍信息
            book.AvailableCopies--;
            book.IsAvailable = book.AvailableCopies > 0;

            return _bookRepository.UpdateBook(book);
        }

        public OperationResult ReturnBook(int bookId)
        {
            Book book = _bookRepository.GetBookById(bookId);
            if (book == null)
            {
                return new OperationResult(false, "未找到指定书籍");
            }

            if (book.AvailableCopies >= book.TotalCopies)
            {
                return new OperationResult(false, "所有副本已归还，无需重复归还");
            }

            // 查找未归还的借阅记录
            IEnumerable<BorrowRecord>? borrowRecords = _borrowRepository.GetBorrowRecordsByBookId(bookId);
            BorrowRecord? recordToUpdate = borrowRecords?.FirstOrDefault(br => !br.ReturnDate.HasValue);

            if (recordToUpdate == null)
            {
                return new OperationResult(false, "未找到待归还的借阅记录");
            }

            // 更新借阅记录
            OperationResult returnResult = _borrowRepository.ReturnBook(recordToUpdate.Id, DateTime.Now);
            if (!returnResult.Success)
            {
                return returnResult;
            }

            book.AvailableCopies++;
            book.IsAvailable = true;

            return _bookRepository.UpdateBook(book);
        }

    }
}