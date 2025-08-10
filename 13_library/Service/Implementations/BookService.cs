using _13_library.Core.Common;
using _13_library.Core.DTOs;
using _13_library.Core.Entities;
using _13_library.Data.Interfaces;
using _13_library.Service.Base;
using _13_library.Service.Interfaces;
using FluentValidation;

namespace _13_library.Service.Implementations
{
    public class BookService : BaseService<BookDto, Book, IBookRepository>, IBookService
    {
        private readonly IBorrowRepository _borrowRepository;

        // 修改构造函数注入IBorrowRepository
        public BookService(IBookRepository bookRepository, IValidator<BookDto> validator, IBorrowRepository borrowRepository)
            : base(bookRepository, validator)
        {
            _borrowRepository = borrowRepository;
        }

        // 重写Delete方法添加检查逻辑
        public override OperationResult Delete(int id)
        {
            //MessageBox.Show("确定删除吗？");

            // 1. 检查是否存在未归还的借阅记录
            var borrowResult = _borrowRepository.GetActiveBorrowsByBookId(id);
            if (!borrowResult.Success)
                return OperationResult.FailureResult("检查借阅记录失败: " + borrowResult.Message);

            if (borrowResult.Data.Any())
                return OperationResult.FailureResult("无法删除图书: 存在" + borrowResult.Data.Count() + "条未归还的借阅记录");

            // 2. 执行删除操作
            return base.Delete(id);
        }

        protected override Book DtoToEntity(BookDto dto) => dto.ToEntity();
        protected override BookDto EntityToDto(Book entity) => BookDto.FromEntity(entity);


        // 减少可用库存
        public OperationResult DecreaseAvailableCopies(int bookId)
        {
            var bookResult = _repository.GetById(bookId);
            if (!bookResult.Success) return OperationResult.FailureResult(bookResult.Message);

            var book = bookResult.Data;
            if (book.AvailableCopies <= 0)
                return OperationResult.FailureResult("书籍库存不足，无法借出");

            book.AvailableCopies--;
            return _repository.Update(book);
        }

        // 增加可用库存
        public OperationResult IncreaseAvailableCopies(int bookId)
        {
            var bookResult = _repository.GetById(bookId);
            if (!bookResult.Success) return OperationResult.FailureResult(bookResult.Message);

            var book = bookResult.Data;
            if (book.AvailableCopies >= book.TotalCopies)
                return OperationResult.FailureResult("库存数量异常，无法增加");

            book.AvailableCopies++;
            return _repository.Update(book);
        }

    }
}