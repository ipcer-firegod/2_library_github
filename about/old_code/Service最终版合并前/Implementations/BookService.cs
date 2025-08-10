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
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IValidator<BookDto> _validator;

        public BookService(IBookRepository bookRepository, IValidator<BookDto> validator)
        {
            _bookRepository = bookRepository;
            _validator = validator;
        }
        public OperationResult Add(BookDto dto)
        {
            var validation = _validator.Validate(dto);
            if (!validation.IsValid)
                return OperationResult.FailureResult(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var entity = dto.ToEntity();
            return _bookRepository.Add(entity);
        }

        public OperationResult Update(BookDto dto)
        {
            var validation = _validator.Validate(dto);
            if (!validation.IsValid)
                return OperationResult.FailureResult(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var entity = dto.ToEntity();
            return _bookRepository.Update(entity);
        }

        public OperationResult Delete(int id)
        {
            return _bookRepository.Delete(id);
        }

        public OperationResult<BookDto> GetById(int id)
        {
            var result = _bookRepository.GetById(id);
            if (!result.Success) return OperationResult<BookDto>.FailureResult(result.Message);
            return OperationResult<BookDto>.SuccessResult(BookDto.FromEntity(result.Data));
        }

        public OperationResult<IEnumerable<BookDto>> GetAll()
        {
            var result = _bookRepository.GetAll();
            if (!result.Success) return OperationResult<IEnumerable<BookDto>>.FailureResult(result.Message);
            return OperationResult<IEnumerable<BookDto>>.SuccessResult(result.Data.Select(BookDto.FromEntity));
        }


        public OperationResult<IEnumerable<BookDto>> Search(string? keyword = null, string? field = null)
        {
            var result = _bookRepository.Search(keyword, field);
            if (!result.Success) return OperationResult<IEnumerable<BookDto>>.FailureResult(result.Message);
            return OperationResult<IEnumerable<BookDto>>.SuccessResult(result.Data.Select(BookDto.FromEntity));
        }
    }
}