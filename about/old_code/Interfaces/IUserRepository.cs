using _13_library.Core.Common;
using _13_library.Core.Entities;
using _13_library.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Data.Interfaces
{
    public interface IUserRepository
    {
        OperationResult AddUser(User user);
        OperationResult UpdateUser(User user);
        OperationResult DeleteUser(int id);
        OperationResult<User> GetUserById(int id);
        OperationResult<IEnumerable<User>> GetAllUsers();
        OperationResult<IEnumerable<User>> SearchUsers(string? keyword = null, string? field = null);
        OperationResult<bool> ValidateUserCredentials(string username, string passwordHash);
    }
}
