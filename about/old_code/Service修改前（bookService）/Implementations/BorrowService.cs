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

        public BorrowService(IBorrowRepository borrowRepository)
        {
            _borrowRepository = borrowRepository;
        }

        public OperationResult AddBorrowRecord(BorrowRecordDto recordDto)
        {

            BorrowRecord record = recordDto.ToEntity();

            return _borrowRepository.Add(record);
        }

        public OperationResult UpdateBorrowRecord(BorrowRecordDto recordDto)
        {
 

            var existingRecord = _borrowRepository.GetById(recordDto.Id)?.Data;
            if (existingRecord == null)
            {
                return new OperationResult(false, "借阅记录不存在");
            }

            BorrowRecord record = recordDto.ToEntity();

            return _borrowRepository.Update(record);

        }
        public OperationResult DeleteBorrowRecord(int id)
        {
            var record = _borrowRepository.GetById(id)?.Data;
            if (record == null)
            {
                return new OperationResult(false, "借阅记录不存在");
            }

            return _borrowRepository.Delete(id);
        }


        public OperationResult<BorrowRecordDto> GetRecordById(int id)
        {
            var record = _borrowRepository.GetById(id)?.Data;
            return record != null
                ? OperationResult<BorrowRecordDto>.SuccessResult(BorrowRecordDto.FromEntity(record), "获取借阅记录成功")
                : OperationResult<BorrowRecordDto>.FailureResult("未找到指定借阅记录");
        }


        public OperationResult<IEnumerable<BorrowRecordDto>> GetAllRecords()
        {
            var records = _borrowRepository.GetAll().Data;
            return records != null
                ? OperationResult<IEnumerable<BorrowRecordDto>>.SuccessResult(records.Select(BorrowRecordDto.FromEntity), "获取所有借阅记录成功")
                : OperationResult<IEnumerable<BorrowRecordDto>>.FailureResult("未找到任何借阅记录");
        }


        public OperationResult<IEnumerable<BorrowRecordDto>> SearchRecords(string? keyword = null, string? field = null)
        {
            var records = _borrowRepository.Search(keyword, field).Data;
            return records != null
                ? OperationResult<IEnumerable<BorrowRecordDto>>.SuccessResult(records.Select(BorrowRecordDto.FromEntity), "搜索借阅记录成功")
                : OperationResult<IEnumerable<BorrowRecordDto>>.FailureResult("未找到匹配的借阅记录");
        }



        public OperationResult ReturnBook(int recordId)
        {
            return _borrowRepository.ReturnBook(recordId);
        }
        
        public OperationResult<IEnumerable<BorrowRecordDto>> GetOverdueBorrows()
        {
            var overdueRecords = _borrowRepository.GetOverdueBorrows().Data;
            return overdueRecords != null
                ? OperationResult<IEnumerable<BorrowRecordDto>>.SuccessResult(overdueRecords.Select(BorrowRecordDto.FromEntity), "获取逾期借阅记录成功")
                : OperationResult<IEnumerable<BorrowRecordDto>>.FailureResult("未找到任何逾期借阅记录");
        }


    }
}