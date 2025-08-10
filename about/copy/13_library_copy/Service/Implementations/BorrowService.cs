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
        private readonly IBookService _bookService;
        private readonly IUserService _userService;

        public BorrowService(IBorrowRepository borrowRepository, IBookService bookService, IUserService userService)
        {
            _borrowRepository = borrowRepository;
            _bookService = bookService;
            _userService = userService;
        }

        public OperationResult AddBorrowRecord(BorrowRecordDto recordDto)
        {
            var validationResult = ValidateBorrowRecord(recordDto);
            if (!validationResult.Success) return validationResult;

            return TryExecute(() =>
            {
                var borrowRecord = MapToEntity(recordDto);
                return _borrowRepository.AddBorrowRecord(borrowRecord);
            }, "添加借阅记录失败");
        }

        public OperationResult UpdateBorrowRecord(BorrowRecordDto recordDto)
        {
            var validationResult = ValidateBorrowRecord(recordDto);
            if (!validationResult.Success) return validationResult;

            return TryExecute(() =>
            {
                var existingRecord = _borrowRepository.GetBorrowRecordById(recordDto.Id);
                if (existingRecord == null)
                    return new OperationResult(false, "借阅记录不存在");

                var borrowRecord = MapToEntity(recordDto);
                return _borrowRepository.UpdateBorrowRecord(borrowRecord);
            }, "更新借阅记录失败");
        }

        public OperationResult ReturnBook(int recordId, DateTime returnDate)
        {
            return TryExecute(() =>
            {
                var existingRecord = _borrowRepository.GetBorrowRecordById(recordId);
                if (existingRecord == null)
                    return new OperationResult(false, "借阅记录不存在");

                return _borrowRepository.ReturnBook(recordId, returnDate);
            }, "归还图书失败");
        }

        public BorrowRecordDto? GetBorrowRecordById(int id)
        {
            try
            {
                var record = _borrowRepository.GetBorrowRecordById(id);
                return record == null ? null : MapToDto(record);
            }
            catch (Exception ex)
            {
                throw new Exception($"获取借阅记录失败: {ex.Message}");
            }
        }

        public IEnumerable<BorrowRecordDto> GetBorrowRecordsByUserId(int userId)
        {
            return MapToDtosSafe(_borrowRepository.GetBorrowRecordsByUserId(userId), "获取用户借阅记录失败");
        }

        public IEnumerable<BorrowRecordDto> GetBorrowRecordsByBookId(int bookId)
        {
            return MapToDtosSafe(_borrowRepository.GetBorrowRecordsByBookId(bookId), "获取图书借阅记录失败");
        }

        public IEnumerable<BorrowRecordDto> GetAllBorrowRecords()
        {
            return MapToDtosSafe(_borrowRepository.GetAllBorrowRecords(), "获取所有借阅记录失败");
        }

        public IEnumerable<BorrowRecordDto> GetOverdueBorrows()
        {
            return MapToDtosSafe(_borrowRepository.GetOverdueBorrows(), "获取逾期借阅记录失败");
        }


        #region 私有辅助方法

        /// <summary>
        /// 统一异常处理
        /// </summary>
        private OperationResult TryExecute(Func<OperationResult> action, string errorMsg)
        {
            try
            {
                return action();
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"{errorMsg}: {ex.Message}");
            }
        }

        /// <summary>
        /// 校验借阅记录DTO
        /// </summary>
        private OperationResult ValidateBorrowRecord(BorrowRecordDto recordDto)
        {
            return BorrowValidator.Validate(recordDto);
        }

        /// <summary>
        /// 实体转DTO
        /// </summary>
        private BorrowRecordDto MapToDto(BorrowRecord record)
        {
            var book = _bookService.GetBookById(record.BookId);
            var user = _userService.GetUserById(record.UserId);
            return new BorrowRecordDto
            {
                Id = record.Id,
                BookId = record.BookId,
                BookTitle = book?.Title ?? string.Empty,
                UserId = record.UserId,
                Username = user?.Username ?? string.Empty,
                BorrowDate = record.BorrowDate,
                DueDate = record.DueDate,
                ReturnDate = record.ReturnDate,
                Notes = record.Notes
            };
        }

        /// <summary>
        /// DTO转实体
        /// </summary>
        private BorrowRecord MapToEntity(BorrowRecordDto dto)
        {
            return new BorrowRecord
            {
                Id = dto.Id,
                BookId = dto.BookId,
                UserId = dto.UserId,
                BorrowDate = dto.BorrowDate,
                DueDate = dto.DueDate,
                ReturnDate = dto.ReturnDate,
                Notes = dto.Notes
            };
        }

        /// <summary>
        /// 批量实体转DTO，带异常处理
        /// </summary>
        private IEnumerable<BorrowRecordDto> MapToDtosSafe(IEnumerable<BorrowRecord> records, string errorMsg)
        {
            try
            {
                return records.Select(MapToDto).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"{errorMsg}: {ex.Message}");
            }
        }

        #endregion
    }
}