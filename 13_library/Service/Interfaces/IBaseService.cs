using _13_library.Core.Common;
using _13_library.Core.DTOs;

namespace _13_library.Service.Interfaces
{
    public interface IBaseService<TDto>
    {
        OperationResult Add(TDto dto);
        OperationResult Update(TDto dto);
        OperationResult Delete(int id);
        OperationResult<TDto> GetById(int id);
        OperationResult<IEnumerable<TDto>> GetAll();
        OperationResult<IEnumerable<TDto>> Search(string? keyword = null, string? field = null);
    }
}