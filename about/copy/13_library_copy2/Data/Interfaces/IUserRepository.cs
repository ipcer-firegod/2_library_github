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
    internal interface IUserRepository
    {
        OperationResult AddUser(User user);
        OperationResult UpdateUser(User user);
        OperationResult DeactivateUser(int id);
        User? GetUserById(int id);
        User? GetUserByUsername(string username);
        User? GetUserByEmail(string email);
        IEnumerable<User>? GetUsersByRole(UserRole role);
        IEnumerable<User>? GetAllUsers();
        bool ValidateUserCredentials(string username, string passwordHash);
    }
}
