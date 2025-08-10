using _13_library.Core.Common;
using _13_library.Data.Interfaces;
using _13_library.Service.Interfaces;
using FluentValidation;
using System.Collections.Generic;
using System.Linq;

namespace _13_library.Service.Base
{
    public abstract class BaseService<TDto, TEntity, TRepository> : IBaseService<TDto>
        where TRepository : IRepository<TEntity>
        where TEntity : class
    {
        protected readonly TRepository _repository;
        protected readonly IValidator<TDto> _validator;

        protected BaseService(TRepository repository, IValidator<TDto> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public virtual OperationResult Add(TDto dto)
        {
            var validation = _validator.Validate(dto);
            if (!validation.IsValid)
                return OperationResult.FailureResult(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var entity = DtoToEntity(dto);
            return _repository.Add(entity);
        }

        public virtual OperationResult Update(TDto dto)
        {
            var validation = _validator.Validate(dto);
            if (!validation.IsValid)
                return OperationResult.FailureResult(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var entity = DtoToEntity(dto);
            return _repository.Update(entity);
        }

        public virtual OperationResult Delete(int id) => _repository.Delete(id);

        public virtual OperationResult<TDto> GetById(int id)
        {
            var result = _repository.GetById(id);
            if (!result.Success) return OperationResult<TDto>.FailureResult(result.Message);
            return OperationResult<TDto>.SuccessResult(EntityToDto(result.Data));
        }

        public virtual OperationResult<IEnumerable<TDto>> GetAll()
        {
            var result = _repository.GetAll();
            if (!result.Success) return OperationResult<IEnumerable<TDto>>.FailureResult(result.Message);
            return OperationResult<IEnumerable<TDto>>.SuccessResult(result.Data.Select(EntityToDto));
        }

        public virtual OperationResult<IEnumerable<TDto>> Search(string? keyword = null, string? field = null)
        {
            var result = _repository.Search(keyword, field);
            if (!result.Success) return OperationResult<IEnumerable<TDto>>.FailureResult(result.Message);
            return OperationResult<IEnumerable<TDto>>.SuccessResult(result.Data.Select(EntityToDto));
        }


        // 需要子类实现DTO与Entity的转换
        protected abstract TEntity DtoToEntity(TDto dto);
        protected abstract TDto EntityToDto(TEntity entity);
    }
}