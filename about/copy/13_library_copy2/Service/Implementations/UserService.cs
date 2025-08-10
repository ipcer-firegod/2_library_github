using _13_library.Core.Common;
using _13_library.Core.DTOs;
using _13_library.Core.Entities;
using _13_library.Core.Enums;
using _13_library.Data.Interfaces;
using _13_library.Service.Interfaces;
using _13_library.Service.Validation;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
// using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace _13_library.Service.Implementations
{
    internal class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly UserValidator _validator;

        public UserService(IUserRepository userRepository, UserValidator validator)
        {
            _userRepository = userRepository;
            _validator = validator;
        }


        public OperationResult AddUser(UserDto userDto, string password)//
        {
            ValidationResult result = _validator.Validate(userDto);

            if (!result.IsValid)
            {
                return new OperationResult(false, string.Join("\n", result.Errors.Select(e => e.ErrorMessage)));
            }

            // 创建用户实体
            User user = userDto.ToEntity();
            user.RegistrationDate = System.DateTime.Now;
            user.IsActive = false;
            user.Role = UserRole.Member; // 默认注册为普通用户

            // 加密密码 (假设SecurityHelper提供了加密方法)
            user.Salt = SecurityHelper.GenerateSalt();
            user.PasswordHash = SecurityHelper.HashPassword(password, user.Salt);

            return _userRepository.AddUser(user);
        }



        public OperationResult UpdateUser(UserDto userDto)
        {
            ValidationResult result = _validator.Validate(userDto);
            if (!result.IsValid)
            {
                return new OperationResult(false, string.Join("\n", result.Errors.Select(e => e.ErrorMessage)));
            }

            var existingUser = _userRepository.GetUserById(userDto.Id);
            if (existingUser == null)
            {
                return new OperationResult(false, "用户不存在");
            }
            
            User user = userDto.ToEntity();
            user.PasswordHash = existingUser.PasswordHash; // 保持原密码哈希
            user.Salt = existingUser.Salt; // 保持原盐值

            return _userRepository.UpdateUser(user);
        }

        public OperationResult DeactivateUser(int id)
        {
            return _userRepository.DeactivateUser(id);
        }

        public UserDto GetUserById(int id)
        {
            var user = _userRepository.GetUserById(id);
            return user == null ? null : UserDto.FromEntity(user);
        }

        public UserDto GetUserByUsername(string username)
        {
            var user = _userRepository.GetUserByUsername(username);
            return user == null ? null : UserDto.FromEntity(user);
        }

        public UserDto GetUserByEmail(string email)
        {
            var user = _userRepository.GetUserByEmail(email);
            return user == null ? null : UserDto.FromEntity(user);
        }

        public IEnumerable<UserDto>? GetAllUsers()
        {
            return _userRepository.GetAllUsers()?.Select(UserDto.FromEntity);
        }

        public IEnumerable<UserDto>? GetUsersByRole(UserRole role)
        {
            return _userRepository.GetUsersByRole(role)?.Select(UserDto.FromEntity);
        }

        public bool ValidateUserCredentials(string username, string password)
        {
            return _userRepository.ValidateUserCredentials(username, password);
        }

        public OperationResult ChangePassword(int userId, string oldPassword, string newPassword)
        {
            var user = _userRepository.GetUserById(userId);
            if (user == null)
            {
                return new OperationResult(false, "用户不存在");
            }
            // 验证旧密码
            if (!SecurityHelper.VerifyPassword(oldPassword, user.PasswordHash, user.Salt))
            {
                return new OperationResult(false, "旧密码不正确");
            }
            // 更新密码
            user.Salt = SecurityHelper.GenerateSalt();
            user.PasswordHash = SecurityHelper.HashPassword(newPassword, user.Salt);
            return _userRepository.UpdateUser(user);
        }


    }
}
