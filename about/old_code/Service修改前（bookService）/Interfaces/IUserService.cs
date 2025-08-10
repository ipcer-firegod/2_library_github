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
    public interface IUserService
    {
        OperationResult AddUser(UserDto userDto, string password);
        OperationResult UpdateUser(UserDto userDto);
        OperationResult DeleteUser(int id);
        OperationResult<UserDto> GetUserById(int id);
        OperationResult<IEnumerable<UserDto>> GetAllUsers();
        OperationResult<IEnumerable<UserDto>> SearchUsers(string? keyword = null, string? field = null);


        OperationResult<bool> ValidateUserCredentials(string username, string password);

        // OperationResult ChangePassword(int userId, string oldPassword, string newPassword);

    }
}
