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
    internal class BorrowService : IBorrowService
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

        public IEnumerable<BorrowRecordDto>? GetAllBorrowRecord()
        {
            var records = _borrowRepository.GetAllBorrowRecords();
            return records?.Select(BorrowRecordDto.FromEntity) ?? Enumerable.Empty<BorrowRecordDto>(); // ??是什么意思
        }

        public IEnumerable<BorrowRecordDto>? GetOverdueBorrows()
        {
            var overdueRecords = _borrowRepository.GetOverdueBorrows();
            return overdueRecords?.Select(BorrowRecordDto.FromEntity) ?? Enumerable.Empty<BorrowRecordDto>();
        }



        #region 私有辅助方法

        ///// <summary>
        ///// 统一异常处理 -- -- -- -- 在Repository中已经有异常处理了，这里不用了吧？
        ///// </summary>
        //private OperationResult TryExecute(Func<OperationResult> action, string errorMsg)
        //{
        //    try
        //    {
        //        return action();
        //    }
        //    catch (Exception ex)
        //    {
        //        return new OperationResult(false, $"{errorMsg}: {ex.Message}");
        //    }
        //}


        #endregion
    }
}