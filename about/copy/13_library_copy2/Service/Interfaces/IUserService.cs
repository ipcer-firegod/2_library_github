using _13_library.Core.Common;
using _13_library.Core.DTOs;
using _13_library.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Service.Interfaces
{
    internal interface IUserService
    {
        OperationResult AddUser(UserDto userDto, string password);
        OperationResult UpdateUser(UserDto userDto);
        OperationResult DeactivateUser(int id);
        UserDto? GetUserById(int id);
        UserDto? GetUserByUsername(string username);
        UserDto? GetUserByEmail(string email);
        IEnumerable<UserDto>? GetUsersByRole(UserRole role);
        IEnumerable<UserDto>? GetAllUsers();
        bool ValidateUserCredentials(string username, string password);

        OperationResult ChangePassword(int userId, string oldPassword, string newPassword);

    }
}
