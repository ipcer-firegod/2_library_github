using _13_library.Core.Common;
using _13_library.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace _13_library.Service.Validation
{
    internal class UserValidator
    {
        public static OperationResult Validate(UserDto userDto, bool isNewUser = true)
        {
            if (userDto == null)
                return new OperationResult(false, "用户信息不能为空");

            if (string.IsNullOrWhiteSpace(userDto.FullName))
                return new OperationResult(false, "姓名不能为空");

            if (string.IsNullOrWhiteSpace(userDto.Username))
                return new OperationResult(false, "用户名不能为空");

            if (userDto.Username.Length < 3 || userDto.Username.Length > 20)
                return new OperationResult(false, "用户名长度应为3-20个字符");

            if (string.IsNullOrWhiteSpace(userDto.Email) || !IsValidEmail(userDto.Email))
                return new OperationResult(false, "邮箱格式不正确");

            if (isNewUser && string.IsNullOrWhiteSpace(userDto.Password))
                return new OperationResult(false, "密码不能为空");

            if (!string.IsNullOrWhiteSpace(userDto.Password) && userDto.Password.Length < 6)
                return new OperationResult(false, "密码长度不能少于6位");

            return new OperationResult(true);
        }

        private static bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}
