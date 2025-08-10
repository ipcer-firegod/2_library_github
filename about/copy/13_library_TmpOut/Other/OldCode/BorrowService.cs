using _13_library.Core.Common;
using _13_library.Core.DTOs;
using _13_library.Core.Entities;
using _13_library.Data.Interfaces;
using _13_library.Data.Repositories;
using _13_library.Service.Interfaces;
using _13_library.Service.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.z_Other.OldCode
{
    internal class BorrowService : IBorrowService
    {
        private readonly IBorrowRepository _borrowRepository;
        private readonly IBookService _bookService; // 依赖注入的 IBookService
        private readonly IUserService _userService; // 依赖注入的 IUserService

        public BorrowService(IBorrowRepository borrowRepository, IBookService bookService, IUserService userService)
        {
            _borrowRepository = borrowRepository;
            _bookService = bookService;
            _userService = userService;
        }

        public OperationResult AddBorrowRecord(BorrowRecordDto recordDto)
        {
            var validationResult = BorrowValidator.Validate(recordDto);
            if (!validationResult.Success)
            {
                return validationResult;
            }
            try
            {
                // 1. 检查 ？ 

                // 2. 映射DTO到实体
                var borrowRecord = new BorrowRecord
                {
                    BookId = recordDto.BookId,
                    // 如果BookRecord中没有BookTitle字段，但BookRecordDto中有，这里怎么使用BookTitle呢？
                    // 如果是从其他地方得到，那是从BookService中获取的？
                    //BookTitle = recordDto.BookTitle,
                    UserId = recordDto.UserId,
                    //Username = recordDto.Username,
                    BorrowDate = recordDto.BorrowDate,
                    DueDate = recordDto.DueDate,
                    ReturnDate = recordDto.ReturnDate,
                    Notes = recordDto.Notes
                };
                // 3. 调用仓储添加借阅记录AddBorrowRecord
                var result = _borrowRepository.AddBorrowRecord(borrowRecord);
                // 4. 返回操作结果
                return result;
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"添加借阅记录失败: {ex.Message}");
            }
        }

        public OperationResult UpdateBorrowRecord(BorrowRecordDto recordDto)
        {
            var validationResult = BorrowValidator.Validate(recordDto);
            if (!validationResult.Success)
            {
                return validationResult;
            }
            try
            {
                // 0. 检查记录是否存在
                var existingRecord = _borrowRepository.GetBorrowRecordById(recordDto.Id);
                if (existingRecord == null)
                {
                    return new OperationResult(false, "借阅记录不存在");
                }

                // 1. 映射DTO到实体
                var borrowRecord = new BorrowRecord
                {
                    Id = recordDto.Id,
                    BookId = recordDto.BookId,
                    //BookTitle = recordDto.BookTitle,
                    UserId = recordDto.UserId,
                    //Username = recordDto.Username,
                    BorrowDate = recordDto.BorrowDate,
                    DueDate = recordDto.DueDate,
                    ReturnDate = recordDto.ReturnDate,
                    Notes = recordDto.Notes
                };
                // 2. 调用仓储更新借阅记录UpdateBorrowRecord
                var result = _borrowRepository.UpdateBorrowRecord(borrowRecord);
                // 3. 返回操作结果
                return result;
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"更新借阅记录失败: {ex.Message}");
            }
        }

        public OperationResult ReturnBook(int recordId, DateTime returnDate)
        {
            try
            {
                // 0. 检查记录是否存在
                var existingRecord = _borrowRepository.GetBorrowRecordById(recordId);
                if (existingRecord == null)
                {
                    return new OperationResult(false, "借阅记录不存在");
                }
                // 1. 调用仓储归还图书ReturnBook
                var result = _borrowRepository.ReturnBook(recordId, returnDate);
                // 2. 返回操作结果
                return result;
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"归还图书失败: {ex.Message}");
            }
        }
        public BorrowRecordDto GetBorrowRecordById(int id)
        {
            try
            {
                // 1. 调用仓储获取借阅记录GetBorrowRecordById
                var record = _borrowRepository.GetBorrowRecordById(id);
                if (record == null)
                {
                    return null; // 或者抛出异常
                }
                // 2. 映射实体到DTO
                var recordDto = MapToDto(record);
                return recordDto;
            }
            catch (Exception ex)
            {
                throw new Exception($"获取借阅记录失败: {ex.Message}");
            }
        }
        public IEnumerable<BorrowRecordDto> GetBorrowRecordsByUserId(int userId)
        {
            try
            {
                // 1. 调用仓储获取用户的借阅记录GetBorrowRecordsByUserId
                var records = _borrowRepository.GetBorrowRecordsByUserId(userId);
                // 2. 映射实体到DTO
                return records.Select(MapToDto);
            }
            catch (Exception ex)
            {
                throw new Exception($"获取用户借阅记录失败: {ex.Message}");
            }
        }

        public IEnumerable<BorrowRecordDto> GetBorrowRecordsByBookId(int bookId)
        {
            try
            {
                var records = _borrowRepository.GetBorrowRecordsByBookId(bookId);
                return records.Select(MapToDto);
            }
            catch (Exception ex)
            {
                throw new Exception($"获取图书借阅记录失败: {ex.Message}");
            }
        }

        public IEnumerable<BorrowRecordDto> GetAllBorrowRecordDtos()
        {
            try
            {
                var records = _borrowRepository.GetAllBorrowRecords();
                return records.Select(MapToDto);
            }
            catch (Exception ex)
            {
                throw new Exception($"获取所有借阅记录失败: {ex.Message}");
            }
        }

        public IEnumerable<BorrowRecordDto> GetOverdueBorrows()
        {
            try
            {
                var overdueRecords = _borrowRepository.GetOverdueBorrows();
                return overdueRecords.Select(MapToDto);
            }
            catch (Exception ex)
            {
                throw new Exception($"获取逾期借阅记录失败: {ex.Message}");
            }
        }

        // 辅助方法：映射实体到DTO
        private BorrowRecordDto MapToDto(BorrowRecord record)
        {
            var book = _bookService.GetBookById(record.BookId);
            var User = _userService.GetUserById(record.UserId);
            return new BorrowRecordDto
            {
                Id = record.Id,
                BookId = record.BookId,

                BookTitle = book?.Title ?? string.Empty,

                UserId = record.UserId,
                // 其他字段...
                Username = User?.Username ?? string.Empty, // 假设User实体有Username属性

                BorrowDate = record.BorrowDate,
                DueDate = record.DueDate,
                ReturnDate = record.ReturnDate,
                Notes = record.Notes
            };
        }
    }
}
