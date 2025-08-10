using _13_library.Core.Common;
using _13_library.Core.DTOs;
using _13_library.Core.Entities;
using _13_library.Data.Interfaces;
using _13_library.Service.Interfaces;
using FluentValidation;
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
        private readonly IValidator<BorrowRecordDto> _validator;


        public BorrowService(IBorrowRepository borrowRepository, IValidator<BorrowRecordDto> validator)
        {
            _borrowRepository = borrowRepository;
            _validator = validator;
        }
        public OperationResult Add(BorrowRecordDto dto)
        {
            var validation = _validator.Validate(dto);
            if (!validation.IsValid)
                return OperationResult.FailureResult(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var entity = dto.ToEntity();
            return _borrowRepository.Add(entity);
        }

        public OperationResult Update(BorrowRecordDto dto)
        {
            var validation = _validator.Validate(dto);
            if (!validation.IsValid)
                return OperationResult.FailureResult(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var entity = dto.ToEntity();
            return _borrowRepository.Update(entity);
        }

        public OperationResult Delete(int id)
        {
            return _borrowRepository.Delete(id);
        }

        public OperationResult<BorrowRecordDto> GetById(int id)
        {
            var result = _borrowRepository.GetById(id);
            if (!result.Success) return OperationResult<BorrowRecordDto>.FailureResult(result.Message);
            return OperationResult<BorrowRecordDto>.SuccessResult(BorrowRecordDto.FromEntity(result.Data));
        }

        public OperationResult<IEnumerable<BorrowRecordDto>> GetAll()
        {
            var result = _borrowRepository.GetAll();
            if (!result.Success) return OperationResult<IEnumerable<BorrowRecordDto>>.FailureResult(result.Message);
            return OperationResult<IEnumerable<BorrowRecordDto>>.SuccessResult(result.Data.Select(BorrowRecordDto.FromEntity));
        }

        public OperationResult<IEnumerable<BorrowRecordDto>> Search(string? keyword = null, string? field = null)
        {
            var result = _borrowRepository.Search(keyword, field);
            if (!result.Success) return OperationResult<IEnumerable<BorrowRecordDto>>.FailureResult(result.Message);
            return OperationResult<IEnumerable<BorrowRecordDto>>.SuccessResult(result.Data.Select(BorrowRecordDto.FromEntity));
        }


        public OperationResult ReturnBook(int id)
        {
            var result = _borrowRepository.ReturnBook(id);
            return result.Success
                ? OperationResult.SuccessResult(true, result.Message)
                : OperationResult.FailureResult(result.Message);
        }

        public OperationResult<IEnumerable<BorrowRecordDto>> GetOverdueBorrows()
        {
            var result = _borrowRepository.GetOverdueBorrows();
            if (!result.Success) return OperationResult<IEnumerable<BorrowRecordDto>>.FailureResult(result.Message);
            return OperationResult<IEnumerable<BorrowRecordDto>>.SuccessResult(result.Data.Select(BorrowRecordDto.FromEntity));
        }


    }
}