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
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;


        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }


        public OperationResult AddUser(UserDto userDto, string password)//
        {

            // 创建用户实体
            User user = userDto.ToEntity();

            // 加密密码 (假设SecurityHelper提供了加密方法)
            user.Salt = SecurityHelper.GenerateSalt();
            user.PasswordHash = SecurityHelper.HashPassword(password, user.Salt);

            return _userRepository.Add(user);
        }



        public OperationResult UpdateUser(UserDto userDto)
        {
            var existingUser = _userRepository.GetById(userDto.Id).Data;
            if (existingUser == null)
            {
                return new OperationResult(false, "用户不存在");
            }
            
            User user = userDto.ToEntity();
            // user.PasswordHash = existingUser.PasswordHash; // 保持原密码哈希
            // user.Salt = existingUser.Salt; // 保持原盐值
            return _userRepository.Update(user);
        }

        public OperationResult DeleteUser(int id)
        {
            var user = _userRepository.GetById(id).Data;
            if (user == null)
            {
                return new OperationResult(false, "用户不存在");
            }
            return _userRepository.Delete(id);
        }

        public OperationResult<UserDto> GetUserById(int id)
        {
            //            return _userRepository.GetById(id);
            var user = _userRepository.GetById(id).Data;
            return user != null
                ? OperationResult<UserDto>.SuccessResult(UserDto.FromEntity(user))
                : OperationResult<UserDto>.FailureResult("未找到指定用户");

        }


        public OperationResult<IEnumerable<UserDto>> GetAllUsers()
        {
            var users = _userRepository.GetAll().Data;
            return users != null
                ? OperationResult<IEnumerable<UserDto>>.SuccessResult(users.Select(UserDto.FromEntity), "获取所有用户成功")
                : OperationResult<IEnumerable<UserDto>>.FailureResult("没有用户数据");
        }


        public OperationResult<IEnumerable<UserDto>> SearchUsers(string? keyword = null, string? field = null)
        {
            var users = _userRepository.Search(keyword, field).Data;
            return users != null
                ? OperationResult<IEnumerable<UserDto>>.SuccessResult(users.Select(UserDto.FromEntity), "搜索用户成功")
                : OperationResult<IEnumerable<UserDto>>.FailureResult("未找到匹配的用户");
        }


        public OperationResult<bool> ValidateUserCredentials(string username, string password)
        {
            return _userRepository.ValidateUserCredentials(username, password);
        }

        // public OperationResult ChangePassword(int userId, string oldPassword, string newPassword)
        // {
        //     var user = _userRepository.GetUserById(userId);
        //     if (user == null)
        //     {
        //         return new OperationResult(false, "用户不存在");
        //     }
        //     // 验证旧密码
        //     if (!SecurityHelper.VerifyPassword(oldPassword, user.PasswordHash, user.Salt))
        //     {
        //         return new OperationResult(false, "旧密码不正确");
        //     }
        //     // 更新密码
        //     user.Salt = SecurityHelper.GenerateSalt();
        //     user.PasswordHash = SecurityHelper.HashPassword(newPassword, user.Salt);
        //     return _userRepository.UpdateUser(user);
        // }


    }
}
