using _13_library.Core.Common;
using _13_library.Core.DTOs;
using _13_library.Core.Entities;
using _13_library.Data.Interfaces;
using _13_library.Service.Base;
using _13_library.Service.Interfaces;
using FluentValidation;
using System.Collections.Generic;
using System.Linq;

namespace _13_library.Service.Implementations
{
    public class BorrowService : BaseService<BorrowRecordDto, BorrowRecord, IBorrowRepository>, IBorrowService
    {
        private readonly IBookService _bookService;

        public BorrowService(IBorrowRepository borrowRepository, IValidator<BorrowRecordDto> validator, IBookService bookService)
            : base(borrowRepository, validator)
        {
            _bookService = bookService;
        }

        protected override BorrowRecord DtoToEntity(BorrowRecordDto dto) => dto.ToEntity();
        protected override BorrowRecordDto EntityToDto(BorrowRecord entity) => BorrowRecordDto.FromEntity(entity);

        // 重写添加借阅记录方法，增加库存减少逻辑
        public override OperationResult Add(BorrowRecordDto dto)
        {
            // 先减少图书库存
            var stockResult = _bookService.DecreaseAvailableCopies(dto.BookId);
            if (!stockResult.Success)
                return OperationResult.FailureResult(stockResult.Message);

            // 再添加借阅记录
            return base.Add(dto);
        }

        //public OperationResult ReturnBook(int id) => _repository.ReturnBook(id);
        public OperationResult ReturnBook(int id)
        {
            // 先获取借阅记录
            var borrowResult = _repository.GetById(id);
            if (!borrowResult.Success)
                return OperationResult.FailureResult(borrowResult.Message);

            // 执行归还操作
            var returnResult = _repository.ReturnBook(id);
            if (!returnResult.Success)
                return OperationResult.FailureResult(returnResult.Message);

            // 增加图书库存
            return _bookService.IncreaseAvailableCopies(borrowResult.Data.BookId);
        }

        public OperationResult<IEnumerable<BorrowRecordDto>> GetOverdueBorrows()
        {
            var result = _repository.GetOverdueBorrows();
            if (!result.Success) return OperationResult<IEnumerable<BorrowRecordDto>>.FailureResult(result.Message);
            return OperationResult<IEnumerable<BorrowRecordDto>>.SuccessResult(result.Data.Select(EntityToDto));
        }
    }
}