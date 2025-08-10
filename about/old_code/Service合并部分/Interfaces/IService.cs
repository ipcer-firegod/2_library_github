
using _13_library.Core.Common;

namespace _13_library.Service.Interfaces
{
    public interface IService<T> where T : class
    {
        OperationResult Add(T entity);
        OperationResult Update(T entity);
        OperationResult Delete(int id);
        OperationResult<T> GetById(int id);
        OperationResult<IEnumerable<T>> GetAll();
        OperationResult<IEnumerable<T>> Search(string? keyword = null, string? field = null);
    }
}