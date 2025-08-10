using _13_library.Core.Common;
using _13_library.Core.DTOs;
using _13_library.Core.Entities;
using _13_library.Core.Enums;
using _13_library.Data.Interfaces;
using _13_library.Service.Interfaces;
using _13_library.Service.Validation;
using System;
using System.Collections.Generic;
using System.Linq;

namespace _13_library.Service.Implementations
{
    internal class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public OperationResult RegisterUser(UserDto userDto)
        {
            var validation = UserValidator.Validate(userDto, isNewUser: true);
            if (!validation.Success) return validation;

            if (_userRepository.GetUserByUsername(userDto.Username) != null)
                return new OperationResult(false, "用户名已存在");

            if (_userRepository.GetUserByEmail(userDto.Email) != null)
                return new OperationResult(false, "邮箱已被注册");

            // 密码加盐哈希（假设有SecurityHelper）
            var salt = Core.Common.SecurityHelper.GenerateSalt();
            var hash = Core.Common.SecurityHelper.HashPassword(userDto.Password, salt);

            var user = new User
            {
                FullName = userDto.FullName,
                Username = userDto.Username,
                Email = userDto.Email,
                PasswordHash = hash,
                Salt = salt,
                Role = userDto.Role,
                RegistrationDate = DateTime.Now,
                IsActive = true
            };

            return _userRepository.AddUser(user);
        }

        public OperationResult UpdateUser(UserDto userDto)
        {
            var validation = UserValidator.Validate(userDto, isNewUser: false);
            if (!validation.Success) return validation;

            var existing = _userRepository.GetUserById(userDto.Id);
            if (existing == null)
                return new OperationResult(false, "用户不存在");

            existing.FullName = userDto.FullName;
            existing.Email = userDto.Email;
            existing.Role = userDto.Role;
            existing.IsActive = userDto.IsActive;

            return _userRepository.UpdateUser(existing);
        }

        public OperationResult DeactivateUser(int id)
        {
            return _userRepository.DeactivateUser(id);
        }

        public UserDto GetUserById(int id)
        {
            var user = _userRepository.GetUserById(id);
            return user == null ? null : MapToDto(user);
        }

        public UserDto GetUserByUsername(string username)
        {
            var user = _userRepository.GetUserByUsername(username);
            return user == null ? null : MapToDto(user);
        }

        public UserDto GetUserByEmail(string email)
        {
            var user = _userRepository.GetUserByEmail(email);
            return user == null ? null : MapToDto(user);
        }

        public IEnumerable<UserDto> GetAllUsers()
        {
            return _userRepository.GetAllUsers().Select(MapToDto);
        }

        public IEnumerable<UserDto> GetUsersByRole(UserRole role)
        {
            return _userRepository.GetUsersByRole(role).Select(MapToDto);
        }

        public OperationResult ChangePassword(int userId, string oldPassword, string newPassword)
        {
            var user = _userRepository.GetUserById(userId);
            if (user == null)
                return new OperationResult(false, "用户不存在");

            if (!Core.Common.SecurityHelper.VerifyPassword(oldPassword, user.PasswordHash, user.Salt))
                return new OperationResult(false, "原密码错误");

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
                return new OperationResult(false, "新密码长度不能少于6位");

            var newSalt = Core.Common.SecurityHelper.GenerateSalt();
            var newHash = Core.Common.SecurityHelper.HashPassword(newPassword, newSalt);

            user.PasswordHash = newHash;
            user.Salt = newSalt;

            return _userRepository.UpdateUser(user);
        }

        public OperationResult ValidateUserCredentials(string username, string password)
        {
            var user = _userRepository.GetUserByUsername(username);
            if (user == null || !user.IsActive)
                return new OperationResult(false, "用户名或密码错误5");

            if (!Core.Common.SecurityHelper.VerifyPassword(password, user.Salt, user.PasswordHash))
                return new OperationResult(false, "用户名或密码错误6");

            return new OperationResult(true, "登录成功", MapToDto(user));
        }

        // 实体转DTO
        private UserDto MapToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive
            };
        }
    }
}
