using _13_library.Core.Common;
using _13_library.Core.DTOs;

namespace _13_library.Service.Interfaces
{
    public interface IUserService
    {
        OperationResult Register(UserRegisterDto dto);
        OperationResult UpdatePassword(UserUpdatePwdDto dto);
        OperationResult Delete(int id);
        OperationResult<UserDto> GetById(int id);
        OperationResult<IEnumerable<UserDto>> GetAll();
        OperationResult<IEnumerable<UserDto>> Search(string? keyword = null, string? field = null);

        OperationResult<UserDto> Login(UserLoginDto dto);
        OperationResult UpdateRole(int userId, Core.Enums.UserRole newRole);
        OperationResult UpdateUserProfile(UserUpdateProfileDto dto);
        
        // OperationResult<bool> ValidateUserCredentials(string username, string password);

        // OperationResult<bool> ChangePassword(int userId, string oldPassword, string newPassword);


    }
}